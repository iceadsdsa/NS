using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NS.Tests
{
    static class Tests
    {
        static int fails;

        static void Check(bool ok, string msg)
        {
            Console.WriteLine((ok ? "ok   " : "FAIL ") + msg);
            if (!ok) fails++;
        }

        static EnvItem E(string n, string l, string v, string p, string src, string un)
        {
            return new EnvItem { Name = n, Language = l, Version = v, Path = p, Source = src, Uninstall = un };
        }

        // 这里是独立的预期结果。只使用模拟的 Windows 名称和文件，不能写入实际扫描清单。
        static void CheckCatalogCategories()
        {
            var groups = new Dictionary<string, string[]> {
                { "Python", new[] { "Anaconda", "Miniconda", "Miniforge", "PyPy", "uv", "Poetry", "Python" } },
                { "AI 与 IDE", new[] { "PyCharm", "Antigravity", "Trae", "Cursor", "Devin Desktop", "Visual Studio Code",
                    "Ollama", "LM Studio", "WebStorm", "Rider", "Android Studio", "IntelliJ IDEA", "Eclipse IDE",
                    "CLion", "GoLand", "PhpStorm", "RubyMine" } },
                { "JavaScript", new[] { "Bun", "Deno", "pnpm", "Yarn", "Node.js" } },
                { "C#/.NET", new[] { "Visual Studio", ".NET Framework SDK", ".NET SDK" } },
                { "Java", new[] { "Java JDK", "Gradle", "Apache Maven" } },
                { "Kotlin", new[] { "Kotlin" } },
                { "Scala", new[] { "Scala" } },
                { "C/C++", new[] { "CMake", "Ninja", "LLVM/Clang", "MinGW-w64", "Windows SDK" } },
                { "Go", new[] { "Go" } },
                { "Rust", new[] { "Rust" } },
                { "Dart", new[] { "Flutter SDK", "Dart SDK" } },
                { "PHP", new[] { "PHP" } },
                { "Ruby", new[] { "Ruby" } },
                { "Lua", new[] { "Lua" } },
                { "Perl", new[] { "Perl" } },
                { "R", new[] { "R", "RStudio" } },
                { "其他", new[] { "Julia", "MATLAB", "ArcGIS Pro", "ArcGIS Desktop", "QGIS", "ENVI", "ESA SNAP" } },
                { "数据库", new[] { "Azure Data Studio", "DBeaver", "PostgreSQL", "MySQL", "MariaDB", "MongoDB",
                    "Redis", "SQL Server LocalDB", "SQLite" } },
                { "开发工具", new[] { "Docker Desktop", "Podman", "GitHub CLI", "Git", "WSL", "PowerShell 7",
                    "Windows Terminal", "FFmpeg", "Postman" } }
            };
            var names = new Dictionary<string, string> {
                { "Anaconda", "Anaconda3 2024.10 (Python 3.12)" }, { "Miniconda", "Miniconda3 py312" },
                { "Miniforge", "Miniforge3 24.3" }, { "Python", "Python 3.12.6 (64-bit)" },
                { "Visual Studio", "Visual Studio Community 2022" }, { ".NET Framework SDK", "Microsoft .NET Framework 4.8 SDK" },
                { ".NET SDK", "Microsoft .NET SDK 9.0.100 (x64)" }, { "Java JDK", "Microsoft Build of OpenJDK with Hotspot 21" },
                { "Kotlin", "kotlin-compiler-2.1.0" }, { "Scala", "Scala 3.5" }, { "Gradle", "gradle-8.8" },
                { "Go", "Go Programming Language amd64 go1.23" }, { "Rust", "Rustup: the Rust toolchain installer" },
                { "PHP", "PHP 8.3" }, { "Perl", "Strawberry Perl (64-bit)" }, { "Ruby", "Ruby+Devkit 3.3.0-1 (x64)" },
                { "ArcGIS Desktop", "ArcGIS Desktop 10.8" }, { "ENVI", "ENVI 6.2" }, { "R", "R for Windows 4.5.0" },
                { "Windows SDK", "Windows Software Development Kit - Windows 10.0.26100.1" },
                { "MySQL", "MySQL Server 8.4" }, { "MongoDB", "MongoDB 8.0.1 2008R2Plus SSL (64 bit)" },
                { "PostgreSQL", "PostgreSQL 16" }, { "SQL Server LocalDB", "Microsoft SQL Server 2022 LocalDB" }
            };
            var seen = new HashSet<string>();
            int before = fails;
            int commands = 0;
            foreach (var group in groups)
            {
                foreach (string name in group.Value)
                {
                    string display;
                    if (!names.TryGetValue(name, out display)) display = name;
                    Product p = Catalog.MatchName("  " + display + "  ");
                    if (!seen.Add(name) || p == null || p.Name != name || p.Language != group.Key)
                    {
                        Check(false, display + " → " + group.Key + " / " + name);
                        continue;
                    }
                    foreach (string file in p.Exes)
                    {
                        commands++;
                        if (Catalog.MatchExe(file.ToUpperInvariant()) != p) Check(false, "命令分类 " + file);
                    }
                }
            }
            Check(fails == before && seen.Count == Catalog.Products.Length && Array.TrueForAll(Catalog.Products, p => seen.Contains(p.Name)),
                "目录分类全覆盖 " + seen.Count + " 项，" + groups.Count + " 类，" + commands + " 个命令入口");
            Check(Catalog.MatchName("Java(TM) SE Development Kit 8 Update 391 (64-bit)").Language == "Java" &&
                  Catalog.MatchName("jdk1.8.0_391").Language == "Java", "旧版 JDK 安装名及文件夹");
            Check(Scanner.MatchPackage("PythonSoftwareFoundation.Python.3.13_3.13.1_x64__example").Language == "Python" &&
                  Scanner.MatchPackage("JetBrains.GoLand_1.0_x64__example").Language == "AI 与 IDE" &&
                  Scanner.MatchPackage("Microsoft.PowerShell_7.4_x64__example").Language == "开发工具",
                  "带数字版本和大小写混合的应用包");
            foreach (string noise in new[] { "Java 8 Update 411", "Eclipse Temurin JRE with Hotspot 21",
                "Zulu 17 JRE", "OpenJDK Runtime Environment", "PostgreSQL ODBC Driver", "MySQL Connector/NET",
                "MongoDB ODBC Driver", "Rust", "Rust Dedicated Server", "Go 2 Meeting", "Gradle Plugin", "Photo Editor" })
                if (Catalog.MatchName(noise) != null) Check(false, "误识别 " + noise);
        }

        static void CheckIsolatedPath(string root)
        {
            string dir = Path.Combine(root, "test-bin");
            Directory.CreateDirectory(dir);
            var samples = new Dictionary<string, string> {
                { "gradle.bat", "Java" }, { "kotlinc.bat", "Kotlin" }, { "scala.bat", "Scala" },
                { "dart.bat", "Dart" }, { "clang++.exe", "C/C++" }, { "rustc.exe", "Rust" },
                { "go.exe", "Go" }, { "php.exe", "PHP" }, { "ruby.exe", "Ruby" },
                { "python3.exe", "Python" }, { "psql.exe", "数据库" }, { "studio64.exe", "AI 与 IDE" }
            };
            foreach (string file in samples.Keys) File.WriteAllText(Path.Combine(dir, file), "test");
            File.WriteAllText(Path.Combine(dir, "java.exe"), "no compiler");
            File.WriteAllText(Path.Combine(dir, "game.exe"), "not a tool");
            var items = new List<EnvItem>();
            Scanner.ProcessPathSegmentList(dir, "User", new HashSet<string>(), new HashSet<string>(),
                items, null, new HashSet<string>());
            foreach (var item in items)
            {
                string file = Path.GetFileName(item.ExePath);
                string expected;
                if (!samples.TryGetValue(file, out expected) || item.Language != expected || !item.InPath)
                    Check(false, "PATH 分类 " + file);
                samples.Remove(file);
            }
            Check(samples.Count == 0, "独立 PATH 样例，未修改真实系统变量");
        }

        static string Put(string root, string relative, string content)
        {
            string path = Path.Combine(root, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, content);
            return path;
        }

        // 只构造供只读解析器检查的文件头，不创建进程、不改注册表或系统 PATH。
        static void WriteImageHeader(string root, string file, bool console)
        {
            using (var w = new BinaryWriter(File.Create(Path.Combine(root, file))))
            {
                w.Write((ushort)0x5a4d);
                w.BaseStream.Position = 60;
                w.Write(128);
                w.BaseStream.Position = 128;
                w.Write(0x4550);
                w.BaseStream.Position = 134;
                w.Write((ushort)1);
                w.BaseStream.Position = 148;
                w.Write((ushort)224);
                w.Write((ushort)2);
                w.Write((ushort)0x10b);
                w.BaseStream.Position = 220;
                w.Write((ushort)(console ? 3 : 2));
                w.BaseStream.SetLength(512);
            }
        }

        static void CheckInstalledPackages(string root)
        {
            string modules = Path.Combine(root, "node_modules");
            string site = Path.Combine(root, @".venv\Lib\site-packages");
            string extensions = Path.Combine(root, "extensions");
            string jar = Put(root, @"repo\org\springframework\boot\spring-boot\3.1.0\spring-boot-3.1.0.jar", "broken");
            Put(root, "pom.xml", "<project><parent><groupId>org.springframework.boot</groupId>" +
                "<artifactId>spring-boot-starter-parent</artifactId><version>3.1.0</version></parent></project>");
            var items = new List<EnvItem>();
            Put(root, "requirements.txt", "django\n");
            Put(root, @".venv\pyvenv.cfg", "home = test");
            Put(root, @".venv\Scripts\python.exe", "fixture");
            Put(root, "composer.phar", "not installed");
            string extension = Path.Combine(extensions, "github.copilot-chat-1.0.0");
            Put(extension, "package.json", "{\"publisher\":\"GitHub\",\"name\":\"copilot-chat\",\"main\":\"dist/start.js\",\"version\":\"1.0.0\"}");
            string[] js = { "typescript", "npm", "vite", "react", "vue", "next", "@angular/core", "@openai/codex", "@anthropic-ai/claude-code" };
            string[] py = { "pip", "jupyterlab", "torch", "tensorflow_intel", "django", "fastapi" };
            string[] bin = { "nvm.exe", "nuget.exe", "vcpkg.exe", "sqlservr.exe", "Ssms.exe", "MySQLWorkbench.exe",
                "pgAdmin4.exe", "GitHubDesktop.exe", "kubectl.exe", "nvim.exe" };
            Put(root, "package.json", "{\"dependencies\":{" + string.Join(",", js.Select(id => "\"" + id + "\":\"*\"")) + "}}");
            foreach (string id in js)
            {
                string field = id.StartsWith("@") && !id.Contains("angular") ? "\"bin\":{\"cli\":\"index.js\"}" : "\"main\":\"index.js\"";
                Put(modules, id + "/package.json", "{\"name\":\"" + id + "\",\"version\":\"1.2.3\"," + field + "}");
            }
            foreach (string id in py)
                Put(site, id + "-2.1.dist-info/METADATA", "Name: " + id.Replace('_', '-') + "\nVersion: 2.1\n");
            foreach (string file in bin) Put(root, file, "invalid");
            Put(modules, "bad/package.json", "{");
            Put(modules, "wrong/package.json", "{\"name\":\"react\",\"version\":\"1.0.0\",\"main\":\"index.js\"}");
            Put(modules, "wrong/index.js", "test");
            Put(modules, "other/package.json", "{\"name\":\"other\",\"version\":\"1.0.0\",\"description\":\"build tool\",\"bin\":\"../../package.json\"}");
            Put(modules, ".bin/other.cmd", "test");
            WriteImageHeader(root, "claude.exe", false);
            WriteImageHeader(root, "codex.exe", false);
            string localdb = Path.Combine(root, "LocalDB");
            Directory.CreateDirectory(localdb);
            WriteImageHeader(localdb, "sqlservr.exe", true);
            Action probe = delegate {
                items.Clear();
                Scanner.ScanProject(root, items, Path.Combine(root, "repo"), Path.Combine(root, "cache"));
                Scanner.ScanExtensions(extensions, items);
                Scanner.ProcessPathSegmentList(root + ";" + localdb, "User", new HashSet<string>(), new HashSet<string>(),
                    items, null, new HashSet<string>());
                items = Scanner.Dedup(items);
            };
            probe();
            Check(items.Count == 0 && Catalog.MatchName("MySQL Workbench 8.0 CE") == null,
                "28 项反例：仅声明、元数据残留、伪命令、破损包、越界脚本、同名 GUI 及 LocalDB 均不算安装");
            foreach (string id in js) Put(modules, id + "/index.js", "throw 1");
            foreach (string id in py) Put(site, (id == "tensorflow_intel" ? "tensorflow" : id) + "/__init__.py", "raise Exception()");
            foreach (string file in bin) WriteImageHeader(root, file, true);
            Put(root, "composer.phar", "<?php // Composer\n__HALT_COMPILER();");
            Put(root, "composer.bat", "exit /b 1");
            Put(extension, "dist/start.js", "throw 1");
            using (var stream = File.Create(jar))
            using (var archive = new System.IO.Compression.ZipArchive(stream, System.IO.Compression.ZipArchiveMode.Create))
            using (var entry = archive.CreateEntry("org/springframework/boot/SpringApplication.class").Open())
                entry.Write(new byte[] { 0xca, 0xfe, 0xba, 0xbe }, 0, 4);
            probe();
            var expected = new HashSet<string>();
            foreach (var p in Catalog.Downloads)
                if (!Array.Exists(Catalog.Products, x => x.Name == p.Name)) expected.Add(p.Name);
            foreach (var it in items)
            {
                var p = Array.Find(Catalog.Downloads, x => x.Name == it.Name);
                if (!expected.Remove(it.Name) || p == null || it.Url != p.Url || it.Language != p.Language ||
                    !Directory.Exists(it.Path) || it.Source.Length == 0) Check(false, "未知、重复或分类不符 " + it.Name);
            }
            Check(expected.Count == 0 && items.Count == 28, "28 项安装样例与下载页名称、分类、官网一致" + (expected.Count > 0 ? "，遗漏 " + string.Join(",", expected) : ""));
            Put(extensions, ".obsolete", "{\"github.copilot-chat-1.0.0\":true}");
            File.Delete(Path.Combine(site, "torch", "__init__.py"));
            File.Delete(Path.Combine(modules, "react", "index.js"));
            File.Delete(Path.Combine(root, "kubectl.exe"));
            probe();
            Check(items.Count == 24 && !items.Exists(it => new[] { "GitHub Copilot", "React", "PyTorch", "kubectl" }.Contains(it.Name)),
                "删除安装证据或标记扩展已卸载后，重新扫描清除四项");
            string unique = "tool" + Guid.NewGuid().ToString("N");
            string info = unique + "-1.2.dist-info/";
            Put(site, info + "METADATA", "Name: " + unique + "\nVersion: 1.2\nClassifier: Topic :: Software Development :: Debuggers\n");
            Put(site, info + "entry_points.txt", "[console_scripts]\nrun = " + unique + ":main\n");
            string code = Put(site, unique + "/__init__.py", "raise Exception()");
            probe();
            Check(items.Exists(i => i.Name == unique && i.Language == "Python" && i.Url == "" && i.Version == "1.2"),
                "随机命名的目录外调试工具由发行包用途和命令入口识别");
            File.Delete(code);
            probe();
            Check(!items.Exists(i => i.Name == unique), "移除随机工具后无残留");
            string fake = Path.Combine(root, "kubectl.exe");
            File.Copy(typeof(Tests).Assembly.Location, fake);
            probe();
            Check(!items.Exists(i => i.Name == "kubectl"), "改名的真实 PE 文件不会冒充同名命令");
            Put(site, "django-2.1.dist-info/METADATA", "Name: Django\nVersion: 7.0\n");
            Put(root, "pom.xml", "<project><!-- org.springframework.boot --></project>");
            probe();
            Check(!items.Exists(i => i.Name == "Django" || i.Name == "Spring Boot"),
                "包元数据版本冲突和无项目引用的缓存均排除");
            Put(root, "build.gradle.kts", "plugins { id(\"org.springframework.boot\") version \"3.1.0\" }");
            string gradleJar = Path.Combine(root, @"cache\caches\modules-2\files-2.1\org.springframework.boot\spring-boot\3.1.0\hash\spring-boot-3.1.0.jar");
            Directory.CreateDirectory(Path.GetDirectoryName(gradleJar));
            File.Copy(jar, gradleJar);
            probe();
            Check(items.Exists(i => i.Name == "Spring Boot" && i.Version == "3.1.0" && i.Source.Contains("build.gradle.kts")),
                "Gradle 项目与本地依赖版本一致");
            // 目录、包、命令均随机命名。声明、安装、移除和重扫在同一进程中进行。
            string parent = Path.Combine(root, "workspaces");
            string project = Path.Combine(parent, Guid.NewGuid().ToString("N"), "src");
            string cli = Guid.NewGuid().ToString("N");
            string pkg = "@tools/" + unique;
            Put(project, "package.json", "{\"devDependencies\":{\"" + pkg + "\":\"*\"}}");
            Put(project, "node_modules/" + pkg + "/package.json", "{\"name\":\"" + pkg +
                "\",\"version\":\"4.1.0\",\"keywords\":[\"compiler\"],\"bin\":{\"" + cli + "\":\"cli.js\"}}");
            Put(project, "node_modules/.bin/" + cli + ".cmd", "exit /b 1");
            Put(project, "node_modules/react/package.json", "{\"name\":\"react\",\"version\":\"18.0.0\",\"main\":\"index.js\"}");
            Put(project, "node_modules/react/index.js", "throw 1");
            items.Clear();
            Scanner.ScanProjectTree(new[] { parent }, items);
            Check(items.Count == 0, "排除残留依赖、未落盘脚本和非直接依赖");
            string jsFile = Put(project, "node_modules/" + pkg + "/cli.js", "throw 1");
            Scanner.ScanProjectTree(new[] { parent, parent }, items);
            Check(items.Count == 1 && items[0].Name == pkg && items[0].Language == "JavaScript" &&
                items[0].Version == "4.1.0" && !items[0].InPath && items[0].Url == "", "发现随机命名的项目、编译器和入口，重复根目录只扫描一次");
            File.Delete(jsFile);
            items.Clear();
            Scanner.ScanProjectTree(new[] { parent }, items);
            Check(items.Count == 0, "删除随机编译器后重扫无残留");

        }

        static void CheckDiscovery()
        {
            string name = "TestApp-" + Guid.NewGuid().ToString("N");
            string root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name);
            string dir = Path.Combine(root, "node_modules", name);
            Directory.CreateDirectory(dir);
            try
            {
                CheckIsolatedPath(root);
                CheckInstalledPackages(Path.Combine(root, "项目 空格"));
                Check(Catalog.MatchName(name) == null && Catalog.MatchName("Photo Viewer") == null,
                    "普通注册表软件不进入环境列表");
                Check(Scanner.MatchPackage("Example.PhotoViewer_1.0_x64") == null,
                    "普通应用包不进入扫描范围");

                string manifest = Path.Combine(root, "AppxManifest.xml");
                string xml = "<Package xmlns='urn:package'><Identity Name='Example.Tool' Version='3.1.2.0'/>" +
                    "<Applications><Application><VisualElements DisplayName='" + name + "'/>" +
                    "</Application></Applications></Package>";
                File.WriteAllText(manifest, xml);
                Check(Scanner.ReadAppManifest(root) == null, "排除普通应用清单");
                xml = xml.Replace("Example.Tool", "Microsoft.WindowsTerminal");
                File.WriteAllText(manifest, xml);
                var package = Scanner.ReadAppManifest(root);
                Check(package != null && package.Name == "Windows Terminal" && package.Sources.Contains("MSIX"),
                    "保留已识别的开发终端");
                File.WriteAllText(manifest, xml.Replace("VisualElements ", "VisualElements AppListEntry='none' "));
                Check(Scanner.ReadAppManifest(root) == null, "排除隐藏的应用包入口");

                string cmd = Path.Combine(root, name + ".cmd");
                File.WriteAllText(cmd, "@echo off");
                var items = new List<EnvItem>();
                string packagePath = Path.Combine(dir, "package.json");
                string metadata = "{\"name\":\"" + name + "\",\"description\":\"JavaScript build tool\",\"version\":\"1.2.3\",\"bin\":\"cli.js\"}";
                File.WriteAllText(packagePath, metadata);
                Scanner.ScanPathPackages(root, items);
                Check(items.Count == 0, "缺少命令脚本时不计入扫描");
                File.WriteAllText(Path.Combine(dir, "cli.js"), "throw 1");
                File.WriteAllText(packagePath, metadata.Replace("JavaScript build tool", "Music player"));
                Scanner.ScanPathPackages(root, items);
                Check(items.Count == 0, "普通全局命令不计入开发环境");
                File.WriteAllText(packagePath, metadata);
                Scanner.ScanPathPackages(root, items);
                Check(items.Count == 1 && items[0].Name == name && items[0].Version == "1.2.3" &&
                    items[0].InPath && items[0].Path == dir, "无需运行命令即可识别目录外的全局工具");
                var versions = Scanner.Dedup(new List<EnvItem> {
                    E("Windows SDK", "C/C++", "10.1.1", root, "Registry", ""),
                    E("Windows SDK", "C/C++", "10.1.2", root, "Registry", "")
                });
                Check(versions.Count == 2, "同一路径并存的 SDK 版本独立保留");

                string dotnetDir = Path.Combine(root, "dotnet");
                Directory.CreateDirectory(Path.Combine(dotnetDir, "sdk", "8.0.400"));
                Directory.CreateDirectory(Path.Combine(dotnetDir, "sdk", "9.0.100"));
                string dotnetExe = Path.Combine(dotnetDir, "dotnet.exe");
                File.WriteAllText(dotnetExe, "stub");
                var netList = new List<EnvItem> {
                    E(".NET SDK", "C#/.NET", "8.0.400", "", "注册表: Microsoft .NET SDK 8.0.400 (x64)", "MsiExec.exe /X{8}"),
                    E(".NET SDK", "C#/.NET", "9.0.100", "", "注册表: Microsoft .NET SDK 9.0.100 (x64)", "MsiExec.exe /X{9}")
                };
                var netRoots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                Scanner.ProcessPathSegmentList(dotnetDir, "Machine", new HashSet<string>(), new HashSet<string>(),
                    netList, null, netRoots);
                var netMerged = Scanner.Sort(Scanner.SmartMerge(Scanner.Dedup(netList), netRoots));
                Check(netMerged.Count == 2 &&
                      netMerged[0].Version == "8.0.400" && netMerged[0].Path == dotnetDir && netMerged[0].Uninstall == "MsiExec.exe /X{8}" && netMerged[0].InPath &&
                      netMerged[1].Version == "9.0.100" && netMerged[1].Path == dotnetDir && netMerged[1].Uninstall == "MsiExec.exe /X{9}" && netMerged[1].InPath,
                      "多版本 .NET SDK 按版本号拆分为独立条目并分别关联 MSI 卸载器");
            }
            finally { Directory.Delete(root, true); }
        }

        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--scan")
            {
                ScanReport report = Scanner.ScanFull(null);
                foreach (EnvItem it in report.Items)
                    Console.WriteLine(it.Language + " | " + it.Name + " | " + it.Version + " | " + it.Path + " | " + it.Source);
                Console.WriteLine("TOTAL " + report.Items.Count + " | ELAPSED " + report.ElapsedMs + "ms | HEALTH " + report.HealthScore);
                return 0;
            }

            CheckCatalogCategories();
            var downloads = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Check(Array.TrueForAll(Catalog.Downloads, p => {
                Uri u;
                return downloads.Add(p.Name) && Uri.TryCreate(p.Url, UriKind.Absolute, out u) &&
                       u.Scheme == Uri.UriSchemeHttps && u.UserInfo.Length == 0 && !u.IsLoopback;
            }), "下载项目名称唯一，均为 HTTPS 入口");
            Check(Array.TrueForAll(Catalog.Products, p => downloads.Contains(p.Name)) &&
                  downloads.Contains("React") && downloads.Contains("PyTorch") && downloads.Contains("TypeScript") &&
                  Catalog.MatchName("React") == null && Catalog.MatchName("PyTorch") == null &&
                  Catalog.MatchExe("tsc.cmd") == null, "仅凭展示名称或脚本别名不判定安装");

            // 原有核心匹配断言
            Check(Catalog.MatchName("Node.js") != null && Catalog.MatchName("Node.js").Name == "Node.js", "注册表名 → Node.js");
            Check(Catalog.MatchName("Python 3.12.1 (64-bit)").Name == "Python", "注册表名 → Python");
            Check(Catalog.MatchName("Python 3.12.1 (Anaconda3)").Name == "Anaconda", "Anaconda 优先于 Python");
            Check(Catalog.MatchName("Microsoft Visual Studio Code").Name == "Visual Studio Code", "VS Code 与 VS 区分");
            Check(Catalog.MatchName("Visual Studio Community 2022").Name == "Visual Studio", "Visual Studio");
            Check(Catalog.MatchName("Microsoft Visual Studio Installer") == null, "Visual Studio 安装器不误判");
            Check(Catalog.MatchName("Entity Framework 6.2.0 Tools for Visual Studio 2022") == null, "Visual Studio 组件不误判");
            Check(Catalog.MatchName("R for Windows 4.6.1").Name == "R" && Catalog.MatchName("R") == null, "R 目录精确识别");
            Check(Catalog.MatchExe("javac.exe").Name == "Java JDK" && Catalog.MatchExe("java.exe") == null, "JRE 不误判为 JDK");
            Check(Catalog.MatchName("Eclipse Temurin JDK with Hotspot 21.0.2").Name == "Java JDK", "Temurin → Java JDK");
            Check(Catalog.MatchName("7-Zip 23.01") == null, "无关软件不误判");
            Check(Catalog.MatchName(null) == null, "null 安全");
            Check(Catalog.MatchExe("node.exe") != null && Catalog.MatchExe("node.exe").Name == "Node.js", "特征 exe → Node.js");
            Check(Catalog.MatchExe("code.exe").Name == "Visual Studio Code", "特征 exe → VS Code");
            Check(Catalog.MatchExe("zzz.exe") == null, "未知 exe 不匹配");

            // v2.0 新增防误判、噪声拦截与扩充生态断言
            Check(Catalog.MatchName("Open DeepTutor for Windows") == null, "DeepTutor for Windows 绝不误判为 R");
            Check(Catalog.MatchName("Docker for Windows") == null, "泛后缀 for Windows 不误判为 R");
            Check(Catalog.MatchName("ArcGIS Pro - 中文(简体)语言包") == null, "语言包附属项被噪声过滤器拦截");
            Check(Catalog.MatchName("Microsoft .NET Host FX Resolver - 8.0.15 (x64)") == null, ".NET Host 内部子包不误判");
            Check(Catalog.MatchName("Antigravity 2.43.1").Name == "Antigravity", "现代 AI IDE → Antigravity");
            Check(Catalog.MatchName("Devin Desktop").Name == "Devin Desktop" &&
                  Catalog.MatchName("Windsurf 1.4").Name == "Devin Desktop", "Windsurf 与新版统一识别为 Devin Desktop");
            Check(Catalog.MatchName("TRAE CN (User) (当前用户)").Name == "Trae", "现代 AI IDE → Trae");
            Check(Catalog.MatchName("PostgreSQL 18").Name == "PostgreSQL", "数据库 → PostgreSQL");
            Check(Catalog.MatchName("QGIS 3.44.16 'Solothurn'").Name == "QGIS", "GIS 科研 → QGIS");
            Check(Catalog.MatchName("ArcGIS Pro").Language == "其他" &&
                  Catalog.MatchExe("qgis-bin.exe").Language == "其他" &&
                  Catalog.MatchExe("julia.exe").Language == "其他" &&
                  Catalog.MatchName("RStudio").Language == "R", "GIS 和专用科研环境统一归入其他，保留 R 分类");
            Check(Catalog.Category("GIS 工具") == "其他" && Catalog.Category("遥感与科学计算") == "其他" &&
                  Catalog.Category("科研工具") == "其他" && Catalog.Category("Java") == "Java",
                  "新增专用分类自动归入其他，不改变语言分类");
            Check(Array.TrueForAll(Catalog.Products, p => {
                Uri url;
                return Uri.TryCreate(p.Url, UriKind.Absolute, out url) && url.Scheme == Uri.UriSchemeHttps &&
                       url.IsDefaultPort && !url.IsLoopback && url.UserInfo.Length == 0;
            }), "下载目录仅使用 HTTPS 官网地址");
            Check(Catalog.MatchName("RStudio").Name == "RStudio", "RStudio 优先于 R");

            // 排序与自然版本号比较测试
            var raw = new List<EnvItem>();
            raw.Add(E("Python", "Python", "3.12", "B:\\py", "目录", ""));
            raw.Add(E("Rust", "Rust", "1.76", "B:\\rs", "目录", ""));
            raw.Add(E("Anaconda", "Python", "24.1", "B:\\an", "目录", ""));
            raw.Add(E("Python", "Python", "3.9", "A:\\py9", "目录", ""));
            raw.Add(E("Python", "Python", "3.11", "A:\\py", "目录", ""));
            var s = Scanner.Sort(raw);
            Check(s[0].Name == "Anaconda", "同语言内按首字母排序 (Anaconda)");
            Check(s[1].Name == "Python" && s[1].Version == "3.9", "语义版本数值排序 (3.9 < 3.11)");
            Check(s[2].Name == "Python" && s[2].Version == "3.11", "同名按版本排序 (3.11)");
            Check(s[3].Name == "Python" && s[3].Version == "3.12", "同名按版本排序 (3.12)");
            Check(s[4].Name == "Rust", "语言分组排序 (Rust 在后)");

            var d = Scanner.Dedup(new List<EnvItem>
            {
                E("Node.js", "JavaScript", "", "C:\\nodejs", "PATH: C:\\nodejs\\node.exe", ""),
                E("Node.js", "JavaScript", "20.11.0", "C:\\nodejs\\", "注册表: Node.js", "MsiExec.exe /X{1}")
            });
            Check(d.Count == 1, "同名同路径去重合并（忽略末尾斜杠差异）");
            Check(d[0].Version == "20.11.0" && d[0].Uninstall.Length > 0, "合并保留版本与卸载信息");

            try { CheckDiscovery(); }
            catch (Exception ex) { Check(false, "自动发现测试异常 " + ex.GetType().Name + " " + ex.Message); }

            // 系统探针与 JSON 序列化测试
            MachineProfile sys = Scanner.ProbeSystem();
            Check(sys.TotalMemoryMB > 0 && sys.CpuCores > 0, "本机硬件探针无 WMI 极速读取正常");
            var dummyReport = new ScanReport { Items = d, SystemInfo = sys, ElapsedMs = 42, ScannedAt = "2026-12-26" };
            string json = Scanner.ToJson(dummyReport);
            Check(json.Contains("\"Node.js\"") && json.Contains("\"totalMemMB\":"), "零依赖 JSON 序列化结构完整");

            Console.WriteLine(fails == 0 ? "ALL PASS" : fails + " FAILED");
            return fails == 0 ? 0 : 1;
        }
    }
}
