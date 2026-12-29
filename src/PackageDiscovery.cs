using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace NS
{
    public static partial class Scanner
    {
        // 目录只提供规范名称、分类和官网。只有在磁盘上验证过安装证据后才创建结果。
        static readonly Dictionary<string, DownloadEntry> EntryByName =
            Catalog.Downloads.ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);

        static void RecordEvidence(List<EnvItem> items, string name, string root, string version,
                                   string evidence, string exe = "", string source = "Folder", string fallbackLanguage = null)
        {
            DownloadEntry d;
            bool matched = EntryByName.TryGetValue(name, out d);
            if (fallbackLanguage == null && !matched) return;
            // 不同生态可能同名。未知开发工具可以显示，但不能点亮同名下载卡。
            if (fallbackLanguage != null && matched)
            {
                name += " (" + fallbackLanguage + ")";
                matched = false;
            }
            var item = new EnvItem {
                Name = matched ? d.Name : name, Language = matched ? d.Language : fallbackLanguage,
                Url = matched ? d.Url : "", Version = CleanVersion(version).Trim('"'),
                Path = root, ExePath = exe, InPath = source == "PATH",
                Source = source + ": " + evidence
            };
            item.Sources.Add(source);
            if (source != "Folder") item.Sources.Add("Folder");
            items.Add(item);
        }

        static bool HasContent(string path)
        {
            try { var file = new FileInfo(path); return file.Exists && file.Length > 0; }
            catch { return false; }
        }

        static Dictionary<string, object> ReadManifest(string dir)
        {
            var f = new FileInfo(Path.Combine(dir, "package.json"));
            if (!f.Exists || f.Length > 2097152) return null;
            var parser = new JavaScriptSerializer { MaxJsonLength = 2097152, RecursionLimit = 48 };
            return parser.DeserializeObject(File.ReadAllText(f.FullName)) as Dictionary<string, object>;
        }

        static string Field(Dictionary<string, object> data, string key)
        {
            object value;
            return data != null && data.TryGetValue(key, out value) ? value as string ?? "" : "";
        }

        static bool HasEntryPoint(string dir, string relative)
        {
            if (string.IsNullOrWhiteSpace(relative) || relative.Contains(":") || Path.IsPathRooted(relative)) return false;
            string full = Path.GetFullPath(Path.Combine(dir, relative));
            return full.StartsWith(Path.GetFullPath(dir) + "\\", StringComparison.OrdinalIgnoreCase) &&
                (HasContent(full) || (!Path.HasExtension(full) && HasContent(full + ".js")));
        }

        static readonly Dictionary<string, string> NodeIds = new Dictionary<string, string> {
            { "typescript", "TypeScript" }, { "npm", "npm" }, { "vite", "Vite" },
            { "react", "React" }, { "vue", "Vue.js" }, { "next", "Next.js" },
            { "@angular/core", "Angular" }, { "@angular/cli", "Angular" },
            { "@openai/codex", "Codex CLI" }, { "@anthropic-ai/claude-code", "Claude Code" }
        };

        // 项目只检查直接依赖。全局安装仍从命令目录枚举，二者都需要已落盘的入口文件。
        static HashSet<string> DirectDependencies(string root)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var data = ReadManifest(root);
            if (data == null) return ids;
            foreach (string group in new[] { "dependencies", "devDependencies", "optionalDependencies", "peerDependencies" })
            {
                object v;
                if (data.TryGetValue(group, out v) && v is Dictionary<string, object>)
                    ids.UnionWith(((Dictionary<string, object>)v).Keys);
            }
            return ids;
        }

        // 先枚举真实模块，再用包内声明识别。只访问第一层及命名空间，不递归依赖树。
        internal static void ScanNodeModules(string modules, List<EnvItem> items, bool inPath, HashSet<string> direct = null)
        {
            if (!Directory.Exists(modules)) return;
            string prefix = Path.GetDirectoryName(modules);
            if (string.IsNullOrEmpty(prefix)) return;
            foreach (string entry in ChildDirs(modules))
            {
                string scope = Path.GetFileName(entry);
                if (scope.StartsWith(".")) continue;
                bool scoped = scope.StartsWith("@");
                foreach (string dir in scoped ? ChildDirs(entry) : new List<string> { entry })
                {
                    try
                    {
                        string relative = (scoped ? scope + "/" : "") + Path.GetFileName(dir);
                        if (direct != null && !direct.Contains(relative)) continue;
                        var data = ReadManifest(dir);
                        string version = Field(data, "version"), id = Field(data, "name"), name;
                        if (!ValidPackageVersion(version) || id != relative) continue;
                        bool known = NodeIds.TryGetValue(id, out name);
                        if (!known && !IsDevelopmentPackage(data)) continue;
                        bool installed = HasEntryPoint(dir, Field(data, "main")) || HasEntryPoint(dir, Field(data, "module"));
                        string wrapper = "";
                        object bin;
                        if (data.TryGetValue("bin", out bin))
                        {
                            var bins = bin as Dictionary<string, object>;
                            if (bin is string) bins = new Dictionary<string, object> { { Path.GetFileName(dir), bin } };
                            if (bins != null)
                                foreach (var b in bins)
                                {
                                    if (!Regex.IsMatch(b.Key, @"^[\w.-]+$") || !HasEntryPoint(dir, b.Value as string)) continue;
                                    installed = true;
                                    string cmd = Path.Combine(inPath ? prefix : Path.Combine(modules, ".bin"), b.Key + ".cmd");
                                    if (HasContent(cmd)) { wrapper = cmd; break; }
                                }
                        }
                        if (!installed && id == "@angular/core") installed = HasEntryPoint(dir, "fesm2022/core.mjs");
                        if (!installed || (!known && wrapper == "")) continue;
                        if (!known)
                        {
                            // npm 包名使用精确身份，不用宽松的 Windows 显示名正则匹配。
                            known = Array.Exists(Catalog.Products, p => p.Language == "JavaScript" &&
                                id.Equals(p.Name, StringComparison.OrdinalIgnoreCase));
                            name = id;
                        }
                        RecordEvidence(items, name, dir, version, Path.Combine(dir, "package.json"),
                            wrapper, inPath && wrapper != "" ? "PATH" : "Folder", known ? null : "JavaScript");
                    }
                    catch { } // 单个损坏的包不影响其他模块
                }
            }
        }

        static bool ValidPackageVersion(string version)
        {
            return Regex.IsMatch(version, @"^\d[0-9a-zA-Z.+!_-]{0,99}$");
        }

        static readonly Dictionary<string, string> PythonIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            { "pip", "pip" }, { "jupyterlab", "JupyterLab" }, { "torch", "PyTorch" },
            { "tensorflow", "TensorFlow" }, { "tensorflow_intel", "TensorFlow" },
            { "tensorflow_cpu", "TensorFlow" }, { "django", "Django" }, { "fastapi", "FastAPI" }
        };

        internal static void ScanSitePackages(string site, List<EnvItem> items)
        {
            if (!Directory.Exists(site)) return;
            try
            {
                byte[] header = new byte[8192];
                foreach (string info in Directory.EnumerateDirectories(site, "*.dist-info"))
                {
                    string meta = Path.Combine(info, "METADATA");
                    try
                    {
                        string dist = "", version = "", name;
                        bool developerTool = false;
                        using (var input = File.OpenRead(meta))
                        {
                            int n = input.Read(header, 0, header.Length);
                            foreach (string line in System.Text.Encoding.UTF8.GetString(header, 0, n).Split('\n'))
                            {
                                if (line.Trim() == "") break;
                                if (line.StartsWith("Classifier:", StringComparison.Ordinal) && Regex.IsMatch(line, @"^Classifier: Topic :: Software Development :: (Compilers|Debuggers|Build Tools|Code Generators|Testing)\b")) developerTool = true;
                                if (line.StartsWith("Name: ", StringComparison.OrdinalIgnoreCase)) dist = line.Substring(6).Trim().Replace('-', '_');
                                if (line.StartsWith("Version: ", StringComparison.OrdinalIgnoreCase)) version = line.Substring(9).Trim();
                            }
                        }
                        if (!ValidPackageVersion(version) || !Regex.IsMatch(dist, @"^[\w.]+$") ||
                            !Path.GetFileName(info).Equals(dist + "-" + version + ".dist-info", StringComparison.OrdinalIgnoreCase)) continue;
                        bool known = PythonIds.TryGetValue(dist, out name);
                        string import = name == "TensorFlow" ? "tensorflow" : dist.ToLowerInvariant();
                        if (!known)
                        {
                            // 普通依赖不会因为安装了就显示。未知工具需同时声明开发用途与命令入口。
                            string entry = Path.Combine(info, "entry_points.txt");
                            if (!developerTool || !File.Exists(entry) || new FileInfo(entry).Length > 65536) continue;
                            var parts = Regex.Match(File.ReadAllText(entry), @"(?m)^\[console_scripts\][ \t]*\r?\n\s*[\w.-]+\s*=\s*(\w+(?:\.\w+)*):");
                            if (!parts.Success) continue;
                            string target = parts.Groups[1].Value;
                            import = target.Split('.')[0];
                            string path = Path.Combine(site, target.Replace('.', '\\'));
                            if (!HasContent(path + ".py") && !HasContent(Path.Combine(path, "__init__.py"))) continue;
                            name = dist.Replace('_', '-');
                        }
                        string module = Path.Combine(site, import);
                        if (!known && HasContent(module + ".py"))
                            RecordEvidence(items, name, site, version, meta, "", "Folder", "Python");
                        else if (HasContent(Path.Combine(module, "__init__.py")) ||
                            (File.Exists(Path.Combine(module, "__init__.py")) && Directory.EnumerateFiles(module, "*.py").Any(HasContent)))
                            RecordEvidence(items, name, module, version, meta, "", "Folder", known ? null : "Python");
                    }
                    catch { }
                }
            }
            catch { }
        }

        internal static void ScanExtensions(string root, List<EnvItem> items)
        {
            if (!Directory.Exists(root)) return;
            try
            {
                string old = Path.Combine(root, ".obsolete");
                var obsolete = File.Exists(old) && new FileInfo(old).Length < 524288 ?
                    new JavaScriptSerializer().DeserializeObject(File.ReadAllText(old)) as Dictionary<string, object> : null;
                foreach (string dir in Directory.EnumerateDirectories(root))
                {
                    try
                    {
                        if (obsolete != null && obsolete.ContainsKey(Path.GetFileName(dir))) continue;
                        if (!Path.GetFileName(dir).StartsWith("github.copilot", StringComparison.OrdinalIgnoreCase)) continue;
                        var data = ReadManifest(dir);
                        string id = Field(data, "name"), version = Field(data, "version");
                        if ((id == "copilot" || id == "copilot-chat") && ValidPackageVersion(version) &&
                            Field(data, "publisher").Equals("GitHub", StringComparison.OrdinalIgnoreCase) &&
                            HasEntryPoint(dir, Field(data, "main")))
                            RecordEvidence(items, "GitHub Copilot", dir, version, Path.Combine(dir, "package.json"));
                    }
                    catch { }
                }
            }
            catch { }
        }

        // 只接受项目实际声明的版本。孤立的 Maven / Gradle 缓存和单独的构建脚本都不算安装。
        static IEnumerable<string> SpringVersions(string file, bool gradle)
        {
            var versions = new HashSet<string>();
            if (!File.Exists(file) || new FileInfo(file).Length > 1048576) return versions;
            if (gradle)
            {
                string build = Regex.Replace(File.ReadAllText(file), @"/\*[\s\S]*?\*/|//[^\r\n]*", "");
                foreach (Match m in Regex.Matches(build,
                    @"(?:id\s*\(?\s*['""]org\.springframework\.boot['""]\s*\)?\s*version\s*\(?\s*['""]|['""]org\.springframework\.boot:spring-boot[\w-]*:)([\w.+-]+)['""]"))
                    versions.Add(m.Groups[1].Value);
            }
            else
            {
                var doc = new System.Xml.XmlDocument { XmlResolver = null };
                var settings = new System.Xml.XmlReaderSettings {
                    DtdProcessing = System.Xml.DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1048576
                };
                using (var reader = System.Xml.XmlReader.Create(file, settings)) doc.Load(reader);
                foreach (System.Xml.XmlNode node in doc.SelectNodes(
                    "//*[local-name()='parent' or local-name()='dependency'][*[local-name()='groupId']='org.springframework.boot']"))
                {
                    var id = node.SelectSingleNode("*[local-name()='artifactId']");
                    var version = node.SelectSingleNode("*[local-name()='version']");
                    if (id == null || version == null || !id.InnerText.StartsWith("spring-boot", StringComparison.Ordinal)) continue;
                    string value = version.InnerText.Trim();
                    if (value.StartsWith(") && value.EndsWith("))
                    {
                        var props = doc.SelectSingleNode("/*/*[local-name()='properties']");
                        if (props != null)
                            foreach (System.Xml.XmlNode prop in props.ChildNodes)
                                if (value == " + prop.LocalName + ") { value = prop.InnerText.Trim(); break; }
                    }
                    versions.Add(value);
                }
            }
            return versions;
        }

        internal static void ScanJavaProject(string root, List<EnvItem> items, string maven = null, string gradleHome = null)
        {
            foreach (string build in new[] { "pom.xml", "build.gradle", "build.gradle.kts" })
            {
                string file = Path.Combine(root, build);
                if (!File.Exists(file)) continue;
                try
                {
                    bool gradle = build != "pom.xml";
                    string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    string repo = gradle
                        ? Path.Combine(gradleHome ?? Environment.GetEnvironmentVariable("GRADLE_USER_HOME") ?? Path.Combine(home, ".gradle"),
                            @"caches\modules-2\files-2.1\org.springframework.boot\spring-boot")
                        : Path.Combine(maven ?? Environment.GetEnvironmentVariable("MAVEN_REPO_LOCAL") ?? Path.Combine(home, @".m2\repository"),
                            @"org\springframework\boot\spring-boot");
                    foreach (string version in SpringVersions(file, gradle).Where(ValidPackageVersion).Take(32))
                    {
                        string versionDir = Path.Combine(repo, version);
                        foreach (string dir in gradle ? ChildDirs(versionDir) : new List<string> { versionDir })
                        {
                            string jar = Path.Combine(dir, "spring-boot-" + version + ".jar");
                            if (!HasSpringRuntime(jar)) continue;
                            RecordEvidence(items, "Spring Boot", dir, version, file + " · " + jar);
                            break;
                        }
                    }
                }
                catch { }
            }
        }

        static bool HasSpringRuntime(string jar)
        {
            try
            {
                var f = new FileInfo(jar);
                if (!f.Exists || f.Length > 67108864) return false;
                using (var input = File.OpenRead(jar))
                using (var archive = new ZipArchive(input, ZipArchiveMode.Read))
                {
                    var app = archive.GetEntry("org/springframework/boot/SpringApplication.class");
                    if (app == null || app.Length < 4) return false;
                    using (var stream = app.Open())
                        return stream.ReadByte() == 0xca && stream.ReadByte() == 0xfe &&
                               stream.ReadByte() == 0xba && stream.ReadByte() == 0xbe;
                }
            }
            catch { return false; }
        }

        // 文件名只用来解析命令别名。注册表显示名和目录名只作为搜索线索。
        static readonly Dictionary<string, string> CommandIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            { "nvm.exe", "nvm-windows" }, { "nuget.exe", "NuGet" }, { "vcpkg.exe", "vcpkg" },
            { "composer.exe", "Composer" }, { "sqlservr.exe", "SQL Server" }, { "ssms.exe", "SSMS" },
            { "mysqlworkbench.exe", "MySQL Workbench" }, { "pgadmin4.exe", "pgAdmin 4" },
            { "githubdesktop.exe", "GitHub Desktop" }, { "kubectl.exe", "kubectl" },
            { "codex.exe", "Codex CLI" }, { "claude.exe", "Claude Code" }, { "nvim.exe", "Neovim" }
        };
        static readonly Regex InstallHint = new Regex(
            @"^(?:Microsoft )?(?:SQL Server|SSMS|MSSQL\d|MySQL|pgAdmin|PostgreSQL|GitHub ?Desktop|nvm|Neovim|nvim|Composer|vcpkg|NuGet|kubectl|Docker|Node\.?js|Kubernetes|Codex CLI|Claude Code)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        static readonly Regex NativePurpose = new Regex(
            @"\b(compiler|debugger|transpiler|code formatter|development environment|build tool|language server|source code editor)\b|编译器|调试器|集成开发环境|代码编辑器|构建工具",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        static bool IsPortableExecutable(string file, out bool console)
        {
            console = false;
            try
            {
                using (var r = new BinaryReader(File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
                {
                    if (r.ReadUInt16() != 0x5a4d) return false;
                    r.BaseStream.Position = 0x3c;
                    int pe = r.ReadInt32();
                    if (pe < 64 || pe > r.BaseStream.Length - 96) return false;
                    r.BaseStream.Position = pe;
                    if (r.ReadUInt32() != 0x4550) return false;
                    r.BaseStream.Position = pe + 6;
                    int sections = r.ReadUInt16();
                    r.BaseStream.Position = pe + 20;
                    int header = r.ReadUInt16();
                    if ((r.ReadUInt16() & 0x2002) != 2 || sections == 0 || header < 72 ||
                        pe + 24L + header + 40L * sections > r.BaseStream.Length) return false;
                    int magic = r.ReadUInt16();
                    if (magic != 0x10b && magic != 0x20b) return false;
                    r.BaseStream.Position = pe + 24 + 68;
                    int subsystem = r.ReadUInt16();
                    console = subsystem == 3;
                    return console || subsystem == 2;
                }
            }
            catch { return false; }
        }

        internal static void InspectCommand(string file, List<EnvItem> items, string source, bool inspectMetadata = false)
        {
            try
            {
                string dir = Path.GetDirectoryName(file), key = Path.GetFileName(file), name;
                if (key.Equals("composer.phar", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = File.OpenRead(file))
                    {
                        var bytes = new byte[8192];
                        string stub = System.Text.Encoding.ASCII.GetString(bytes, 0, stream.Read(bytes, 0, bytes.Length));
                        if (stub.IndexOf("composer", StringComparison.OrdinalIgnoreCase) < 0 || !stub.Contains("__HALT_COMPILER()")) return;
                    }
                    string cmd = Path.Combine(dir, "composer.bat");
                    if (!HasContent(cmd)) cmd = "";
                    RecordEvidence(items, "Composer", dir, "", file, cmd, cmd == "" ? "Folder" : source);
                    return;
                }
                if (!key.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || Catalog.MatchExe(key) != null) return;
                bool known = CommandIds.TryGetValue(key, out name);
                if (!known && source == "Folder" && !inspectMetadata) return;
                if (!known && file.IndexOf(@"\WindowsApps\", StringComparison.OrdinalIgnoreCase) >= 0) return;
                bool console;
                if (!IsPortableExecutable(file, out console)) return;
                var info = System.Diagnostics.FileVersionInfo.GetVersionInfo(file);
                string original = (info.OriginalFilename ?? "").Trim();
                string product = (info.ProductName ?? "").Trim();
                string description = (info.FileDescription ?? "").Trim();
                if (original.EndsWith(".exe.mui", StringComparison.OrdinalIgnoreCase)) original = original.Substring(0, original.Length - 4);
                if (known && original.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
                    !original.Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    // 改过名的普通程序不能凭磁盘文件名冒充开发工具。保留品牌化的宿主程序。
                    string identity = Regex.Replace(product + " " + description, @"[\W_]", "");
                    string token = Regex.Replace(name, @"[\W_]", "");
                    if (identity.IndexOf(token, StringComparison.OrdinalIgnoreCase) < 0 &&
                        identity.IndexOf(Path.GetFileNameWithoutExtension(key), StringComparison.OrdinalIgnoreCase) < 0) return;
                }
                if (!known && !CommandIds.TryGetValue(original, out name))
                {
                    if (product.Length == 0 || product.Length > 160 || !NativePurpose.IsMatch(description) ||
                        Regex.IsMatch(description, @"\b(setup|installer|service|helper|launcher|updater|uninstall)\b", RegexOptions.IgnoreCase) ||
                        EntryByName.ContainsKey(product)) return;
                    RecordEvidence(items, product, dir, info.ProductVersion ?? info.FileVersion, file, file, source, "开发工具");
                    return;
                }
                if (name == "SQL Server" && file.IndexOf("localdb", StringComparison.OrdinalIgnoreCase) >= 0) return;
                if ((name == "Codex CLI" || name == "Claude Code") &&
                    (!console || File.Exists(Path.Combine(dir, @"resources\app.asar")))) return;
                RecordEvidence(items, name, dir, info.ProductVersion ?? info.FileVersion, file, file, source);
            }
            catch { }
        }

        static void InspectBin(string dir, List<EnvItem> items, string source, bool inspectMetadata = false)
        {
            if (!Directory.Exists(dir)) return;
            try
            {
                foreach (string f in Directory.EnumerateFiles(dir)) InspectCommand(f, items, source, inspectMetadata);
            }
            catch { }
        }

        static void InspectInstall(string dir, List<EnvItem> items, string source)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            foreach (string part in new[] { "", "bin", "runtime", @"Common7\IDE", @"MSSQL\Binn", @"resources\bin", @"VC\vcpkg" })
                InspectBin(Path.Combine(dir, part), items, source);
        }

        // 复用磁盘扫描已经访问的两层目录。只在有项目特征时深入，不递归整盘。
        static void InspectProjectMarkers(string root, List<EnvItem> items)
        {
            try
            {
                string name = Path.GetFileName(root);
                if (name.StartsWith(".") || SkipRootFolders.Contains(name) ||
                    (File.GetAttributes(root) & (FileAttributes.ReparsePoint | FileAttributes.Offline)) != 0) return;
                if (File.Exists(Path.Combine(root, "package.json")) || Directory.Exists(Path.Combine(root, ".venv")) ||
                    Directory.Exists(Path.Combine(root, "venv")) || File.Exists(Path.Combine(root, "pyvenv.cfg")) ||
                    File.Exists(Path.Combine(root, "pom.xml")) || File.Exists(Path.Combine(root, "build.gradle")) ||
                    File.Exists(Path.Combine(root, "build.gradle.kts")) || File.Exists(Path.Combine(root, "composer.phar")))
                    ScanProject(root, items);
            }
            catch { }
        }

        internal static void ScanProject(string root, List<EnvItem> items, string maven = null, string gradleHome = null)
        {
            if (!Directory.Exists(root)) return;
            ScanJavaProject(root, items, maven, gradleHome);
            string modules = Path.Combine(root, "node_modules");
            if (Directory.Exists(modules) && File.Exists(Path.Combine(root, "package.json")))
            {
                try { ScanNodeModules(modules, items, false, DirectDependencies(root)); }
                catch { } // 损坏的项目清单不影响其他环境
            }
            foreach (string p in new[] { root, Path.Combine(root, ".venv"), Path.Combine(root, "venv") })
                if (File.Exists(Path.Combine(p, "pyvenv.cfg")) && HasContent(Path.Combine(p, @"Scripts\python.exe")))
                    ScanSitePackages(Path.Combine(p, @"Lib\site-packages"), items);
            string phar = Path.Combine(root, "composer.phar");
            if (File.Exists(phar)) InspectCommand(phar, items, "Folder");
        }

        internal static void ScanProjectTree(IEnumerable<string> roots, List<EnvItem> items)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var queue = new Queue<KeyValuePair<string, int>>();
            foreach (string root in roots)
                if (Directory.Exists(root)) queue.Enqueue(new KeyValuePair<string, int>(root, 0));
            while (queue.Count > 0 && seen.Count < 256)
            {
                var next = queue.Dequeue();
                string dir = next.Key;
                try
                {
                    if (!seen.Add(CleanPath(Path.GetFullPath(dir))) ||
                        (File.GetAttributes(dir) & (FileAttributes.ReparsePoint | FileAttributes.Offline)) != 0) continue;
                    ScanProject(dir, items);
                    if (next.Value >= 2) continue;
                    foreach (string child in Directory.EnumerateDirectories(dir).Take(80))
                    {
                        string n = Path.GetFileName(child);
                        if (n.StartsWith(".") || SkipRootFolders.Contains(n) || Regex.IsMatch(n, "^(node_modules|venv|vendor|dist|build|target|bin|obj)$", RegexOptions.IgnoreCase)) continue;
                        queue.Enqueue(new KeyValuePair<string, int>(child, next.Value + 1));
                    }
                }
                catch { }
            }
        }

        internal static void ScanRuntimePackages(IEnumerable<EnvItem> runtimes, List<EnvItem> items)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var it in runtimes)
            {
                string root = it.Path;
                if (string.IsNullOrEmpty(root) || !seen.Add(it.Name + "|" + root) || !Directory.Exists(root)) continue;
                try
                {
                    if (it.Name == "Node.js") ScanNodeModules(Path.Combine(root, "node_modules"), items, false);
                    if (it.Language == "Python" && File.Exists(Path.Combine(root, "python.exe")))
                    {
                        ScanSitePackages(Path.Combine(root, @"Lib\site-packages"), items);
                        if (Directory.Exists(Path.Combine(root, "conda-meta")))
                            foreach (var env in ChildDirs(Path.Combine(root, "envs")))
                                if (File.Exists(Path.Combine(env, "python.exe"))) ScanSitePackages(Path.Combine(env, @"Lib\site-packages"), items);
                    }
                    if (it.Name == "Visual Studio") InspectBin(Path.Combine(root, @"VC\vcpkg"), items, "Folder");
                    if (it.Name == ".NET SDK" && File.Exists(Path.Combine(root, "dotnet.exe")))
                        foreach (var sdk in ChildDirs(Path.Combine(root, "sdk")))
                        {
                            string dll = Path.Combine(sdk, "NuGet.CommandLine.XPlat.dll");
                            if (HasContent(dll) && HasContent(Path.Combine(sdk, "NuGet.Commands.dll")) && FileVer(dll) != "")
                                RecordEvidence(items, "NuGet", sdk, FileVer(dll), dll);
                        }
                }
                catch { }
            }
        }

        internal static void ScanPathPackages(string dir, List<EnvItem> items)
        {
            try
            {
                string root = CleanPath(dir);
                bool localBin = root.EndsWith(@"\node_modules\.bin", StringComparison.OrdinalIgnoreCase);
                string modules = localBin ? Path.GetDirectoryName(root) : Path.Combine(root, "node_modules");
                if (Directory.Exists(modules))
                {
                    string prefix = Path.GetDirectoryName(modules);
                    bool project = File.Exists(Path.Combine(prefix, "package.json")) && !File.Exists(Path.Combine(prefix, "node.exe"));
                    ScanNodeModules(modules, items, !localBin && !project, project ? DirectDependencies(prefix) : null);
                }
                if (root.EndsWith(@"\Scripts", StringComparison.OrdinalIgnoreCase))
                    ScanSitePackages(Path.Combine(Path.GetDirectoryName(root), @"Lib\site-packages"), items);
            }
            catch { }
        }

        static void ScanSqlServices(List<EnvItem> items)
        {
            try
            {
                using (var services = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services"))
                {
                    if (services == null) return;
                    foreach (string service in services.GetSubKeyNames())
                    {
                        if (!Regex.IsMatch(service, @"^MSSQL(?:SERVER|\$.*)$", RegexOptions.IgnoreCase)) continue;
                        using (var key = services.OpenSubKey(service))
                        {
                            string cmd = key == null ? null : key.GetValue("ImagePath") as string;
                            if (string.IsNullOrEmpty(cmd)) continue;
                            string file = ExtractExeFromCommand(cmd);
                            if (Path.GetFileName(file).Equals("sqlservr.exe", StringComparison.OrdinalIgnoreCase))
                                InspectCommand(file, items, "Registry");
                        }
                    }
                }
            }
            catch { }
        }

        static void ScanPackageRoots(List<EnvItem> items)
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            ScanSqlServices(items);
            var projects = new List<string>();
            foreach (string root in (Environment.GetEnvironmentVariable("NS_PROJECT_ROOTS") ?? "").Split(';'))
                if (!string.IsNullOrWhiteSpace(root)) projects.Add(Environment.ExpandEnvironmentVariables(root.Trim().Trim('"')));
            foreach (string part in new[] { @"source\repos", "Projects", "Code", "IdeaProjects", "PycharmProjects", ".virtualenvs", "Desktop", "Documents" })
                projects.Add(Path.Combine(home, part));
            try
            {
                foreach (var drive in DriveInfo.GetDrives())
                    if (drive.DriveType == DriveType.Fixed && drive.IsReady)
                        foreach (string part in new[] { "Projects", "Code", "Dev", "Repos", "Workspace" })
                            projects.Add(Path.Combine(drive.RootDirectory.FullName, part));
            }
            catch { }
            ScanProject(Environment.CurrentDirectory, items);
            ScanProjectTree(projects, items);
            foreach (string key in new[] { "VIRTUAL_ENV", "CONDA_PREFIX" })
            {
                string env = Environment.GetEnvironmentVariable(key);
                if (Directory.Exists(env)) ScanSitePackages(Path.Combine(env, @"Lib\site-packages"), items);
            }
            foreach (var root in ChildDirs(Path.Combine(roaming, "Python")))
                ScanSitePackages(Path.Combine(root, "site-packages"), items);
            foreach (string dir in new[] { Path.Combine(roaming, "npm"), Environment.GetEnvironmentVariable("npm_config_prefix"),
                                           Environment.GetEnvironmentVariable("PNPM_HOME") })
                if (Directory.Exists(dir)) ScanNodeModules(Path.Combine(dir, "node_modules"), items, false);
            foreach (string dir in (Environment.GetEnvironmentVariable("NODE_PATH") ?? "").Split(';'))
                if (Directory.Exists(dir)) ScanNodeModules(dir, items, false);
            foreach (string part in new[] { ".vscode", ".vscode-insiders", ".cursor", ".vscode-oss" })
                ScanExtensions(Path.Combine(home, part, "extensions"), items);
            foreach (string dir in new[] { Environment.GetEnvironmentVariable("NVM_HOME"), Environment.GetEnvironmentVariable("VCPKG_ROOT"),
                Path.Combine(home, @".local\bin"), Path.Combine(home, "bin"), Path.Combine(local, "GitHubDesktop"),
                Path.Combine(local, "nvm"), Path.Combine(roaming, "nvm"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"ComposerSetup\bin") })
                InspectBin(dir, items, "Folder", true);
            foreach (string parent in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), Path.Combine(local, "Programs") })
            {
                foreach (string dir in ChildDirs(parent))
                {
                    if (!InstallHint.IsMatch(Path.GetFileName(dir))) continue;
                    foreach (var sub in ChildDirs(dir))
                    {
                        InspectInstall(sub, items, "Folder");
                        InspectInstall(Path.Combine(sub, "pgAdmin 4"), items, "Folder");
                    }
                }
            }
        }
    }
}
