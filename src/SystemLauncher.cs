using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Win32;
using Windows.Foundation;
using Windows.Storage;
using Windows.System;

namespace NS
{
    // 通过 Windows 的关联处理程序打开目录或官网，不拼接资源管理器命令行。
    internal static class SystemLauncher
    {
        // Windows 自带的分拆版 WinMetadata 可直接用于构建，无需安装完整 Windows SDK。
        static Task<T> Complete<T>(IAsyncOperation<T> operation)
        {
            var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            operation.Completed = delegate(IAsyncOperation<T> result, AsyncStatus status)
            {
                try { completion.TrySetResult(result.GetResults()); }
                catch (Exception ex) { completion.TrySetException(ex); }
            };
            return completion.Task;
        }

        internal static async Task<bool> OpenFolderAsync(string folder, string file)
        {
            if (!string.IsNullOrWhiteSpace(file) && await Task.Run(() => File.Exists(file)))
            {
                string full = Path.GetFullPath(file);
                folder = Path.GetDirectoryName(full);
                try
                {
                    StorageFile selected = await Complete(StorageFile.GetFileFromPathAsync(full));
                    var options = new FolderLauncherOptions();
                    options.ItemsToSelect.Add(selected);
                    if (await Complete(Launcher.LaunchFolderPathAsync(folder, options))) return true;
                }
                catch (Exception ex) { Debug.WriteLine(ex); } // 不支持选中文件时仍打开其所在目录
            }
            if (string.IsNullOrWhiteSpace(folder) || !await Task.Run(() => Directory.Exists(folder))) return false;
            string path = Path.GetFullPath(folder);
            try
            {
                if (await Complete(Launcher.LaunchFolderPathAsync(path))) return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex); }

            // 较早的 Windows 10 或启动接口不可用时，按系统文件夹关联打开。
            using (Process.Start(new ProcessStartInfo(path.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar) { UseShellExecute = true })) { }
            return true;
        }

        internal static Uri OfficialSite(string url)
        {
            Uri site;
            if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out site) ||
                site.Scheme != Uri.UriSchemeHttps || site.UserInfo.Length != 0) return null;
            foreach (DownloadEntry product in Catalog.Downloads)
                if (string.Equals(product.Url, url, StringComparison.Ordinal)) return site;
            return null;
        }

        internal static Task<bool> LaunchSiteAsync(Uri site)
        {
            if (EdgeConflict()) return Task.FromResult(false);
            return Complete(Launcher.LaunchUriAsync(site));
        }

        // Edge 已以管理员身份运行时，普通实例可能提示重启并丢失现有会话。
        // 只查询当前登录会话中 Edge 的提升状态，不获取或更改其他进程的权限。
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint access, bool inherit, int processId);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool GetTokenInformation(IntPtr token, int type, out int value, int size, out int length);
        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr handle);

        static bool IsElevated(int id)
        {
            IntPtr process = OpenProcess(0x1000, false, id); // PROCESS_QUERY_LIMITED_INFORMATION
            if (process == IntPtr.Zero) return false;
            try
            {
                IntPtr token;
                if (!OpenProcessToken(process, 8, out token)) return false; // TOKEN_QUERY
                try
                {
                    int elevated, length;
                    return GetTokenInformation(token, 20, out elevated, sizeof(int), out length) && elevated != 0;
                }
                finally { CloseHandle(token); }
            }
            finally { CloseHandle(process); }
        }

        internal static bool EdgeConflict()
        {
            const string choice = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice";
            string handler = Registry.GetValue(choice, "ProgId", "") as string;
            if (string.IsNullOrEmpty(handler) || !handler.StartsWith("MSEdge", StringComparison.OrdinalIgnoreCase)) return false;
            int session;
            using (var current = Process.GetCurrentProcess()) session = current.SessionId;
            bool elevated = false;
            foreach (Process browser in Process.GetProcessesByName("msedge"))
            {
                using (browser)
                {
                    try
                    {
                        if (!elevated && browser.SessionId == session) elevated = IsElevated(browser.Id);
                    }
                    catch (InvalidOperationException) { } // 进程已经退出
                }
            }
            return elevated;
        }
    }
}
