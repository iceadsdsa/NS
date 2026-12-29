using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace NS
{
    // 桌面模式直接与内嵌页面通信。仅开发预览和显式无界面模式使用回环服务器。
    internal sealed class AppHostContext : ApplicationContext
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        readonly Form marshalingWindow;
        readonly LocalUiServer server;
        readonly DesktopWindow desktop;
        volatile ScanReport latestReport;
        readonly object scanLock = new object();
        bool exiting;
        internal Func<string, string, System.Threading.Tasks.Task<bool>> FolderLauncher = SystemLauncher.OpenFolderAsync;
        internal Func<Uri, System.Threading.Tasks.Task<bool>> SiteLauncher = SystemLauncher.LaunchSiteAsync;

        public string ServerUrl { get { return server == null ? "" : server.EntryUrl; } }

        public AppHostContext(bool headlessServe)
        {
            if (!headlessServe)
            {
                desktop = new DesktopWindow(HandleRpcCommand, OpenLocation);
                MainForm = marshalingWindow = desktop;
                return;
            }

            marshalingWindow = new Form { ShowInTaskbar = false };
            IntPtr forceHandle = marshalingWindow.Handle;
            server = new LocalUiServer(HandleRpcCommand, ShutdownHost);
            Console.WriteLine("NS_READY_URL=" + server.EntryUrl);
            Console.Out.Flush();
        }

        string HandleRpcCommand(string json)
        {
            string cmd = MiniJson.GetString(json, "cmd");
            if (string.IsNullOrEmpty(cmd)) return "{\"ok\":false}";

            switch (cmd)
            {
                case "ready":
                case "scan":
                case "scanSync":
                    // 每个请求已经在工作线程运行，直接响应，避免首屏依赖事件流建立顺序。
                    lock (scanLock)
                    {
                        try
                        {
                            var report = Scanner.ScanFull(null);
                            RefreshProcessMemory(report);
                            string data = Scanner.ToJson(report);
                            latestReport = report;
                            return "{\"type\":\"scanResult\",\"data\":" + data + "}";
                        }
                        catch (Exception ex)
                        {
                            return "{\"type\":\"scanError\",\"message\":" + Scanner.JStr(ex.Message) + "}";
                        }
                    }

                case "openEnvironmentSettings":
                    OpenEnvironmentSettings();
                    return "{\"ok\":true}";

                case "openDir":
                    OpenLocation(MiniJson.GetString(json, "path"), MiniJson.GetString(json, "exePath"));
                    return "{\"ok\":true}";

                case "openUrl":
                    OpenExternalUrl(MiniJson.GetString(json, "url"));
                    return "{\"ok\":true}";

                case "uninstall":
                    RunValidatedUninstall(MiniJson.GetInt(json, "id", -1), MiniJson.GetString(json, "name"));
                    return "{\"ok\":true}";

                case "copy":
                    CopyToClipboard(MiniJson.GetString(json, "text"), MiniJson.GetString(json, "label"));
                    return "{\"ok\":true}";

                case "export":
                    ExportReportToFile(MiniJson.GetString(json, "format"), MiniJson.GetString(json, "content"));
                    return "{\"ok\":true}";

                case "lang":
                    string lang = MiniJson.GetString(json, "lang");
                    L.En = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase);
                    return "{\"ok\":true}";

                case "quit":
                    SafeUi(ShutdownHost);
                    return "{\"ok\":true}";
            }

            return "{\"ok\":true}";
        }

        static void RefreshProcessMemory(ScanReport report)
        {
            if (report == null || report.SystemInfo == null) return;
            try
            {
                GC.Collect(0, GCCollectionMode.Optimized);
                using (Process proc = Process.GetCurrentProcess())
                {
                    report.SystemInfo.ProcessMemoryMB = Math.Round(proc.WorkingSet64 / (1024.0 * 1024.0), 1);
                }
            }
            catch { }
        }

        void OpenLocation(string folderPath, string exePath)
        {
            // 浏览器预览的 RPC 来自工作线程。Windows 启动器需要在 UI 线程调用。
            SafeUi(async delegate
            {
                try
                {
                    if (!await FolderLauncher(folderPath, exePath))
                        SendToast("warn", L.T("目录不存在或无法访问，请重新扫描。", "Folder unavailable. Please rescan."));
                }
                catch (Exception ex)
                {
                    SendToast("error", L.T("无法打开目录：", "Could not open folder: ") + ex.GetBaseException().Message);
                }
            });
        }

        void OpenEnvironmentSettings()
        {
            // 固定系统路径和入口，页面不能指定程序、参数或变量值。
            string system = Environment.SystemDirectory;
            try
            {
                using (Process process = Process.Start(new ProcessStartInfo
                {
                    FileName = Path.Combine(system, "rundll32.exe"),
                    Arguments = "\"" + Path.Combine(system, "sysdm.cpl") + "\",EditEnvironmentVariables",
                    WorkingDirectory = system,
                    UseShellExecute = false
                })) { }
            }
            catch (Exception)
            {
                SendToast("error", L.T("无法打开设置。请按 Win + R，运行 sysdm.cpl，选择“高级” → “环境变量”。",
                    "Open sysdm.cpl with Win + R, then select Advanced → Environment Variables."));
            }
        }

        void OpenExternalUrl(string url)
        {
            Uri site = SystemLauncher.OfficialSite(url);
            if (site == null)
            {
                SendToast("warn", L.T("未找到有效的官网地址。", "No valid official URL."));
                return;
            }
            SafeUi(async delegate
            {
                try
                {
                    if (await SiteLauncher(site)) return;
                }
                catch (Exception ex) { Debug.WriteLine(ex); }
                if (exiting || marshalingWindow.IsDisposed) return;
                try
                {
                    if (desktop != null) await desktop.ShowOfficialSiteAsync(site);
                    else SendToast("error", L.T("请在浏览器中打开 ", "Open in your browser: ") + site.AbsoluteUri);
                }
                catch (Exception ex)
                {
                    SendToast("error", L.T("无法打开官网：", "Could not open website: ") + ex.GetBaseException().Message);
                }
            });
        }

        void RunValidatedUninstall(int itemId, string expectedName)
        {
            var report = latestReport;
            if (report == null || itemId < 0 || itemId >= report.Items.Count)
            {
                SendToast("error", L.T("未找到对应的环境记录，请重新扫描后再试", "Environment record not found; rescan first"));
                return;
            }
            EnvItem item = report.Items[itemId];
            if (!string.IsNullOrEmpty(expectedName) &&
                !string.Equals(item.Name, expectedName, StringComparison.OrdinalIgnoreCase))
            {
                SendToast("error", L.T("环境条目状态已变更，请重新扫描", "Environment list changed; please rescan"));
                return;
            }
            if (string.IsNullOrEmpty(item.Uninstall))
            {
                SendToast("warn", item.Name + L.T(" 未登记官方卸载程序，请在 Windows 设置 > 应用中卸载",
                    " has no registered uninstaller; use Windows Settings > Apps"));
                return;
            }

            try
            {
                string exe, arguments;
                SplitCommand(item.Uninstall, out exe, out arguments);
                Process.Start(new ProcessStartInfo(exe, arguments) { UseShellExecute = true });
                SendToast("info", L.T("已启动官方卸载程序：", "Started official uninstaller: ") + item.Name);
            }
            catch (Exception ex)
            {
                SendToast("error", L.T("启动卸载程序失败：", "Failed to start uninstaller: ") + ex.Message);
            }
        }

        void CopyToClipboard(string text, string label)
        {
            if (string.IsNullOrEmpty(text)) return;
            SafeUi(delegate
            {
                try
                {
                    Clipboard.SetText(text);
                    string msg = string.IsNullOrEmpty(label)
                        ? L.T("已复制到剪贴板", "Copied to clipboard")
                        : (L.T("已复制 ", "Copied ") + label);
                    SendToast("success", msg);
                }
                catch (Exception ex)
                {
                    SendToast("error", L.T("复制失败：", "Copy failed: ") + ex.Message);
                }
            });
        }

        void ExportReportToFile(string format, string content)
        {
            if (string.IsNullOrEmpty(content)) return;
            SafeUi(delegate
            {
                string ext = format == "json" ? "json" : (format == "txt" ? "txt" : "md");
                using (var dlg = new SaveFileDialog())
                {
                    dlg.Title = L.T("导出本机环境诊断报告", "Export Local Environment Report");
                    dlg.FileName = "NS-EnvReport-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + "." + ext;
                    if (ext == "json") dlg.Filter = "JSON (*.json)|*.json";
                    else if (ext == "txt") dlg.Filter = L.T("文本文件 (*.txt)|*.txt", "Text File (*.txt)|*.txt");
                    else dlg.Filter = "Markdown (*.md)|*.md";

                    IntPtr activeHwnd = GetForegroundWindow();
                    IWin32Window owner = activeHwnd != IntPtr.Zero ? new NativeHwndWrapper(activeHwnd) : null;
                    DialogResult dr = owner != null ? dlg.ShowDialog(owner) : dlg.ShowDialog();
                    if (dr != DialogResult.OK) return;
                    try
                    {
                        File.WriteAllText(dlg.FileName, content, Encoding.UTF8);
                        SendToast("success", L.T("报告已导出至：", "Exported report to: ") + dlg.FileName);
                    }
                    catch (Exception ex)
                    {
                        SendToast("error", L.T("导出失败：", "Export failed: ") + ex.Message);
                    }
                }
            });
        }

        static void SplitCommand(string command, out string exe, out string arguments)
        {
            command = command.Trim();
            if (command.StartsWith("\""))
            {
                int end = command.IndexOf('"', 1);
                if (end > 0)
                {
                    exe = command.Substring(1, end - 1);
                    arguments = command.Substring(end + 1).Trim();
                    return;
                }
            }
            int exePos = command.IndexOf(".exe ", StringComparison.OrdinalIgnoreCase);
            if (exePos > 0)
            {
                exe = command.Substring(0, exePos + 4);
                arguments = command.Substring(exePos + 5).Trim();
                return;
            }
            int space = command.IndexOf(' ');
            if (space > 0)
            {
                exe = command.Substring(0, space);
                arguments = command.Substring(space + 1).Trim();
            }
            else
            {
                exe = command;
                arguments = "";
            }
        }

        void SendToast(string level, string message)
        {
            string json = "{\"type\":\"toast\",\"level\":" + Scanner.JStr(level) +
                ",\"message\":" + Scanner.JStr(message) + "}";
            if (desktop != null) SafeUi(delegate { desktop.Post(json); });
            else server.BroadcastJson(json);
        }

        void SafeUi(Action action)
        {
            if (marshalingWindow == null || marshalingWindow.IsDisposed) return;
            try
            {
                if (marshalingWindow.InvokeRequired) marshalingWindow.BeginInvoke(action);
                else action();
            }
            catch { }
        }

        void ShutdownHost()
        {
            if (exiting) return;
            exiting = true;
            ExitThread();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (server != null) server.Dispose();
                marshalingWindow.Dispose();
            }
            base.Dispose(disposing);
        }

        sealed class NativeHwndWrapper : IWin32Window
        {
            public IntPtr Handle { get; private set; }
            public NativeHwndWrapper(IntPtr h) { Handle = h; }
        }
    }
}
