using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Win32;

namespace NS
{
    public static partial class Scanner
    {
        // 先按包标识匹配开发工具，再读对应清单，不收集其他软件的安装信息。
        internal static Product MatchPackage(string packageName)
        {
            if (string.IsNullOrWhiteSpace(packageName)) return null;
            string id = packageName.Split('_')[0];
            // 先保留产品末尾的版本号，例如 PythonSoftwareFoundation.Python.3.13。
            if (Regex.IsMatch(id, @"^PythonSoftwareFoundation\.Python\.\d+(?:\.\d+)*$", RegexOptions.IgnoreCase))
                return Catalog.MatchExe("python.exe");
            if (string.Equals(id, "Microsoft.PowerShell", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(id, "Microsoft.PowerShellPreview", StringComparison.OrdinalIgnoreCase))
                return Catalog.MatchExe("pwsh.exe");

            string name = id.Substring(id.LastIndexOf('.') + 1);
            // 先匹配完整名称，避免将 GoLand、PyCharm、WebStorm 拆散。
            return Catalog.MatchName(name) ?? Catalog.MatchName(Regex.Replace(name, @"(?<=[a-z])(?=[A-Z])", " "));
        }

        static void ScanAppPackages(List<EnvItem> items)
        {
            const string packages = @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages";
            try
            {
                using (RegistryKey root = Registry.CurrentUser.OpenSubKey(packages))
                {
                    if (root == null) return;
                    foreach (string id in root.GetSubKeyNames())
                    {
                        try
                        {
                            if (MatchPackage(id) == null) continue;
                            using (RegistryKey key = root.OpenSubKey(id))
                            {
                                if (key == null) continue;
                                string dir = key.GetValue("PackageRootFolder") as string;
                                if (string.IsNullOrEmpty(dir) || dir.IndexOf(@"\WindowsApps\", StringComparison.OrdinalIgnoreCase) < 0) continue;
                                EnvItem app = ReadAppManifest(dir);
                                if (app != null) items.Add(app);
                            }
                        }
                        catch { } // 单个包可能正在更新或没有读取权限
                    }
                }
            }
            catch (System.Security.SecurityException) { }
            catch (UnauthorizedAccessException) { }
            catch (IOException) { }
        }

        internal static EnvItem ReadAppManifest(string dir)
        {
            var doc = new XmlDocument { XmlResolver = null };
            var settings = new XmlReaderSettings {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 2097152
            };
            using (var reader = XmlReader.Create(Path.Combine(dir, "AppxManifest.xml"), settings))
                doc.Load(reader);
            var identity = doc.SelectSingleNode("/*/*[local-name()='Identity']") as XmlElement;
            var visual = doc.SelectSingleNode("/*/*[local-name()='Applications']/*[local-name()='Application']/*[local-name()='VisualElements' and not(@AppListEntry='none')]") as XmlElement;
            if (identity == null || visual == null) return null;
            string packageName = identity.GetAttribute("Name");
            if (packageName.Length == 0) return null;
            Product p = MatchPackage(packageName);
            if (p == null) return null;
            var item = new EnvItem {
                Name = p.Name, Language = p.Language, Url = p.Url,
                Version = CleanVersion(identity.GetAttribute("Version")),
                Path = CleanPath(dir), Source = "MSIX: " + packageName
            };
            item.Sources.Add("MSIX");
            return item;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern uint GetFinalPathNameByHandle(SafeFileHandle handle, StringBuilder path, uint size, uint flags);

        // WinGet 的 Links 是命令入口。通过文件句柄定位它指向的安装目录，不执行程序。
        static void ScanPortableCommand(string file, List<EnvItem> items)
        {
            try
            {
                if (!file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return;
                string target;
                using (var stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    if (stream.Length == 0) return;
                    var buffer = new StringBuilder(1024);
                    uint length = GetFinalPathNameByHandle(stream.SafeFileHandle, buffer, (uint)buffer.Capacity, 0);
                    if (length == 0 || length >= buffer.Capacity) return;
                    target = buffer.ToString();
                }
                if (target.StartsWith(@"\\?\", StringComparison.Ordinal)) target = target.Substring(4);
                if (!File.Exists(target)) return;
                string dir = Path.GetDirectoryName(target);
                Product p = Catalog.MatchExe(Path.GetFileName(target));
                if (p == null) { InspectCommand(target, items, "PATH"); return; }
                AddExeEnvItems(p, target, dir, items);
            }
            catch { } // 失效链接不计入已安装列表
        }

        // 全局命令也可能是普通应用。未收录的包需要在元数据中明确说明开发用途。
        static readonly Regex DevPackagePurpose = new Regex(
            @"\b(?:development|developer tools?|package manager|dependency management|compiler|transpiler|linter|debugger|bundler|test runner|build tool|code formatter|scaffolding)\b|开发工具|编译器|调试器|包管理器",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        static bool IsDevelopmentPackage(Dictionary<string, object> data)
        {
            object value;
            if (data.TryGetValue("description", out value) && value is string &&
                DevPackagePurpose.IsMatch((string)value)) return true;
            if (data.TryGetValue("keywords", out value) && value is object[])
                foreach (object keyword in (object[])value)
                    if (keyword is string && DevPackagePurpose.IsMatch((string)keyword)) return true;
            return false;
        }

        static void ScanManagedRuntimes(List<EnvItem> items)
        {
            var roots = new List<string>();
            AddUnique(roots, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"uv\python"));
            AddUnique(roots, Environment.GetEnvironmentVariable("UV_PYTHON_INSTALL_DIR"));
            AddUnique(roots, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Python"));
            AddUnique(roots, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @".pyenv\pyenv-win\versions"));
            AddUnique(roots, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @".conda\envs"));
            foreach (string root in roots)
            {
                foreach (string dir in ChildDirs(root))
                {
                    try
                    {
                        if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) continue;
                        string exe = Path.Combine(dir, "python.exe");
                        if (IsAppExecutionAliasStub(exe)) continue;
                        Product p = Catalog.MatchExe("python.exe");
                        var item = new EnvItem {
                            Name = p.Name, Language = p.Language, Url = p.Url,
                            Version = FileVer(exe), Path = dir, ExePath = exe,
                            Source = L.T("目录: ", "Folder: ") + dir
                        };
                        item.Sources.Add("Folder");
                        items.Add(item);
                    }
                    catch { }
                }
            }
        }
    }
}
