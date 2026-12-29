using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("NS 本地环境扫描与诊断中心")]
[assembly: AssemblyDescription("极速扫描、诊断并管理本机开发环境与 PATH 健康度")]
[assembly: AssemblyProduct("NS")]
[assembly: AssemblyCompany("NS")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace NS
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                if (args[0] == "--scan") { RunScanReport(false); return; }
                if (args[0] == "--json") { RunScanReport(true); return; }
            }

            bool headlessServe = args != null && Array.IndexOf(args, "--headless-serve") >= 0;
            string urlFile = "";
            if (args != null)
            {
                int idx = Array.IndexOf(args, "--url-file");
                if (idx >= 0 && idx + 1 < args.Length) urlFile = args[idx + 1];
            }

            headlessServe = headlessServe || urlFile.Length > 0;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                if (!headlessServe)
                {
                    foreach (string name in new[] { "Microsoft.Web.WebView2.Core.dll", "Microsoft.Web.WebView2.WinForms.dll" })
                        if (!File.Exists(Path.Combine(Application.StartupPath, name)))
                            throw new FileNotFoundException(L.T("请保留发布目录里的全部文件。缺少 ", "Keep all files in the distribution folder. Missing ") + name);
                }
                RunWindow(headlessServe, urlFile);
            }
            catch (Exception ex)
            {
                if (headlessServe)
                {
                    Console.Error.WriteLine(ex.Message);
                    Environment.ExitCode = 1;
                    return;
                }
                MessageBox.Show(L.T("NS 启动失败，无法打开本地界面。", "Could not open the local NS window.") +
                    Environment.NewLine + ex.Message, "NS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void RunWindow(bool headlessServe, string urlFile)
        {
            using (var host = new AppHostContext(headlessServe))
            {
                if (!string.IsNullOrEmpty(urlFile))
                {
                    // 无法交付入口文件时直接报告错误，避免无界面服务一直等待连接。
                    File.WriteAllText(urlFile, host.ServerUrl, Encoding.UTF8);
                }
                Application.Run(host);
            }
        }

        static void RunScanReport(bool asJson)
        {
            ScanReport report = Scanner.ScanFull(null);
            string content;
            string fileName;

            if (asJson)
            {
                content = Scanner.ToJson(report);
                fileName = "ns-scan.json";
            }
            else
            {
                var sb = new StringBuilder();
                sb.AppendLine("========================================================");
                sb.AppendLine("  NS 本地环境扫描与诊断报告  " + report.ScannedAt);
                sb.AppendLine("========================================================");
                sb.AppendLine("操作系统 : " + report.SystemInfo.OsName + " (Build " + report.SystemInfo.OsBuild + ")");
                sb.AppendLine("处理器   : " + report.SystemInfo.CpuName + " (" + report.SystemInfo.CpuCores + " 逻辑核心)");
                sb.AppendLine("物理内存 : " + report.SystemInfo.TotalMemoryMB + " MB (已用 " + report.SystemInfo.MemoryUsedPercent + "%)");
                sb.AppendLine("扫描耗时 : " + report.ElapsedMs + " ms  |  健康评分 : " + report.HealthScore + " / 100");
                sb.AppendLine("发现环境 : " + report.Items.Count + " 项");

                string lang = "";
                foreach (EnvItem it in report.Items)
                {
                    if (it.Language != lang)
                    {
                        lang = it.Language;
                        sb.AppendLine();
                        sb.AppendLine("[" + lang + "]");
                    }
                    sb.AppendLine("  " + it.Name + " | " +
                        (string.IsNullOrEmpty(it.Version) ? "未知版本" : it.Version) + " | " +
                        (string.IsNullOrEmpty(it.Path) ? "路径未记录" : it.Path) + " | " +
                        (it.InPath ? "PATH已生效" : "未入PATH") + " | " + it.Source);
                }

                int issues = 0;
                for (int i = 0; i < report.PathEntries.Count; i++)
                {
                    if (report.PathEntries[i].Status != "Valid") issues++;
                }
                sb.AppendLine();
                sb.AppendLine("[PATH 环境变量体检]");
                sb.AppendLine("  总条目: " + report.PathEntries.Count + "  |  待关注项: " + issues);
                for (int i = 0; i < report.PathEntries.Count; i++)
                {
                    PathDiagItem p = report.PathEntries[i];
                    if (p.Status != "Valid")
                    {
                        sb.AppendLine("  ! [" + p.Status + "] (" + p.Scope + ") " + p.ExpandedPath);
                    }
                }

                content = sb.ToString();
                fileName = "ns-scan.txt";
            }

            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            try { File.WriteAllText(file, content, Encoding.UTF8); }
            catch (Exception)
            {
                try
                {
                    file = Path.Combine(Path.GetTempPath(), fileName);
                    File.WriteAllText(file, content, Encoding.UTF8);
                    Console.Error.WriteLine(file);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(ex.Message);
                    Environment.ExitCode = 1;
                }
            }
        }
    }
}
