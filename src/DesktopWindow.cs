using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace NS
{
    internal sealed class DesktopWindow : Form
    {
        const string Origin = "https://ns.invalid/";
        const string Caption = "NS · 本地环境扫描与诊断中心";
        readonly Func<string, string> command;
        readonly Action<string, string> openLocation;
        readonly Timer watchdog = new Timer { Interval = 15000 };
        readonly Label loading = new Label {
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Text = L.T("正在加载 NS…", "Loading NS…")
        };
        WebView2 browser;
        bool basic;
        internal bool Rendered { get; private set; }
        internal string Failure { get; private set; }

        public DesktopWindow(Func<string, string> handler, Action<string, string> open)
        {
            command = handler;
            openLocation = open;
            Text = Caption;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(480, 360);
            Rectangle work = Screen.FromPoint(Cursor.Position).WorkingArea;
            using (var graphics = Graphics.FromHwnd(IntPtr.Zero))
            {
                float scale = graphics.DpiX / 96f;
                Size = new Size(Math.Min((int)(1260 * scale), work.Width), Math.Min((int)(820 * scale), work.Height));
            }
            using (var icon = new MemoryStream(EmbeddedAssets.ReadBytes("NS.ui.NS.ico"), false))
                Icon = new Icon(icon);
            Font = new Font("Microsoft YaHei UI", 10);
            Controls.Add(loading);
            watchdog.Tick += delegate { ShowBasic(L.T("界面加载超时", "Interface timed out")); };
            Shown += StartDesktop;
        }

        static async Task<CoreWebView2Environment> CreateEnvironment()
        {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string profile = Path.Combine(Application.StartupPath, ".ns-data", "WebViewProfile");
            try
            {
                Directory.CreateDirectory(profile);
                return await CoreWebView2Environment.CreateAsync(null, profile);
            }
            catch (Exception ex)
            {
                // 只读安装目录、缓存占用或目录权限不足时改用当前用户的缓存。
                if (!(ex is UnauthorizedAccessException || ex is IOException ||
                      ex is System.Runtime.InteropServices.COMException)) throw;
            }
            return await CoreWebView2Environment.CreateAsync(null, Path.Combine(local, "NS", "WebViewProfile"));
        }

        async void StartDesktop(object sender, EventArgs args)
        {
            watchdog.Start();
            string step = "WebView2 environment";
            try
            {
                var env = await CreateEnvironment();
                if (IsDisposed || basic) return;
                step = "WebView2 controller";
                browser = new WebView2 { Dock = DockStyle.Fill };
                Controls.Add(browser);
                await browser.EnsureCoreWebView2Async(env);
                if (IsDisposed || basic) return;
                step = "WebView2 navigation";
                var core = browser.CoreWebView2;
                core.Settings.AreDefaultContextMenusEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.AreHostObjectsAllowed = false;
                core.NewWindowRequested += delegate(object s, CoreWebView2NewWindowRequestedEventArgs e) { e.Handled = true; };
                core.NavigationStarting += delegate(object s, CoreWebView2NavigationStartingEventArgs e)
                {
                    if (e.Uri != Origin) e.Cancel = true;
                };
                core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                core.WebResourceRequested += ServeEmbedded;
                core.WebMessageReceived += Receive;
                core.ProcessFailed += delegate(object s, CoreWebView2ProcessFailedEventArgs e) {
                    if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.BrowserProcessExited ||
                        e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessExited)
                        BeginInvoke(new Action(delegate { ShowBasic(e.ProcessFailedKind.ToString()); }));
                };
                core.Navigate(Origin);
            }
            catch (Exception ex) { ShowBasic(step + " · " + ex.GetBaseException().Message); }
        }

        // 所有请求直接由内嵌资源响应，不依赖 DNS、本机端口或浏览器的代理设置。
        void ServeEmbedded(object sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            string type;
            byte[] bytes;
            switch (e.Request.Uri)
            {
                case Origin: type = "text/html"; bytes = EmbeddedAssets.ReadBytes("NS.ui.index.html"); break;
                case Origin + "styles.css": type = "text/css"; bytes = EmbeddedAssets.ReadBytes("NS.ui.styles.css"); break;
                case Origin + "app.js": type = "application/javascript"; bytes = EmbeddedAssets.ReadBytes("NS.ui.app.js"); break;
                case Origin + "icon.svg": type = "image/svg+xml"; bytes = EmbeddedAssets.IconSvgBytes; break;
                default: type = "text/plain"; bytes = new byte[0]; break;
            }
            bool found = bytes.Length > 0;
            e.Response = browser.CoreWebView2.Environment.CreateWebResourceResponse(
                new MemoryStream(bytes, false), found ? 200 : 404, found ? "OK" : "Not Found",
                "Content-Type: " + type + "; charset=utf-8\r\nCache-Control: no-store\r\n" +
                "Content-Security-Policy: default-src 'none'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self'; frame-ancestors 'none'; base-uri 'none'");
        }

        async void Receive(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            if (e.Source != Origin || IsDisposed || basic) return;
            try
            {
                string payload = e.TryGetWebMessageAsString();
                if (payload == "rendered")
                {
                    Rendered = true;
                    watchdog.Stop();
                    return;
                }
                string cmd = MiniJson.GetString(payload, "cmd");
                if (cmd == "scan")
                {
                    loading.Visible = false;
                    browser.BringToFront();
                    browser.Focus();
                    // 初始化已完成，扫描耗时较长时仍保持页面可操作。
                    watchdog.Stop();
                    string result = await Task.Run(() => command(payload));
                    Post(result);
                    if (!IsDisposed && !basic && !Rendered && MiniJson.GetString(result, "type") == "scanResult")
                        watchdog.Start();
                }
                else if (cmd == "lang" || cmd == "openDir" || cmd == "openUrl" || cmd == "copy" ||
                         cmd == "export" || cmd == "uninstall" || cmd == "openEnvironmentSettings")
                {
                    // 先退出 WebView2 回调，避免保存对话框造成嵌套消息循环。
                    BeginInvoke(new Action(delegate { if (!IsDisposed && !basic) command(payload); }));
                }
            }
            catch (Exception ex) { ShowBasic(ex.GetBaseException().Message); }
        }

        // 备用官网窗口不复用本地页面、消息桥、宿主对象或扫描页的浏览数据。
        internal async Task ShowOfficialSiteAsync(Uri site)
        {
            if (IsDisposed || basic || browser.CoreWebView2 == null) return;
            var page = new Form {
                Text = site.Host, Icon = Icon, StartPosition = FormStartPosition.CenterParent,
                Size = Size, MinimumSize = MinimumSize
            };
            var view = new WebView2 { Dock = DockStyle.Fill };
            page.Controls.Add(view);
            try
            {
                var env = browser.CoreWebView2.Environment;
                var options = env.CreateCoreWebView2ControllerOptions();
                options.ProfileName = "NSOfficialSites";
                options.IsInPrivateModeEnabled = true;
                page.Show(this);
                await view.EnsureCoreWebView2Async(env, options);
                if (page.IsDisposed) return;
                var core = view.CoreWebView2;
                core.Settings.AreHostObjectsAllowed = false;
                core.Settings.IsWebMessageEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsPasswordAutosaveEnabled = false;
                core.Settings.IsGeneralAutofillEnabled = false;
                core.PermissionRequested += delegate(object sender, CoreWebView2PermissionRequestedEventArgs e) {
                    e.State = CoreWebView2PermissionState.Deny;
                };
                core.NavigationStarting += delegate(object sender, CoreWebView2NavigationStartingEventArgs e) {
                    Uri target;
                    if (!IsWebDestination(e.Uri, out target)) e.Cancel = true;
                    else page.Text = target.IdnHost + " · NS";
                };
                core.NewWindowRequested += delegate(object sender, CoreWebView2NewWindowRequestedEventArgs e) {
                    e.Handled = true;
                    Uri target;
                    if (e.IsUserInitiated && IsWebDestination(e.Uri, out target))
                        page.BeginInvoke(new Action(delegate { if (!page.IsDisposed) core.Navigate(target.AbsoluteUri); }));
                };
                core.Navigate(site.AbsoluteUri);
            }
            catch
            {
                page.Dispose();
                throw;
            }
        }

        static bool IsWebDestination(string url, out Uri destination)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out destination) &&
                destination.Scheme == Uri.UriSchemeHttps && destination.UserInfo.Length == 0 &&
                !destination.IsLoopback && !destination.Host.Equals("ns.invalid", StringComparison.OrdinalIgnoreCase);
        }

        internal void Post(string json)
        {
            if (!IsDisposed && !basic && browser != null && browser.CoreWebView2 != null)
                browser.CoreWebView2.PostWebMessageAsJson(json);
        }

        internal Task<string> QueryPage(string script)
        {
            return browser.CoreWebView2.ExecuteScriptAsync(script);
        }

        async void ShowBasic(string reason)
        {
            if (basic || IsDisposed || Disposing) return;
            basic = true;
            Failure = reason;
            watchdog.Stop();
            if (browser != null) browser.Dispose();
            loading.Dispose();
            Text = Caption + L.T("（基础模式）", " (Basic)");
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(6) };
            var search = new TextBox { Width = 220, AccessibleName = L.T("搜索", "Search") };
            var refresh = new Button { Text = L.T("重新扫描", "Rescan"), AutoSize = true };
            var open = new Button { Text = L.T("打开路径", "Open folder"), AutoSize = true };
            var status = new Label { Dock = DockStyle.Bottom, Height = 34, AutoEllipsis = true };
            var list = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                GridLines = true, MultiSelect = false, HideSelection = false };
            list.Columns.Add(L.T("名称", "Name"), 260);
            list.Columns.Add(L.T("分类", "Category"), 130);
            list.Columns.Add(L.T("版本", "Version"), 140);
            list.Columns.Add(L.T("安装目录", "Folder"), 610);
            bar.Controls.AddRange(new Control[] { search, refresh, open });
            Controls.AddRange(new Control[] { list, bar, status });
            ScanReport report = null;
            Action filter = delegate {
                list.BeginUpdate();
                list.Items.Clear();
                if (report != null)
                    foreach (EnvItem it in report.Items)
                    {
                        var values = new[] { it.Name, L.Cat(it.Language), it.Version, it.Path };
                        if (string.Join(" ", values).IndexOf(search.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                            list.Items.Add(new ListViewItem(values) { Tag = it });
                    }
                list.EndUpdate();
                open.Enabled = false;
                status.Text = list.Items.Count + L.T(" 条记录  ·  WebView2 不可用  ", " entries  ·  WebView2 unavailable  ") + reason;
            };
            Func<Task> scan = async delegate {
                refresh.Enabled = false;
                status.Text = L.T("正在扫描…", "Scanning…");
                try
                {
                    report = await Task.Run(() => Scanner.ScanFull(null));
                    if (!IsDisposed) filter();
                }
                catch (Exception ex) { if (!IsDisposed) status.Text = ex.Message; }
                finally { if (!IsDisposed) refresh.Enabled = true; }
            };
            list.SelectedIndexChanged += delegate {
                open.Enabled = list.SelectedItems.Count > 0 && Directory.Exists(((EnvItem)list.SelectedItems[0].Tag).Path);
            };
            open.Enabled = false;
            open.Click += delegate {
                if (list.SelectedItems.Count > 0) openLocation(((EnvItem)list.SelectedItems[0].Tag).Path, "");
            };
            list.DoubleClick += delegate { open.PerformClick(); };
            search.TextChanged += delegate { filter(); };
            refresh.Click += async delegate { await scan(); };
            await scan();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { watchdog.Stop(); watchdog.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
