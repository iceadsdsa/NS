using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace NS
{
    public class EnvItem
    {
        public string Name;
        public string Language;
        public string Version = "";
        public string Path = "";
        public string ExePath = "";
        public string Source = "";
        public List<string> Sources = new List<string>();
        public string Uninstall = "";
        public string Url = "";
        public bool InPath;
    }

    public class DiskVolumeInfo
    {
        public string Name;
        public string Label;
        public double TotalGB;
        public double FreeGB;
        public int UsedPercent;
    }

    public class MachineProfile
    {
        public string OsName = "";
        public string OsBuild = "";
        public string Architecture = "";
        public string MachineName = "";
        public string UserName = "";
        public string CpuName = "";
        public int CpuCores;
        public long TotalMemoryMB;
        public long AvailableMemoryMB;
        public int MemoryUsedPercent;
        public double ProcessMemoryMB;
        public List<DiskVolumeInfo> Disks = new List<DiskVolumeInfo>();
    }

    public class PathDiagItem
    {
        public string Scope = "";       // "Machine" or "User"
        public string RawPath = "";
        public string ExpandedPath = "";
        public string Status = "";      // "Valid", "Duplicate", "Missing", "StoreAlias"
        public int ToolCount;
    }

    public class EnvVarItem
    {
        public string Key = "";
        public string Value = "";
        public string Scope = "";
        public bool Exists;
        public bool PathValid;
    }

    public class ScanReport
    {
        public List<EnvItem> Items = new List<EnvItem>();
        public MachineProfile SystemInfo = new MachineProfile();
        public List<PathDiagItem> PathEntries = new List<PathDiagItem>();
        public List<EnvVarItem> EnvVars = new List<EnvVarItem>();
        public long ElapsedMs;
        public string ScannedAt = "";
        public int HealthScore = 100;
    }

    public static partial class Scanner
    {
        static readonly Regex CommitSuffixRegex = new Regex(@"\s*(?:@Commit:|\+[0-9a-fA-F]{7,}).*$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        static readonly HashSet<string> SkipRootFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "windows", "users", "appdata", "programdata", "program files", "program files (x86)",
            "$recycle.bin", "system volume information", "recovery", "perflogs", "msocache",
            "steam", "steamlibrary", "epic", "epic games", "games", "xboxgames", "riot games",
            "baidunetdisk", "baidunetdiskdownload", "downloads", "documents", "pictures", "videos", "music",
            "onedrive", "node_modules", ".git", ".vs", ".cache", ".nuget", ".cargo", ".rustup"
        };

        static readonly HashSet<string> SubdirBinNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "bin", "cmd", "scripts"
        };

        static readonly string[] TrackedEnvKeys = new string[]
        {
            "JAVA_HOME", "PYTHONPATH", "CONDA_PREFIX", "GOPATH", "GOROOT",
            "CARGO_HOME", "RUSTUP_HOME", "DOTNET_ROOT", "NVM_HOME", "NVM_SYMLINK",
            "ANDROID_HOME", "VCPKG_ROOT", "OLLAMA_MODELS", "HF_HOME"
        };

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        public static List<EnvItem> ScanAll(Action<string> progress)
        {
            return ScanFull(progress).Items;
        }

        public static ScanReport ScanFull(Action<string> progress)
        {
            var sw = Stopwatch.StartNew();
            var report = new ScanReport();

            var regItems = new List<EnvItem>();
            var pathItems = new List<EnvItem>();
            var dirItems = new List<EnvItem>();
            var packages = new List<EnvItem>();
            var pathDirsNormalized = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Say(progress, L.T("正在并行扫描注册表、PATH、磁盘与系统状态…", "Scanning registry, PATH, disks and system health in parallel…"));

            Parallel.Invoke(
                delegate { ScanRegistry(regItems); ScanAppPackages(regItems); },
                delegate { ScanPathAndDiagnose(pathItems, report.PathEntries, pathDirsNormalized); },
                delegate { ScanPackageRoots(packages); },
                delegate { ScanDirs(dirItems); ScanManagedRuntimes(dirItems); },
                delegate
                {
                    report.SystemInfo = ProbeSystem();
                    report.EnvVars = ProbeTrackedEnvVars();
                }
            );

            var combined = new List<EnvItem>(regItems.Count + pathItems.Count + dirItems.Count);
            // 优先合并带有真实路径和丰富元数据的条目
            combined.AddRange(regItems);
            combined.AddRange(pathItems);
            combined.AddRange(dirItems);
            ScanRuntimePackages(combined, packages);
            combined.AddRange(packages);

            List<EnvItem> merged = Sort(SmartMerge(Dedup(combined), pathDirsNormalized));
            report.Items = merged;

            // 计算本地环境健康分
            int duplicates = 0, missing = 0, aliases = 0;
            for (int i = 0; i < report.PathEntries.Count; i++)
            {
                string st = report.PathEntries[i].Status;
                if (st == "Duplicate") duplicates++;
                else if (st == "Missing") missing++;
                else if (st == "StoreAlias") aliases++;
            }
            int penalty = missing * 4 + duplicates * 2 + aliases * 3;
            report.HealthScore = Math.Max(55, 100 - Math.Min(45, penalty));

            sw.Stop();
            report.ElapsedMs = sw.ElapsedMilliseconds;
            report.ScannedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return report;
        }

        static void Say(Action<string> p, string s) { if (p != null) p(s); }

        static void ScanRegistry(List<EnvItem> items)
        {
            RegistryHive[] hives = { RegistryHive.LocalMachine, RegistryHive.CurrentUser };
            RegistryView[] views = { RegistryView.Registry64, RegistryView.Registry32 };
            foreach (RegistryHive hive in hives)
            {
                foreach (RegistryView view in views)
                {
                    RegistryKey baseKey = null, un = null;
                    try
                    {
                        baseKey = RegistryKey.OpenBaseKey(hive, view);
                        un = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
                        if (un == null) continue;
                        foreach (string subName in un.GetSubKeyNames())
                        {
                            RegistryKey sub = null;
                            try
                            {
                                sub = un.OpenSubKey(subName);
                                if (sub == null) continue;
                                string display = sub.GetValue("DisplayName") as string;
                                if (!string.IsNullOrEmpty(display) && (InstallHint.IsMatch(display) || NativePurpose.IsMatch(display)))
                                {
                                    string location = CleanPath(sub.GetValue("InstallLocation") as string);
                                    string iconDir = InferInstallDir(sub.GetValue("DisplayIcon") as string, sub.GetValue("UninstallString") as string);
                                    InspectInstall(location, items, "Registry");
                                    if (!string.Equals(location, iconDir, StringComparison.OrdinalIgnoreCase))
                                        InspectInstall(iconDir, items, "Registry");
                                }
                                else
                                {
                                    // 自定义安装目录也可能只登记了入口文件。跳过网络路径和非程序图标。
                                    string iconFile = ExtractExeFromCommand(sub.GetValue("DisplayIcon") as string ?? "");
                                    if (iconFile.Length > 3 && iconFile[1] == ':' && iconFile[2] == '\\' &&
                                        CommandIds.ContainsKey(Path.GetFileName(iconFile)))
                                        InspectCommand(iconFile, items, "Registry");
                                }
                                Product p = Catalog.MatchName(display);
                                if (p == null) continue;

                                string rawVer = CleanVersion((sub.GetValue("DisplayVersion") as string) ?? "");
                                string rawLoc = CleanPath((sub.GetValue("InstallLocation") as string) ?? "");
                                string q = sub.GetValue("QuietUninstallString") as string;
                                string u = sub.GetValue("UninstallString") as string;
                                string uninstall = !string.IsNullOrEmpty(u) ? u.Trim() : (!string.IsNullOrEmpty(q) ? q.Trim() : "");
                                string icon = sub.GetValue("DisplayIcon") as string;

                                if (string.IsNullOrEmpty(rawLoc))
                                {
                                    rawLoc = InferInstallDir(icon, uninstall);
                                }
                                if (string.IsNullOrEmpty(rawLoc))
                                {
                                    rawLoc = LookupSdkInstallDir(p.Name);
                                }

                                // 若注册表显示名中本身带有更精确的语义版本号（例如 ".NET SDK 8.0.303" 而 DisplayVersion 是 MSI 内部版号 "8.3.324"）
                                if (p.Name == ".NET SDK" && !string.IsNullOrEmpty(display))
                                {
                                    Match m = Regex.Match(display, @"\b\d+\.\d+\.\d+(?:-[0-9A-Za-z.]+)?");
                                    if (m.Success) rawVer = m.Value;
                                }

                                var it = new EnvItem();
                                it.Name = p.Name;
                                it.Language = p.Language;
                                it.Url = p.Url;
                                it.Version = rawVer;
                                it.Path = NormalizeInstallRoot(rawLoc, p.Name);
                                it.Source = L.T("注册表: ", "Registry: ") + display;
                                it.Sources.Add("Registry");
                                it.Uninstall = uninstall;
                                items.Add(it);
                            }
                            catch { }
                            finally { if (sub != null) sub.Close(); }
                        }
                    }
                    catch { }
                    finally
                    {
                        if (un != null) un.Close();
                        if (baseKey != null) baseKey.Close();
                    }
                }
            }
        }

        static void ScanPathAndDiagnose(List<EnvItem> items, List<PathDiagItem> diagList, HashSet<string> validPathRoots)
        {
            string machinePath = "";
            string userPath = "";
            try { machinePath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine) ?? ""; } catch { }
            try { userPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User) ?? ""; } catch { }

            var seenDiag = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var scannedDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            ProcessPathSegmentList(machinePath, "Machine", seenDiag, scannedDirs, items, diagList, validPathRoots);
            ProcessPathSegmentList(userPath, "User", seenDiag, scannedDirs, items, diagList, validPathRoots);

            // 补充当前进程中可能动态注入的额外 PATH
            string procPath = Environment.GetEnvironmentVariable("PATH") ?? "";
            ProcessPathSegmentList(procPath, "Process", seenDiag, scannedDirs, items, null, validPathRoots);
        }

        internal static void ProcessPathSegmentList(
            string pathStr,
            string scope,
            HashSet<string> seenDiag,
            HashSet<string> scannedDirs,
            List<EnvItem> items,
            List<PathDiagItem> diagList,
            HashSet<string> validPathRoots)
        {
            if (string.IsNullOrEmpty(pathStr)) return;
            string[] segs = pathStr.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string raw in segs)
            {
                string trimmed = raw.Trim().Trim('"');
                if (trimmed.Length == 0) continue;
                string expanded = trimmed;
                try { expanded = Environment.ExpandEnvironmentVariables(trimmed); } catch { }
                string norm = NormalizePathKey(expanded);
                if (norm.Length == 0) continue;

                if (diagList == null && scannedDirs.Contains(norm)) continue;
                bool isWindowsApps = norm.IndexOf(@"\microsoft\windowsapps", StringComparison.OrdinalIgnoreCase) >= 0;
                bool exists = false;
                try { exists = Directory.Exists(expanded); } catch { }

                bool isDup = !seenDiag.Add(norm);
                int toolCount = 0;
                string[] files = null;

                bool isSysCore = norm.EndsWith(@"\windows\system32", StringComparison.OrdinalIgnoreCase) ||
                                 norm.EndsWith(@"\windows", StringComparison.OrdinalIgnoreCase) ||
                                 norm.EndsWith(@"\windows\syswow64", StringComparison.OrdinalIgnoreCase) ||
                                 norm.EndsWith(@"\windows\system32\wbem", StringComparison.OrdinalIgnoreCase) ||
                                 norm.EndsWith(@"\windows\system32\openssh", StringComparison.OrdinalIgnoreCase) ||
                                 norm.IndexOf(@"\windows\system32\windowspowershell", StringComparison.OrdinalIgnoreCase) >= 0;

                if (exists && !isSysCore)
                {
                    validPathRoots.Add(norm);
                    string parentRoot = NormalizePathKey(NormalizeInstallRoot(expanded, ""));
                    if (parentRoot.Length > 0) validPathRoots.Add(parentRoot);

                    try
                    {
                        files = Directory.GetFiles(expanded);
                        for (int i = 0; i < files.Length; i++)
                        {
                            string ext = Path.GetExtension(files[i]);
                            if (ext.Equals(".exe", StringComparison.OrdinalIgnoreCase) ||
                                ext.Equals(".cmd", StringComparison.OrdinalIgnoreCase) ||
                                ext.Equals(".bat", StringComparison.OrdinalIgnoreCase))
                            {
                                toolCount++;
                            }
                        }
                    }
                    catch { files = null; }
                }

                if (diagList != null)
                {
                    string status = "Valid";
                    if (!exists) status = "Missing";
                    else if (isWindowsApps && HasZeroByteAlias(expanded)) status = "StoreAlias";
                    else if (isDup) status = "Duplicate";

                    diagList.Add(new PathDiagItem
                    {
                        Scope = scope,
                        RawPath = trimmed,
                        ExpandedPath = expanded,
                        Status = status,
                        ToolCount = isSysCore ? -1 : toolCount
                    });
                }

                if (!exists || isSysCore || files == null || !scannedDirs.Add(norm)) continue;

                if (norm.EndsWith(@"\Microsoft\WinGet\Links", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string file in files) ScanPortableCommand(file, items);
                    continue;
                }
                ScanPathPackages(expanded, items);
                foreach (string f in files)
                {
                    string fileName = Path.GetFileName(f);
                    Product p = Catalog.MatchExe(fileName);
                    if (p == null) { InspectCommand(f, items, "PATH"); continue; }

                    // 过滤 WindowsApps 下的 0 字节应用执行别名（如未安装时跳转商店的 python.exe）
                    if (isWindowsApps && IsAppExecutionAliasStub(f)) continue;

                    AddExeEnvItems(p, f, expanded, items);
                }
            }
        }

        internal static void AddExeEnvItems(Product p, string exeFile, string dir, List<EnvItem> items)
        {
            if (p.Name == ".NET SDK")
            {
                string root = NormalizeInstallRoot(dir, p.Name);
                List<string> sdkVers = DetectDotNetSdkVersions(root);
                // 该目录下无 sdk 子目录（例如 32 位仅含 Host/Runtime 的 Program Files (x86)\dotnet），不误报为 SDK
                for (int i = 0; i < sdkVers.Count; i++)
                {
                    var netItem = new EnvItem
                    {
                        Name = p.Name,
                        Language = p.Language,
                        Url = p.Url,
                        Version = sdkVers[i],
                        Path = root,
                        ExePath = exeFile,
                        Source = "PATH: " + exeFile,
                        InPath = true
                    };
                    netItem.Sources.Add("PATH");
                    items.Add(netItem);
                }
                return;
            }
            EnvItem resolved = BuildExeEnvItem(p, exeFile, dir);
            if (resolved != null) items.Add(resolved);
        }

        static EnvItem BuildExeEnvItem(Product p, string exeFile, string dir)
        {
            string actualExe = exeFile;
            string actualDir = dir;
            string ver = "";

            // 特殊处理 1: Python 3.14+ Python Install Manager (AppData\Local\Python\bin\python.exe)
            if (p.Name == "Python" && dir.IndexOf(@"\Python\bin", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                string targetHint = exeFile + ".__target__";
                try
                {
                    if (File.Exists(targetHint))
                    {
                        string targetExe = File.ReadAllText(targetHint, Encoding.UTF8).Trim();
                        if (File.Exists(targetExe))
                        {
                            actualExe = targetExe;
                            actualDir = Path.GetDirectoryName(targetExe);
                        }
                    }
                    else
                    {
                        DirectoryInfo parent = Directory.GetParent(dir);
                        if (parent != null && parent.Exists)
                        {
                            string[] cores = Directory.GetDirectories(parent.FullName, "pythoncore-*");
                            if (cores.Length > 0)
                            {
                                Array.Sort(cores, StringComparer.OrdinalIgnoreCase);
                                string candidate = Path.Combine(cores[cores.Length - 1], "python.exe");
                                if (File.Exists(candidate))
                                {
                                    actualExe = candidate;
                                    actualDir = cores[cores.Length - 1];
                                }
                            }
                        }
                    }
                }
                catch { }
            }

            ver = FileVer(actualExe);
            actualDir = NormalizeInstallRoot(actualDir, p.Name);

            var it = new EnvItem();
            it.Name = p.Name;
            it.Language = p.Language;
            it.Url = p.Url;
            it.Version = ver;
            it.Path = actualDir;
            it.ExePath = actualExe;
            it.Source = "PATH: " + exeFile;
            it.Sources.Add("PATH");
            it.InPath = true;
            return it;
        }

        static void ScanDirs(List<EnvItem> items)
        {
            var standardRoots = new List<string>();
            AddUnique(standardRoots, Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles));
            AddUnique(standardRoots, Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86));
            AddUnique(standardRoots, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs"));
            AddUnique(standardRoots, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Python"));
            AddUnique(standardRoots, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

            foreach (string root in standardRoots)
            {
                foreach (string dir in ChildDirs(root))
                {
                    CheckDir(dir, items);
                }
            }

            // 扫描各固定磁盘根目录下的一级及受控二级开发目录（严格剪枝游戏库、回收站、网盘与系统目录）
            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if (d.DriveType != DriveType.Fixed || !d.IsReady) continue;
                    foreach (string topDir in ChildDirs(d.RootDirectory.FullName))
                    {
                        string name = Path.GetFileName(topDir.TrimEnd('\\'));
                        if (string.IsNullOrEmpty(name) || name.StartsWith(".") || SkipRootFolders.Contains(name))
                            continue;

                        CheckDir(topDir, items);
                        InspectProjectMarkers(topDir, items);

                        // 仅当一级目录子文件夹数量合理（<= 40，避免大仓库或媒体库 I/O 风暴）时才探测二级目录
                        List<string> subDirs = ChildDirsCapped(topDir, 40);
                        for (int i = 0; i < subDirs.Count; i++)
                        {
                            CheckDir(subDirs[i], items);
                            InspectProjectMarkers(subDirs[i], items);
                        }
                    }
                }
            }
            catch { }
        }

        static void CheckDir(string dir, List<EnvItem> items)
        {
            string name = Path.GetFileName(dir.TrimEnd('\\'));
            if (string.IsNullOrEmpty(name) || name.StartsWith(".") || SkipRootFolders.Contains(name)) return;
            if (InstallHint.IsMatch(name)) InspectInstall(dir, items, "Folder");
            // 单独的 Rust 可能是游戏。仅在目录内找到编译器或 Cargo 时才纳入扫描。
            Product p = name.Equals("Rust", StringComparison.OrdinalIgnoreCase)
                ? Catalog.MatchExe("rustc.exe") : Catalog.MatchName(name);
            if (p == null) return;

            if (p.Name == ".NET SDK")
            {
                List<string> sdkVers = DetectDotNetSdkVersions(dir);
                if (sdkVers.Count == 0) return;
                string cleanDir = CleanPath(dir);
                string dotnetExe = Path.Combine(cleanDir, "dotnet.exe");
                string exeFoundNet = File.Exists(dotnetExe) ? dotnetExe : "";
                for (int i = 0; i < sdkVers.Count; i++)
                {
                    var netItem = new EnvItem
                    {
                        Name = p.Name,
                        Language = p.Language,
                        Url = p.Url,
                        Path = cleanDir,
                        ExePath = exeFoundNet,
                        Version = sdkVers[i],
                        Source = L.T("目录: ", "Folder: ") + name
                    };
                    netItem.Sources.Add("Folder");
                    items.Add(netItem);
                }
                return;
            }

            string exeFound;
            string ver = FindVer(p, dir, out exeFound);
            // 目录名泛匹配但里面没有任何特征可执行文件时，避免把普通同名项目文件夹误判成安装环境
            if (p.Exes.Length > 0 && string.IsNullOrEmpty(exeFound)) return;

            var it = new EnvItem();
            it.Name = p.Name;
            it.Language = p.Language;
            it.Url = p.Url;
            it.Path = CleanPath(dir);
            it.ExePath = exeFound ?? "";
            it.Source = L.T("目录: ", "Folder: ") + name;
            it.Sources.Add("Folder");
            it.Version = ver;
            items.Add(it);
        }

        static List<string> DetectDotNetSdkVersions(string dotnetRoot)
        {
            var valid = new List<string>();
            if (string.IsNullOrEmpty(dotnetRoot)) return valid;
            try
            {
                string sdkDir = Path.Combine(dotnetRoot, "sdk");
                if (!Directory.Exists(sdkDir)) return valid;
                string[] versions = Directory.GetDirectories(sdkDir);
                for (int i = 0; i < versions.Length; i++)
                {
                    string v = Path.GetFileName(versions[i]);
                    if (!string.IsNullOrEmpty(v) && char.IsDigit(v[0])) valid.Add(v);
                }
                valid.Sort(CompareVersionStrings);
            }
            catch { valid.Clear(); }
            return valid;
        }

        static string FindVer(Product p, string dir, out string foundExe)
        {
            foundExe = "";
            if (p.Exes.Length == 0) return "";
            string[] subs = { "", "bin", "cmd", "Scripts" };
            foreach (string sub in subs)
            {
                string d = sub.Length == 0 ? dir : Path.Combine(dir, sub);
                foreach (string exe in p.Exes)
                {
                    string f = Path.Combine(d, exe);
                    try
                    {
                        if (File.Exists(f))
                        {
                            foundExe = f;
                            return FileVer(f);
                        }
                    }
                    catch { }
                }
            }
            return "";
        }

        static string FileVer(string f)
        {
            try
            {
                FileVersionInfo v = FileVersionInfo.GetVersionInfo(f);
                string s = v.ProductVersion;
                if (string.IsNullOrEmpty(s)) s = v.FileVersion;
                return CleanVersion(s);
            }
            catch { return ""; }
        }

        static string CleanVersion(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = CommitSuffixRegex.Replace(raw.Trim(), "").Trim();
            // 清洗 Git for Windows 冗余后缀 ".windows.1" -> 保留简明可读
            s = Regex.Replace(s, @"\.windows\.(\d+)$", ".$1", RegexOptions.IgnoreCase);
            return s;
        }

        static string CleanPath(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = raw.Trim().Trim('"').Trim();
            if (s.Length > 3) s = s.TrimEnd('\\', '/');
            return s;
        }

        static string NormalizePathKey(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            string s = path.Trim().Trim('"').Replace('/', '\\');
            if (s.Length > 3) s = s.TrimEnd('\\');
            return s;
        }

        static string NormalizeInstallRoot(string dir, string productName)
        {
            string cleaned = CleanPath(dir);
            if (string.IsNullOrEmpty(cleaned)) return "";
            try
            {
                // 保留 AppData\Local\Python\pythoncore-* 原路径，不向上折叠
                string leaf = Path.GetFileName(cleaned);
                if (SubdirBinNames.Contains(leaf))
                {
                    DirectoryInfo parent = Directory.GetParent(cleaned);
                    if (parent != null)
                    {
                        string pName = parent.Name;
                        if (!string.IsNullOrEmpty(pName) &&
                            parent.Parent != null &&
                            !pName.Equals("Local", StringComparison.OrdinalIgnoreCase) &&
                            !pName.Equals("Roaming", StringComparison.OrdinalIgnoreCase) &&
                            !pName.Equals("Program Files", StringComparison.OrdinalIgnoreCase) &&
                            !pName.Equals("Program Files (x86)", StringComparison.OrdinalIgnoreCase) &&
                            !(productName == "Python" && pName.Equals("Python", StringComparison.OrdinalIgnoreCase)))
                        {
                            return CleanPath(parent.FullName);
                        }
                    }
                }
            }
            catch { }
            return cleaned;
        }

        static string LookupSdkInstallDir(string productName)
        {
            try
            {
                if (productName == "Windows SDK")
                {
                    RegistryView[] views = { RegistryView.Registry32, RegistryView.Registry64 };
                    foreach (RegistryView v in views)
                    {
                        using (var bk = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, v))
                        using (var rk = bk.OpenSubKey(@"SOFTWARE\Microsoft\Windows Kits\Installed Roots"))
                        {
                            if (rk == null) continue;
                            string root = rk.GetValue("KitsRoot10") as string;
                            if (!string.IsNullOrEmpty(root) && Directory.Exists(root)) return CleanPath(root);
                        }
                    }
                }
                else if (productName == ".NET Framework SDK")
                {
                    string defDir = @"C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A";
                    if (Directory.Exists(defDir)) return defDir;
                }
            }
            catch { }
            return "";
        }

        static string InferInstallDir(string displayIcon, string uninstallString)
        {
            string[] candidates = { displayIcon, uninstallString };
            for (int i = 0; i < candidates.Length; i++)
            {
                string raw = candidates[i];
                if (string.IsNullOrEmpty(raw)) continue;
                string exe = ExtractExeFromCommand(raw);
                if (string.IsNullOrEmpty(exe)) continue;
                if (exe.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (exe.IndexOf(@"\Windows\Installer", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (exe.IndexOf(@"\Package Cache\", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                try
                {
                    if (File.Exists(exe))
                    {
                        string dir = Path.GetDirectoryName(exe);
                        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return dir;
                    }
                }
                catch { }
            }
            return "";
        }

        static string ExtractExeFromCommand(string cmd)
        {
            string s = cmd.Trim();
            // 处理 DisplayIcon 的 ",0" 索引后缀
            int commaIdx = s.LastIndexOf(',');
            if (commaIdx > 0 && commaIdx > s.Length - 5)
            {
                string tail = s.Substring(commaIdx + 1).Trim();
                int dummy;
                if (int.TryParse(tail, out dummy)) s = s.Substring(0, commaIdx).Trim();
            }
            if (s.StartsWith("\""))
            {
                int end = s.IndexOf('"', 1);
                if (end > 1) return s.Substring(1, end - 1);
            }
            int exeIdx = s.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIdx > 0) return s.Substring(0, exeIdx + 4).Trim('"');
            return "";
        }

        static bool IsAppExecutionAliasStub(string filePath)
        {
            try
            {
                var fi = new FileInfo(filePath);
                if (!fi.Exists) return true;
                if (fi.Length == 0) return true;
                if ((fi.Attributes & FileAttributes.ReparsePoint) != 0 && fi.Length < 1024) return true;
            }
            catch { return true; }
            return false;
        }

        static bool HasZeroByteAlias(string dir)
        {
            try
            {
                string py = Path.Combine(dir, "python.exe");
                if (File.Exists(py) && new FileInfo(py).Length == 0) return true;
                string py3 = Path.Combine(dir, "python3.exe");
                if (File.Exists(py3) && new FileInfo(py3).Length == 0) return true;
            }
            catch { }
            return false;
        }

        public static List<EnvItem> Dedup(List<EnvItem> items)
        {
            var map = new Dictionary<string, EnvItem>(StringComparer.OrdinalIgnoreCase);
            var order = new List<EnvItem>();
            foreach (EnvItem it in items)
            {
                string loc = NormalizePathKey(it.Path ?? "");
                if (loc.Length == 0) loc = it.Source ?? "";
                string key = it.Name + "|" + loc;
                if (it.Name == "Windows SDK" || it.Name == ".NET SDK")
                    key += "|" + it.Version;
                EnvItem old;
                if (map.TryGetValue(key, out old))
                {
                    MergeInto(old, it);
                    continue;
                }
                if (it.Sources.Count == 0 && !string.IsNullOrEmpty(it.Source))
                    it.Sources.Add(GuessSourceTag(it.Source));
                map[key] = it;
                order.Add(it);
            }
            return order;
        }

        internal static List<EnvItem> SmartMerge(List<EnvItem> items, HashSet<string> validPathRoots)
        {
            // 将无路径的注册表项（如 MSI 安装的 Node.js / .NET SDK / GitHub CLI / WSL）与同名实路径项智能合并
            var withPath = new List<EnvItem>();
            var withoutPath = new List<EnvItem>();
            foreach (EnvItem it in items)
            {
                if (!string.IsNullOrEmpty(it.Path)) withPath.Add(it);
                else withoutPath.Add(it);
            }

            foreach (EnvItem orphan in withoutPath)
            {
                EnvItem target = null;
                for (int i = 0; i < withPath.Count; i++)
                {
                    if (!string.Equals(withPath[i].Name, orphan.Name, StringComparison.OrdinalIgnoreCase))
                        continue;
                    // 并存的 SDK 必须精确匹配版本，避免把卸载命令关联到其他版本。
                    bool exactVersion = orphan.Name == ".NET SDK" || orphan.Name == "Windows SDK";
                    if (exactVersion
                        ? string.Equals(withPath[i].Version, orphan.Version, StringComparison.OrdinalIgnoreCase)
                        : VersionsCompatible(withPath[i].Version, orphan.Version))
                    {
                        target = withPath[i];
                        break;
                    }
                }

                if (target != null)
                {
                    MergeInto(target, orphan);
                }
                else
                {
                    withPath.Add(orphan);
                }
            }

            // 标记每个环境是否已在系统/用户 PATH 中生效
            for (int i = 0; i < withPath.Count; i++)
            {
                EnvItem it = withPath[i];
                if (!it.InPath && !string.IsNullOrEmpty(it.Path))
                {
                    string norm = NormalizePathKey(it.Path);
                    if (validPathRoots.Contains(norm) ||
                        validPathRoots.Contains(norm + "\\bin") ||
                        validPathRoots.Contains(norm + "\\cmd") ||
                        validPathRoots.Contains(norm + "\\Scripts"))
                    {
                        it.InPath = true;
                    }
                }
            }

            return withPath;
        }

        static bool VersionsCompatible(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return true;
            string ma = MajorMinor(a);
            string mb = MajorMinor(b);
            return string.Equals(ma, mb, StringComparison.OrdinalIgnoreCase);
        }

        static string MajorMinor(string v)
        {
            string[] parts = v.Split('.', ' ', '-', '+');
            if (parts.Length >= 2) return parts[0] + "." + parts[1];
            return parts.Length == 1 ? parts[0] : v;
        }

        static void MergeInto(EnvItem target, EnvItem incoming)
        {
            if (string.IsNullOrEmpty(target.Uninstall) && !string.IsNullOrEmpty(incoming.Uninstall))
                target.Uninstall = incoming.Uninstall;
            if (string.IsNullOrEmpty(target.Version) && !string.IsNullOrEmpty(incoming.Version))
                target.Version = incoming.Version;
            if (string.IsNullOrEmpty(target.Path) && !string.IsNullOrEmpty(incoming.Path))
                target.Path = incoming.Path;
            if (string.IsNullOrEmpty(target.ExePath) && !string.IsNullOrEmpty(incoming.ExePath))
                target.ExePath = incoming.ExePath;
            if (incoming.InPath) target.InPath = true;

            if (incoming.Sources != null)
            {
                for (int i = 0; i < incoming.Sources.Count; i++)
                {
                    string s = incoming.Sources[i];
                    if (!target.Sources.Contains(s)) target.Sources.Add(s);
                }
            }
            string tag = GuessSourceTag(incoming.Source);
            if (!string.IsNullOrEmpty(tag) && !target.Sources.Contains(tag))
                target.Sources.Add(tag);

            if (!string.IsNullOrEmpty(incoming.Source) &&
                !string.IsNullOrEmpty(target.Source) &&
                target.Source.IndexOf(incoming.Source, StringComparison.OrdinalIgnoreCase) < 0 &&
                target.Source.Length < 180)
            {
                target.Source = target.Source + " · " + incoming.Source;
            }
            else if (string.IsNullOrEmpty(target.Source))
            {
                target.Source = incoming.Source;
            }
        }

        static string GuessSourceTag(string src)
        {
            if (string.IsNullOrEmpty(src)) return "";
            if (src.StartsWith("PATH", StringComparison.OrdinalIgnoreCase)) return "PATH";
            if (src.StartsWith("MSIX:")) return "MSIX";
            if (src.StartsWith("注册表") || src.StartsWith("Registry", StringComparison.OrdinalIgnoreCase)) return "Registry";
            if (src.StartsWith("目录") || src.StartsWith("Folder", StringComparison.OrdinalIgnoreCase)) return "Folder";
            return "Local";
        }

        public static List<EnvItem> Sort(List<EnvItem> items)
        {
            items.Sort(delegate(EnvItem a, EnvItem b)
            {
                int c = string.Compare(a.Language, b.Language, StringComparison.OrdinalIgnoreCase);
                if (c != 0) return c;
                c = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                if (c != 0) return c;
                c = CompareVersionStrings(a.Version, b.Version);
                if (c != 0) return c;
                return string.Compare(a.Path, b.Path, StringComparison.OrdinalIgnoreCase);
            });
            return items;
        }

        static int CompareVersionStrings(string a, string b)
        {
            if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase)) return 0;
            if (string.IsNullOrEmpty(a)) return -1;
            if (string.IsNullOrEmpty(b)) return 1;
            string[] pa = Regex.Split(a, @"[^0-9]+");
            string[] pb = Regex.Split(b, @"[^0-9]+");
            int len = Math.Min(pa.Length, pb.Length);
            for (int i = 0; i < len; i++)
            {
                int na, nb;
                bool okA = int.TryParse(pa[i], out na);
                bool okB = int.TryParse(pb[i], out nb);
                if (okA && okB && na != nb) return na.CompareTo(nb);
            }
            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }

        public static MachineProfile ProbeSystem()
        {
            var profile = new MachineProfile();
            profile.MachineName = Environment.MachineName;
            profile.UserName = Environment.UserName;
            profile.CpuCores = Environment.ProcessorCount;
            profile.Architecture = Environment.Is64BitOperatingSystem ? "x64 (64-bit)" : "x86 (32-bit)";

            try
            {
                using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                {
                    using (var nt = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                    {
                        if (nt != null)
                        {
                            string prod = (nt.GetValue("ProductName") as string) ?? "Windows";
                            string dispVer = (nt.GetValue("DisplayVersion") as string) ?? "";
                            string buildStr = (nt.GetValue("CurrentBuild") as string) ?? "";
                            object ubrObj = nt.GetValue("UBR");
                            int buildNum;
                            if (int.TryParse(buildStr, out buildNum) && buildNum >= 22000 && prod.StartsWith("Windows 10"))
                            {
                                prod = "Windows 11" + prod.Substring("Windows 10".Length);
                            }
                            profile.OsName = string.IsNullOrEmpty(dispVer) ? prod : (prod + " (" + dispVer + ")");
                            profile.OsBuild = ubrObj != null ? (buildStr + "." + ubrObj) : buildStr;
                        }
                    }
                    using (var cpu = baseKey.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                    {
                        if (cpu != null)
                        {
                            profile.CpuName = ((cpu.GetValue("ProcessorNameString") as string) ?? "").Trim();
                        }
                    }
                }
            }
            catch { }

            if (string.IsNullOrEmpty(profile.OsName))
                profile.OsName = Environment.OSVersion.VersionString;

            try
            {
                var mem = new MEMORYSTATUSEX();
                mem.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
                if (GlobalMemoryStatusEx(ref mem) && mem.ullTotalPhys > 0)
                {
                    profile.TotalMemoryMB = (long)(mem.ullTotalPhys / (1024UL * 1024UL));
                    profile.AvailableMemoryMB = (long)(mem.ullAvailPhys / (1024UL * 1024UL));
                    profile.MemoryUsedPercent = (int)mem.dwMemoryLoad;
                }
            }
            catch { }

            try
            {
                using (Process proc = Process.GetCurrentProcess())
                {
                    profile.ProcessMemoryMB = Math.Round(proc.WorkingSet64 / (1024.0 * 1024.0), 1);
                }
            }
            catch { }

            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if (d.DriveType != DriveType.Fixed || !d.IsReady || d.TotalSize <= 0) continue;
                    double total = Math.Round(d.TotalSize / (1024.0 * 1024.0 * 1024.0), 1);
                    double free = Math.Round(d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0), 1);
                    int usedPct = (int)Math.Round(((d.TotalSize - d.AvailableFreeSpace) * 100.0) / d.TotalSize);
                    string label = "";
                    try { label = d.VolumeLabel ?? ""; } catch { }
                    profile.Disks.Add(new DiskVolumeInfo
                    {
                        Name = d.Name.TrimEnd('\\'),
                        Label = label,
                        TotalGB = total,
                        FreeGB = free,
                        UsedPercent = Math.Max(0, Math.Min(100, usedPct))
                    });
                }
            }
            catch { }

            return profile;
        }

        static List<EnvVarItem> ProbeTrackedEnvVars()
        {
            var result = new List<EnvVarItem>(TrackedEnvKeys.Length);
            for (int i = 0; i < TrackedEnvKeys.Length; i++)
            {
                string key = TrackedEnvKeys[i];
                string val = null;
                string scope = "";
                try
                {
                    val = Environment.GetEnvironmentVariable(key, EnvironmentVariableTarget.User);
                    if (!string.IsNullOrEmpty(val)) scope = "User";
                    else
                    {
                        val = Environment.GetEnvironmentVariable(key, EnvironmentVariableTarget.Machine);
                        if (!string.IsNullOrEmpty(val)) scope = "Machine";
                        else
                        {
                            val = Environment.GetEnvironmentVariable(key);
                            if (!string.IsNullOrEmpty(val)) scope = "Process";
                        }
                    }
                }
                catch { }

                bool exists = !string.IsNullOrEmpty(val);
                bool valid = false;
                if (exists)
                {
                    try
                    {
                        string expanded = Environment.ExpandEnvironmentVariables(val);
                        string[] paths = key == "PYTHONPATH" || key == "GOPATH"
                            ? expanded.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries) : new[] { expanded };
                        valid = paths.Length > 0;
                        foreach (string path in paths)
                        {
                            string part = CleanPath(path);
                            if (!Directory.Exists(part) && !File.Exists(part)) { valid = false; break; }
                        }
                    }
                    catch { }
                }

                result.Add(new EnvVarItem
                {
                    Key = key,
                    Value = val ?? "",
                    Scope = scope,
                    Exists = exists,
                    PathValid = valid
                });
            }
            return result;
        }

        static void AddUnique(List<string> l, string s)
        {
            if (!string.IsNullOrEmpty(s) && !l.Contains(s)) l.Add(s);
        }

        static List<string> ChildDirs(string parent)
        {
            var l = new List<string>();
            if (string.IsNullOrEmpty(parent)) return l;
            try
            {
                if (Directory.Exists(parent)) l.AddRange(Directory.GetDirectories(parent));
            }
            catch { }
            return l;
        }

        static List<string> ChildDirsCapped(string parent, int maxCount)
        {
            var l = new List<string>();
            if (string.IsNullOrEmpty(parent)) return l;
            try
            {
                int count = 0;
                foreach (string d in Directory.EnumerateDirectories(parent))
                {
                    l.Add(d);
                    count++;
                    if (count > maxCount)
                    {
                        l.Clear();
                        return l;
                    }
                }
            }
            catch { l.Clear(); }
            return l;
        }

        // 逐字段生成报告 JSON，保持现有前端和命令行字段兼容。
        public static string ToJson(ScanReport r)
        {
            var sb = new StringBuilder(16384);
            sb.Append('{');
            sb.Append("\"scannedAt\":").Append(JStr(r.ScannedAt)).Append(',');
            sb.Append("\"elapsedMs\":").Append(r.ElapsedMs).Append(',');
            sb.Append("\"healthScore\":").Append(r.HealthScore).Append(',');
            sb.Append("\"defaultLang\":").Append(JStr(L.En ? "en" : "zh")).Append(',');
            sb.Append("\"appVersion\":").Append(JStr("2.0.0")).Append(',');

            // SystemInfo
            MachineProfile s = r.SystemInfo ?? new MachineProfile();
            sb.Append("\"system\":{");
            sb.Append("\"osName\":").Append(JStr(s.OsName)).Append(',');
            sb.Append("\"osBuild\":").Append(JStr(s.OsBuild)).Append(',');
            sb.Append("\"arch\":").Append(JStr(s.Architecture)).Append(',');
            sb.Append("\"machineName\":").Append(JStr(s.MachineName)).Append(',');
            sb.Append("\"userName\":").Append(JStr(s.UserName)).Append(',');
            sb.Append("\"cpuName\":").Append(JStr(s.CpuName)).Append(',');
            sb.Append("\"cpuCores\":").Append(s.CpuCores).Append(',');
            sb.Append("\"totalMemMB\":").Append(s.TotalMemoryMB).Append(',');
            sb.Append("\"availMemMB\":").Append(s.AvailableMemoryMB).Append(',');
            sb.Append("\"memUsedPct\":").Append(s.MemoryUsedPercent).Append(',');
            sb.Append("\"procMemMB\":").Append(s.ProcessMemoryMB.ToString("0.0", CultureInfo.InvariantCulture)).Append(',');
            sb.Append("\"disks\":[");
            for (int i = 0; i < s.Disks.Count; i++)
            {
                if (i > 0) sb.Append(',');
                DiskVolumeInfo d = s.Disks[i];
                sb.Append('{');
                sb.Append("\"name\":").Append(JStr(d.Name)).Append(',');
                sb.Append("\"label\":").Append(JStr(d.Label)).Append(',');
                sb.Append("\"totalGB\":").Append(d.TotalGB.ToString("0.0", CultureInfo.InvariantCulture)).Append(',');
                sb.Append("\"freeGB\":").Append(d.FreeGB.ToString("0.0", CultureInfo.InvariantCulture)).Append(',');
                sb.Append("\"usedPct\":").Append(d.UsedPercent);
                sb.Append('}');
            }
            sb.Append("]},");

            // Items
            sb.Append("\"items\":[");
            for (int i = 0; i < r.Items.Count; i++)
            {
                if (i > 0) sb.Append(',');
                EnvItem it = r.Items[i];
                bool dirExists = !string.IsNullOrEmpty(it.Path) && SafeDirExists(it.Path);
                sb.Append('{');
                sb.Append("\"id\":").Append(i).Append(',');
                sb.Append("\"name\":").Append(JStr(it.Name)).Append(',');
                sb.Append("\"language\":").Append(JStr(it.Language)).Append(',');
                sb.Append("\"version\":").Append(JStr(it.Version)).Append(',');
                sb.Append("\"path\":").Append(JStr(it.Path)).Append(',');
                sb.Append("\"exePath\":").Append(JStr(it.ExePath)).Append(',');
                sb.Append("\"source\":").Append(JStr(it.Source)).Append(',');
                sb.Append("\"uninstall\":").Append(JStr(it.Uninstall)).Append(',');
                sb.Append("\"url\":").Append(JStr(it.Url)).Append(',');
                sb.Append("\"inPath\":").Append(it.InPath ? "true" : "false").Append(',');
                sb.Append("\"dirExists\":").Append(dirExists ? "true" : "false").Append(',');
                sb.Append("\"hasUninstall\":").Append(!string.IsNullOrEmpty(it.Uninstall) ? "true" : "false").Append(',');
                sb.Append("\"sources\":[");
                for (int j = 0; j < it.Sources.Count; j++)
                {
                    if (j > 0) sb.Append(',');
                    sb.Append(JStr(it.Sources[j]));
                }
                sb.Append("]}");
            }
            sb.Append("],");

            // PathEntries
            sb.Append("\"pathEntries\":[");
            for (int i = 0; i < r.PathEntries.Count; i++)
            {
                if (i > 0) sb.Append(',');
                PathDiagItem p = r.PathEntries[i];
                sb.Append('{');
                sb.Append("\"scope\":").Append(JStr(p.Scope)).Append(',');
                sb.Append("\"raw\":").Append(JStr(p.RawPath)).Append(',');
                sb.Append("\"expanded\":").Append(JStr(p.ExpandedPath)).Append(',');
                sb.Append("\"status\":").Append(JStr(p.Status)).Append(',');
                sb.Append("\"toolCount\":").Append(p.ToolCount);
                sb.Append('}');
            }
            sb.Append("],");

            // EnvVars
            sb.Append("\"envVars\":[");
            for (int i = 0; i < r.EnvVars.Count; i++)
            {
                if (i > 0) sb.Append(',');
                EnvVarItem ev = r.EnvVars[i];
                sb.Append('{');
                sb.Append("\"key\":").Append(JStr(ev.Key)).Append(',');
                sb.Append("\"value\":").Append(JStr(ev.Value)).Append(',');
                sb.Append("\"scope\":").Append(JStr(ev.Scope)).Append(',');
                sb.Append("\"exists\":").Append(ev.Exists ? "true" : "false").Append(',');
                sb.Append("\"pathValid\":").Append(ev.PathValid ? "true" : "false");
                sb.Append('}');
            }
            sb.Append("],");

            // Catalog
            sb.Append("\"catalog\":[");
            for (int i = 0; i < Catalog.Downloads.Length; i++)
            {
                if (i > 0) sb.Append(',');
                DownloadEntry cp = Catalog.Downloads[i];
                sb.Append('{');
                sb.Append("\"name\":").Append(JStr(cp.Name)).Append(',');
                sb.Append("\"language\":").Append(JStr(cp.Language)).Append(',');
                sb.Append("\"url\":").Append(JStr(cp.Url)).Append(',');
                sb.Append("\"guide\":").Append(cp.Guide ? "true" : "false").Append(',');
                sb.Append("\"keywords\":").Append(JStr(cp.Keywords)).Append(',');
                sb.Append("\"exes\":[");
                for (int k = 0; k < cp.Exes.Length; k++)
                {
                    if (k > 0) sb.Append(',');
                    sb.Append(JStr(cp.Exes[k]));
                }
                sb.Append("]}");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        static bool SafeDirExists(string p)
        {
            try { return Directory.Exists(p); } catch { return false; }
        }

        public static string JStr(string s)
        {
            if (s == null) return "\"\"";
            var sb = new StringBuilder(s.Length + 8);
            sb.Append('"');
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ') sb.AppendFormat("\\u{0:X4}", (int)c);
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}
