using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("NS.UI.Preview")]
[assembly: System.Reflection.AssemblyProduct("NS")]
[assembly: System.Reflection.AssemblyVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("2.0.0.0")]

namespace NS.Tests
{
    static class UiPreview
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (Array.IndexOf(args, "--desktop-test") >= 0)
                return TestDesktop();

            if (args != null && Array.IndexOf(args, "--serve") >= 0)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var host = new AppHostContext(true))
                {
                    Application.Run(host);
                }
                return 0;
            }

            string outDir = Environment.CurrentDirectory;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "--out") outDir = args[i + 1];
            }
            Directory.CreateDirectory(outDir);

            using (var host = new AppHostContext(true))
            {
                string baseUrl = host.ServerUrl;
                string browser = AppWindowLauncher.FindChromiumAppHost();
                if (string.IsNullOrEmpty(browser))
                {
                    Console.WriteLine("SKIP: Chromium host not found.");
                    return 0;
                }

                string tempProfile = Path.Combine(outDir, ".ns-preview-profile");
                try
                {
                    Directory.CreateDirectory(tempProfile);
                    Snap(browser, tempProfile, baseUrl + "&theme=light&view=overview", Path.Combine(outDir, "after-overview-light.png"));
                    Snap(browser, tempProfile, baseUrl + "&theme=dark&view=overview", Path.Combine(outDir, "after-overview-dark.png"));
                    Snap(browser, tempProfile, baseUrl + "&theme=light&view=health", Path.Combine(outDir, "after-health-light.png"));
                    Snap(browser, tempProfile, baseUrl + "&theme=dark&view=health", Path.Combine(outDir, "after-health-dark.png"));
                    Snap(browser, tempProfile, baseUrl + "&theme=dark&view=catalog", Path.Combine(outDir, "after-catalog-dark.png"));
                    Snap(browser, tempProfile, baseUrl + "&theme=dark&view=overview&modal=detail", Path.Combine(outDir, "after-detail-modal.png"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("SKIP headless capture: " + ex.GetType().Name);
                }
                finally
                {
                    try { Directory.Delete(tempProfile, true); } catch { }
                }
                return 0;
            }
        }

        // 使用与双击启动相同的桌面宿主。只有页面成功渲染扫描数据后才算通过。
        static int TestDesktop()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            int result = 1;
            using (var host = new AppHostContext(false))
            using (var timer = new System.Windows.Forms.Timer { Interval = 250 })
            {
                var window = (DesktopWindow)host.MainForm;
                var watch = Stopwatch.StartNew();
                timer.Tick += async delegate
                {
                    if (!window.Rendered && window.Failure == null && watch.Elapsed.TotalSeconds < 30) return;
                    timer.Stop();
                    try
                    {
                        if (window.Rendered)
                        {
                            string test = @"(() => {
                              const logos = [...document.querySelectorAll('img.brand-mark')];
                              if (logos.length !== 2 || logos.some(img => !img.complete || !img.naturalWidth ||
                                  !img.src.endsWith('/icon.svg')) || logos[0].width !== 36 || logos[1].width !== 52)
                                return 'NS icon';
                              const count = document.querySelectorAll('#env-table tbody tr').length;
                              const detected = new Set([...document.querySelectorAll('#env-table .env-name-btn')].map(x => x.textContent.toLowerCase()));
                              const nav = document.querySelector('[data-nav=health]');
                              nav.click();
                              document.querySelector('#env-vars-details').open = true;
                              document.querySelector('#env-larger').click();
                              const ok = count > 0 && count === Number(document.querySelector('#nav-count-env').textContent) &&
                                count === Number(document.querySelector('#kpi-total-count').textContent) &&
                                document.querySelector('#view-health').clientHeight > 0 &&
                                document.querySelectorAll('.env-var-chip').length > 0 &&
                                document.querySelector('#env-reset').textContent === '110%';
                              if (!ok) return 'overview or zoom';
                              const $ = (selector) => document.querySelector(selector);
                              if ($('.privacy-seal') || $('#status-message').textContent.includes(' ms') ||
                                  !$('#tel-ms-val').textContent.includes(' ms') || $('#view-about .view-subtitle')) return 'copy';
                              const guide = $('#env-guide-dialog');
                              const body = guide.querySelector('.modal-body');
                              for (let pass = 0; pass < 2; pass++) {
                                const en = document.documentElement.lang === 'en';
                                const trigger = $('#env-guide');
                                if ($('#env-configure').textContent !== (en ? 'Configure' : '配置')) return 'configure';
                                trigger.focus();
                                trigger.click();
                                const keys = [...document.querySelectorAll('.env-var-key')].map(el => el.textContent);
                                if (!guide.open || body.scrollTop || !keys.every(key => body.textContent.includes(key)) ||
                                    !body.textContent.includes(en ? 'Back up' : '先备份')) return 'tutorial';
                                const warning = body.firstElementChild;
                                if (warning.id !== 'env-guide-warning' || getComputedStyle(warning).textAlign !== 'center' ||
                                    warning.textContent !== (en ? 'Unset variables usually don’t affect normal use' : '未配置通常不影响使用') ||
                                    body.querySelectorAll('code').length < 8 + keys.length) return 'guide warning';
                                for (const theme of ['light','dark']) {
                                  window.__nsPreview.setTheme(theme);
                                  const color = getComputedStyle(warning).color;
                                  if (color !== (theme === 'dark' ? 'rgb(255, 141, 150)' : 'rgb(192, 38, 47)')) return color;
                                }
                                body.scrollTop = body.scrollHeight;
                                if (!body.scrollTop || body.scrollWidth > body.clientWidth) return 'guide scroll';
                                guide.querySelector('button').click();
                                if (guide.open || document.activeElement !== trigger) return 'dialog focus';
                                $('#btn-lang-toggle').click();
                              }
                              $('[data-nav=catalog]').click();
                              const pills = () => [...document.querySelectorAll('#catalog-category-pills button')];
                              const cards = () => [...document.querySelectorAll('.catalog-card')];
                              const names = () => cards().map(c => c.querySelector('.catalog-name').textContent);
                              const search = q => {
                                const input = $('#catalog-search-input');
                                input.value = q;
                                input.dispatchEvent(new Event('input'));
                              };
                              const total = Number($('#nav-count-catalog').textContent);
                              if (cards().length !== total || new Set(names()).size !== total ||
                                  names().slice(0,3).join() !== 'Python,Node.js,Git') return 'priority';
                              const byName = name => cards().find(c => c.querySelector('.catalog-name').textContent === name);
                              if (!byName('TypeScript') || !byName('PyTorch') || !byName('SQL Server') ||
                                  byName('TypeScript').querySelector('.cat-pill').textContent !== 'JS / TS') return 'additions';
                              if (cards().some(card => !!card.querySelector('.pill-ok') !==
                                  detected.has(card.querySelector('.catalog-name').textContent.toLowerCase()))) return 'installed badges';
                              const n = pills().length;
                              if (n !== 13 || !['其他','Other'].includes(pills()[n-1].firstChild.textContent)) return 'groups';
                              let sum = 0;
                              for (let i = 1; i < n; i++) {
                                const b = pills()[i];
                                const label = b.firstChild.textContent;
                                const expected = Number(b.lastChild.textContent);
                                b.click();
                                if (cards().length !== expected ||
                                    cards().some(c => c.querySelector('.cat-pill').textContent !== label)) return 'download count';
                                sum += expected;
                              }
                              if (sum !== total || !['QGIS','Kotlin','Lua','Perl','PowerShell 7','FFmpeg','Flutter SDK']
                                  .every(name => names().includes(name))) return 'other group';
                              search('Dart');
                              if (!byName('Flutter SDK')) return 'language lookup';
                              search('R');
                              if (names().sort().join() !== 'R,RStudio') return 'single letter';
                              pills()[0].click();
                              search('k8s');
                              if (!byName('kubectl')) return 'alias';
                              search('');
                              return count;
                            })()";
                            string value = await window.QueryPage(test);
                            int count;
                            if (int.TryParse(value, out count) && count > 0)
                            {
                                // 仅在测试宿主中投递虚拟报告，验证没有在本机安装的技术栈也能生成可用筛选。
                                var sample = new ScanReport();
                                foreach (Product p in Catalog.Products)
                                    sample.Items.Add(new EnvItem { Name = p.Name, Language = p.Language });
                                window.Post("{\"type\":\"scanResult\",\"data\":" + Scanner.ToJson(sample) + "}");
                                string categories = await window.QueryPage(@"(() => {
                                  const all = s => [...document.querySelectorAll(s)];
                                  const buttons = () => all('#env-category-pills button');
                                  const rows = () => all('#env-table tbody tr');
                                  document.querySelector('[data-nav=overview]').click();
                                  const total = rows().length;
                                  if (total !== Number(document.querySelector('#nav-count-env').textContent)) return -1;
                                  const n = buttons().length;
                                  if (n !== Number(document.querySelector('#kpi-lang-count').textContent) + 1) return -2;
                                  let sum = 0;
                                  for (let i = 1; i < n; i++) {
                                    const b = buttons()[i];
                                    const label = b.firstElementChild.textContent;
                                    const expected = Number(b.lastElementChild.textContent);
                                    b.click();
                                    const filtered = rows();
                                    if (!expected || filtered.length !== expected ||
                                        filtered.some(row => row.querySelector('.col-env-cat').dataset.value !== label)) return -3;
                                    sum += expected;
                                  }
                                  buttons()[0].click();
                                  return sum === total && rows().length === total ? n - 1 : -4;
                                })()");
                                int groupCount;
                                if (!int.TryParse(categories, out groupCount) || groupCount <= 0)
                                    throw new Exception("Category filter check failed: " + categories);
                                Console.WriteLine("FILTERS PASS: " + groupCount + " categories / " + sample.Items.Count + " fixtures");
                                await CheckOpenActions(host, window);
                                Console.WriteLine("DESKTOP PASS: " + count + " rows, zoom, guide, languages, footer and downloads OK");
                                result = 0;
                            }
                            else Console.WriteLine("Desktop DOM check failed: " + value);
                        }
                        else Console.WriteLine("Desktop unavailable: " + (window.Failure ?? "timeout"));
                    }
                    catch (Exception ex) { Console.WriteLine(ex.Message); }
                    finally { window.Close(); }
                };
                timer.Start();
                Application.Run(host);
            }
            return result;
        }

        // 走真实 WebView2 消息桥，仅替换最后一步系统调用。常规回归不会弹出文件管理器或浏览器。
        static async System.Threading.Tasks.Task CheckOpenActions(AppHostContext host, DesktopWindow window)
        {
            foreach (DownloadEntry product in Catalog.Downloads)
                if (SystemLauncher.OfficialSite(product.Url) == null) throw new Exception("Invalid site " + product.Name);
            foreach (string input in new[] { "", "file:///C:/", "http://example.com", "https://unlisted.invalid/", "javascript:void(0)" })
                if (SystemLauncher.OfficialSite(input) != null) throw new Exception("Unlisted URL accepted");

            Console.WriteLine("DOWNLOAD PASS: " + Catalog.Downloads.Length + " official links, installed badges, filters and search");
            string folder = Application.StartupPath;
            string file = Application.ExecutablePath;
            string path = Path.GetDirectoryName(folder);
            string url = Catalog.MatchExe("python.exe").Url;
            var sample = new ScanReport();
            sample.Items.Add(new EnvItem { Name = "Python", Language = "Python", Path = folder, ExePath = file, Url = url });
            sample.PathEntries.Add(new PathDiagItem { Status = "Valid", ExpandedPath = path, Scope = "User" });
            sample.PathEntries.Add(new PathDiagItem { Status = "Missing", ExpandedPath = path + "\\missing", Scope = "User" });
            if (await SystemLauncher.OpenFolderAsync(Path.Combine(folder, Guid.NewGuid().ToString()), ""))
                throw new Exception("Missing folder accepted");
            var requests = new System.Collections.Generic.List<string>();
            host.FolderLauncher = (dir, target) => {
                requests.Add(dir + "|" + target);
                return System.Threading.Tasks.Task.FromResult(true);
            };
            host.SiteLauncher = site => {
                requests.Add(site.AbsoluteUri);
                return System.Threading.Tasks.Task.FromResult(true);
            };
            window.Post(@"{""type"":""scanResult"",""data"":" + Scanner.ToJson(sample) + "}");
            string buttons = await window.QueryPage(@"(() => {
              const click = s => document.querySelector(s).click();
              click('[data-nav=overview]');
              click('#env-table .mini-action-btn');
              click('#env-table .row-actions button');
              click('.env-name-btn');
              click('#btn-detail-open-path');
              click('#btn-detail-open-dir');
              click('#btn-detail-website');
              document.querySelector('#detail-dialog').close();
              click('[data-nav=health]');
              click('.col-path-act button:last-child');
              if (!document.querySelector('.path-table tbody tr:last-child .col-path-act button:last-child').disabled) return false;
              click('[data-nav=catalog]');
              click('#catalog-category-pills button');
              click('.catalog-card button');
              const ts = [...document.querySelectorAll('.catalog-card')].find(c =>
                  c.querySelector('.catalog-name').textContent === 'TypeScript');
              if (!ts || ts.querySelector('.pill-ok') || !document.querySelector('.catalog-card .pill-ok')) return false;
              ts.querySelector('button').click();
              return true;
            })()");
            string[] expected = { folder + "|", url, folder + "|", folder + "|" + file, url, path + "|", url,
                Array.Find(Catalog.Downloads, item => item.Name == "TypeScript").Url };
            for (int i = 0; i < 60 && requests.Count < expected.Length; i++)
                await System.Threading.Tasks.Task.Delay(50);
            if (buttons != "true" || !System.Linq.Enumerable.SequenceEqual(requests, expected))
                throw new Exception("Open requests failed: " + buttons + " / " + requests.Count);
            Console.WriteLine("OPEN PASS: overview, details, reveal, PATH, downloads, blocked inputs");
        }

        static void Snap(string browser, string profileDir, string url, string outPng)
        {
            var psi = new ProcessStartInfo
            {
                FileName = browser,
                Arguments = "--headless --disable-gpu --hide-scrollbars --user-data-dir=\"" + profileDir +
                    "\" --window-size=1280,820 --virtual-time-budget=4000 --screenshot=\"" + outPng + "\" \"" + url + "\"",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process p = Process.Start(psi))
            {
                if (p != null) p.WaitForExit(15000);
            }
            Thread.Sleep(120);
            Console.WriteLine((File.Exists(outPng) ? "ok   " : "FAIL ") + Path.GetFileName(outPng));
        }
    }
}
