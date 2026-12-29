using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NS
{
    public class Product
    {
        public string Name;
        public string Language;
        public string Url;
        public string[] Patterns;
        public string[] Exes;
        internal Regex[] CompiledPatterns;
    }

    // 下载中心可以收录框架、库和安装说明。安装状态由扫描器独立核实。
    public sealed class DownloadEntry
    {
        public readonly string Name, Language, Url, Keywords;
        public readonly string[] Exes;
        public readonly bool Guide;

        internal DownloadEntry(string name, string language, string url, string keywords,
                               bool guide = true, string[] exes = null)
        {
            Name = name;
            Language = language;
            Url = url;
            Keywords = keywords;
            Guide = guide;
            Exes = exes ?? new string[0];
        }
    }

    public static class Catalog
    {
        // 过滤 MSI 子包、语言包、运行时组件碎片、SDK 头文件包等非独立开发环境条目
        static readonly Regex NoisePattern = new Regex(
            @"(?:language pack|语言包|目标包|targeting pack|multi-targeting|apphost pack|host fx resolver|" +
            @"shared framework|intellisense|redistributable|minimum runtime|additional runtime|debug runtime|" +
            @"clickonce|setup configuration|setup wmi|diagnosticshub|tools for (?:visual studio|office|applications)|" +
            @"visual studio installer|\.manifest-\d|workload\.|^vs_|^vcpp_|headers and libraries|" +
            @"windows sdk (?:for |arm|desktop|modern|onecore|signing|addon)|extension sdk|" +
            @"app certification kit|universal crt|winrt intellisense|application verifier|^wptx)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        // 声明顺序 = 匹配优先级：具体产品排在泛化产品之前（如 Anaconda/PyCharm 在 Python 前，VS Code 在 VS 前，RStudio 在 R 前）
        public static readonly Product[] Products = BuildCatalog();
        static readonly Dictionary<string, Product> ExeMap = BuildExeMap();

        public static readonly DownloadEntry[] Downloads = BuildDownloads();

        static DownloadEntry[] BuildDownloads()
        {
            var entries = new List<DownloadEntry>();
            foreach (Product p in Products)
                entries.Add(new DownloadEntry(p.Name, p.Language, p.Url, "", false, p.Exes));

            entries.AddRange(new[] {
                new DownloadEntry("TypeScript", "JavaScript", "https://www.typescriptlang.org/download/", "TS tsc 类型检查"),
                new DownloadEntry("npm", "JavaScript", "https://docs.npmjs.com/downloading-and-installing-node-js-and-npm/", "Node.js 包管理器"),
                new DownloadEntry("nvm-windows", "JavaScript", "https://github.com/nvm-windows/nvm/releases", "Node.js 版本管理", false),
                new DownloadEntry("Vite", "JavaScript", "https://vite.dev/guide/", "前端 构建"),
                new DownloadEntry("React", "JavaScript", "https://react.dev/learn/installation", "前端 React.js"),
                new DownloadEntry("Vue.js", "JavaScript", "https://vuejs.org/guide/quick-start.html", "前端 Vue3"),
                new DownloadEntry("Next.js", "JavaScript", "https://nextjs.org/docs/app/getting-started/installation", "前端 React"),
                new DownloadEntry("Angular", "JavaScript", "https://angular.dev/installation", "前端"),
                new DownloadEntry("pip", "Python", "https://pip.pypa.io/en/stable/installation/", "包管理器"),
                new DownloadEntry("JupyterLab", "Python", "https://jupyter.org/install", "Jupyter Notebook 数据分析"),
                new DownloadEntry("PyTorch", "Python", "https://pytorch.org/get-started/locally/", "AI 深度学习 torch"),
                new DownloadEntry("TensorFlow", "Python", "https://www.tensorflow.org/install/pip", "AI 深度学习"),
                new DownloadEntry("Django", "Python", "https://www.djangoproject.com/download/", "Web 后端"),
                new DownloadEntry("FastAPI", "Python", "https://fastapi.tiangolo.com/", "Web 后端"),
                new DownloadEntry("Spring Boot", "Java", "https://spring.io/quickstart/", "Web 后端"),
                new DownloadEntry("NuGet", "C#/.NET", "https://www.nuget.org/downloads", "包管理器", false),
                new DownloadEntry("vcpkg", "C/C++", "https://learn.microsoft.com/en-us/vcpkg/get_started/get-started", "包管理器 CMake"),
                new DownloadEntry("Composer", "PHP", "https://getcomposer.org/download/", "包管理器", false),
                new DownloadEntry("SQL Server", "数据库", "https://www.microsoft.com/en-us/sql-server/sql-server-downloads", "Microsoft MSSQL", false),
                new DownloadEntry("SSMS", "数据库", "https://learn.microsoft.com/en-us/ssms/install/install", "SQL Server Management Studio"),
                new DownloadEntry("MySQL Workbench", "数据库", "https://dev.mysql.com/downloads/workbench/", "数据库客户端", false),
                new DownloadEntry("pgAdmin 4", "数据库", "https://www.pgadmin.org/download/pgadmin-4-windows/", "PostgreSQL 数据库客户端", false),
                new DownloadEntry("GitHub Desktop", "开发工具", "https://github.com/apps/desktop", "Git 图形客户端", false),
                new DownloadEntry("kubectl", "开发工具", "https://kubernetes.io/docs/tasks/tools/install-kubectl-windows/", "Kubernetes K8s 容器"),
                new DownloadEntry("GitHub Copilot", "AI 与 IDE", "https://code.visualstudio.com/docs/setup/copilot", "VS Code AI 编程助手"),
                new DownloadEntry("Codex CLI", "AI 与 IDE", "https://learn.chatgpt.com/docs/codex/cli", "OpenAI @openai/codex AI 编程助手"),
                new DownloadEntry("Claude Code", "AI 与 IDE", "https://code.claude.com/docs/en/quickstart", "Anthropic @anthropic-ai/claude-code AI 编程助手"),
                new DownloadEntry("Neovim", "AI 与 IDE", "https://neovim.io/doc/install/", "nvim 编辑器")
            });
            return entries.ToArray();
        }

        static Product[] BuildCatalog()
        {
            Product[] list = new Product[]
            {
                // Python 生态
                P("Anaconda", "Python", "https://www.anaconda.com/download", new string[] { @"\banaconda\d*\b" }, new string[] { "conda.exe" }),
                P("Miniconda", "Python", "https://www.anaconda.com/docs/getting-started/installation", new string[] { @"\bminiconda\d*\b" }, new string[0]),
                P("Miniforge", "Python", "https://github.com/conda-forge/miniforge", new string[] { @"\bminiforge\d*\b", @"\bmambaforge\b" }, new string[] { "mamba.exe" }),
                P("PyCharm", "AI 与 IDE", "https://www.jetbrains.com/pycharm/download/", new string[] { @"\bpycharm\b" }, new string[] { "pycharm64.exe" }),
                P("PyPy", "Python", "https://pypy.org/download.html", new string[] { @"\bpypy\d*\b" }, new string[] { "pypy.exe", "pypy3.exe" }),
                P("uv", "Python", "https://docs.astral.sh/uv/getting-started/installation/", new string[] { @"^uv$" }, new string[] { "uv.exe" }),
                P("Poetry", "Python", "https://python-poetry.org/", new string[] { @"^poetry$" }, new string[] { "poetry.exe" }),
                P("Python", "Python", "https://www.python.org/downloads/windows/", new string[] { @"\bpython\b\s*\d", @"\bpython\b\s*\(", @"^python$", @"^pythoncore-\d" }, new string[] { "python.exe", "python3.exe" }),

                // AI 与现代 IDE
                P("Antigravity", "AI 与 IDE", "https://antigravity.google/", new string[] { @"^antigravity\b" }, new string[] { "antigravity.exe", "agy.exe" }),
                P("Trae", "AI 与 IDE", "https://www.trae.ai/", new string[] { @"^trae(?:\s+cn)?\b" }, new string[] { "trae.exe" }),
                P("Cursor", "AI 与 IDE", "https://cursor.com/", new string[] { @"^cursor\b" }, new string[] { "cursor.exe" }),
                P("Devin Desktop", "AI 与 IDE", "https://devin.ai/download", new string[] { @"^devin desktop\b", @"^windsurf\b" }, new string[] { "Devin.exe", "windsurf.exe" }),
                P("Visual Studio Code", "AI 与 IDE", "https://code.visualstudio.com/Download", new string[] { "visual studio code", @"\bvs code\b", @"\bvscode\b" }, new string[] { "code.exe" }),
                P("Ollama", "AI 与 IDE", "https://ollama.com/download", new string[] { @"^ollama\b" }, new string[] { "ollama.exe" }),
                P("LM Studio", "AI 与 IDE", "https://lmstudio.ai/", new string[] { @"^lm[-\s]?studio\b" }, new string[] { "lm studio.exe" }),

                // JavaScript / TypeScript 生态
                P("WebStorm", "AI 与 IDE", "https://www.jetbrains.com/webstorm/download/", new string[] { @"\bwebstorm\b" }, new string[] { "webstorm64.exe" }),
                P("Bun", "JavaScript", "https://bun.sh/", new string[] { @"^bun\b", @"\bbun runtime\b" }, new string[] { "bun.exe" }),
                P("Deno", "JavaScript", "https://deno.com/", new string[] { @"^deno\b" }, new string[] { "deno.exe" }),
                P("pnpm", "JavaScript", "https://pnpm.io/", new string[] { @"^pnpm\b" }, new string[] { "pnpm.exe" }),
                P("Yarn", "JavaScript", "https://yarnpkg.com/", new string[] { @"^yarn\b" }, new string[] { "yarn.exe" }),
                P("Node.js", "JavaScript", "https://nodejs.org/en/download", new string[] { @"\bnode\.js\b", @"^nodejs\b", @"^node$" }, new string[] { "node.exe" }),

                // C# / .NET 生态
                P("Rider", "AI 与 IDE", "https://www.jetbrains.com/rider/download/", new string[] { @"\brider\b" }, new string[] { "rider64.exe" }),
                P("Visual Studio", "C#/.NET", "https://visualstudio.microsoft.com/downloads/",
                    new string[] {
                        @"^(?:microsoft )?visual studio (?:community|professional|enterprise|ultimate|premium|express|test professional|team suite|build tools)(?: (?:19|20)\d{2})?(?: preview)?$",
                        @"^(?:microsoft )?visual studio (?:19|20)\d{2}(?: preview)?$"
                    },
                    new string[] { "devenv.exe" }),
                P(".NET Framework SDK", "C#/.NET", "https://dotnet.microsoft.com/en-us/download/dotnet-framework",
                    new string[] { @"\.net framework \d+(?:\.\d+)* sdk$" }, new string[0]),
                P(".NET SDK", "C#/.NET", "https://dotnet.microsoft.com/en-us/download",
                    new string[] { @"\.net sdk\b", @"^dotnet$" }, new string[] { "dotnet.exe" }),

                // Java / JVM / Android
                P("Android Studio", "AI 与 IDE", "https://developer.android.com/studio", new string[] { @"\bandroid studio\b" }, new string[] { "studio64.exe" }),
                P("IntelliJ IDEA", "AI 与 IDE", "https://www.jetbrains.com/idea/download/", new string[] { @"\bintellij\b" }, new string[] { "idea64.exe" }),
                P("Eclipse Temurin / Java JDK", "Java", "https://adoptium.net/", new string[] { "__never_direct__" }, new string[0]),
                P("Eclipse IDE", "AI 与 IDE", "https://eclipseide.org/", new string[] { @"\beclipse ide\b", @"^eclipse$" }, new string[] { "eclipse.exe" }),
                P("Gradle", "Java", "https://gradle.org/releases/", new string[] { @"^gradle(?:$|[ -]+\d)" }, new string[] { "gradle.exe", "gradle.bat" }),
                P("Apache Maven", "Java", "https://maven.apache.org/download.cgi", new string[] { @"\bmaven\b", @"^apache-maven" }, new string[] { "mvn.cmd", "mvn.exe" }),
                P("Kotlin", "Kotlin", "https://kotlinlang.org/docs/command-line.html", new string[] { @"^kotlin(?:c|[- ]compiler)?(?:$|[ -]+\d)" }, new string[] { "kotlinc.exe", "kotlinc.bat", "kotlin.bat" }),
                P("Scala", "Scala", "https://www.scala-lang.org/download/", new string[] { @"^scala(?:$|[ -]+(?:cli\b|\d))", @"\bscala \d" }, new string[] { "scala.exe", "scala.bat", "scalac.bat" }),
                P("Java JDK", "Java", "https://adoptium.net/temurin/releases/",
                    new string[] { @"\b(?:open)?jdk(?:\b|\d)", @"\bjava(?:\(tm\))? (?:se )?development kit\b", @"\b(?:temurin|corretto|graalvm|zulu)(?:\b|\d)" },
                    new string[] { "javac.exe" }),

                // C / C++ 与底层构建
                P("CLion", "AI 与 IDE", "https://www.jetbrains.com/clion/download/", new string[] { @"\bclion\b" }, new string[] { "clion64.exe" }),
                P("CMake", "C/C++", "https://cmake.org/download/", new string[] { @"^cmake\b" }, new string[] { "cmake.exe" }),
                P("Ninja", "C/C++", "https://ninja-build.org/", new string[] { @"^ninja\b" }, new string[] { "ninja.exe" }),
                P("LLVM/Clang", "C/C++", "https://github.com/llvm/llvm-project/releases", new string[] { @"^llvm\b", @"\bclang\b" }, new string[] { "clang.exe", "clang++.exe", "clang-cl.exe" }),
                P("MinGW-w64", "C/C++", "https://www.mingw-w64.org/downloads/", new string[] { @"\bmingw\b", @"\bmsys2\b", @"\bw64devkit\b" }, new string[] { "gcc.exe", "g++.exe" }),
                P("Windows SDK", "C/C++", "https://learn.microsoft.com/en-us/windows/apps/windows-sdk/",
                    new string[] { @"^windows software development kit\b", @"^windows sdk(?:$|[ -]+\d)" }, new string[0]),

                // Go / Rust / Dart / Flutter
                P("GoLand", "AI 与 IDE", "https://www.jetbrains.com/go/download/", new string[] { @"\bgoland\b" }, new string[] { "goland64.exe" }),
                P("Go", "Go", "https://go.dev/dl/", new string[] { @"^go$", @"^go[- ]?(?:version\s+)?\d+\.\d+\b", @"\bgolang\b", @"^go programming language\b" }, new string[] { "go.exe" }),
                P("Rust", "Rust", "https://rustup.rs/", new string[] { @"^rustup\b", @"^rust[ -]+(?:\d|toolchain\b|programming language\b|\(msvc\))", @"^rustc\b" }, new string[] { "rustc.exe", "cargo.exe" }),
                P("Flutter SDK", "Dart", "https://docs.flutter.dev/install", new string[] { @"^flutter\b" }, new string[] { "flutter.bat", "flutter.exe" }),
                P("Dart SDK", "Dart", "https://dart.dev/get-dart", new string[] { @"\bdart sdk\b", @"^dart$" }, new string[] { "dart.exe", "dart.bat" }),

                // PHP / Ruby / Lua / Perl
                P("PhpStorm", "AI 与 IDE", "https://www.jetbrains.com/phpstorm/download/", new string[] { @"\bphpstorm\b" }, new string[] { "phpstorm64.exe" }),
                P("PHP", "PHP", "https://www.php.net/downloads.php", new string[] { @"^php(?:$|[ -]*(?:\d+\.\d+|for windows\b))" }, new string[] { "php.exe" }),
                P("RubyMine", "AI 与 IDE", "https://www.jetbrains.com/rubymine/download/", new string[] { @"\brubymine\b" }, new string[] { "rubymine64.exe" }),
                P("Ruby", "Ruby", "https://rubyinstaller.org/", new string[] { @"^ruby(?:$|[- ]?(?:\d+[.\d]*|\+?devkit\b))", @"\brubyinstaller\b" }, new string[] { "ruby.exe" }),
                P("Lua", "Lua", "https://www.lua.org/download.html", new string[] { @"^lua\b", @"\bluajit\b" }, new string[] { "lua.exe", "luajit.exe" }),
                P("Perl", "Perl", "https://strawberryperl.com/", new string[] { @"\bstrawberry perl\b", @"^perl\b", @"\bactiveperl\b" }, new string[] { "perl.exe" }),

                // R 语言保持独立。GIS、遥感及其他专用科研环境统一归入“其他”。
                P("RStudio", "R", "https://docs.posit.co/ide/user/download.html", new string[] { @"^rstudio\b" }, new string[] { "rstudio.exe" }),
                P("R", "R", "https://cran.r-project.org/bin/windows/base/",
                    new string[] { @"^r for windows\b", @"\br for windows \d", @"^r-\d+(?:\.\d+)+$" }, new string[] { "Rscript.exe", "R.exe" }),
                P("Julia", "其他", "https://julialang.org/downloads/", new string[] { @"^julia\b" }, new string[] { "julia.exe" }),
                P("MATLAB", "其他", "https://www.mathworks.com/products/matlab.html", new string[] { @"^matlab\b" }, new string[] { "matlab.exe" }),
                P("ArcGIS Pro", "其他", "https://www.esri.com/en-us/arcgis/products/arcgis-pro/overview", new string[] { @"^arcgis pro(?: \d+(?:\.\d+)*)?$" }, new string[] { "ArcGISPro.exe" }),
                P("ArcGIS Desktop", "其他", "https://www.esri.com/en-us/arcgis/products/arcgis-desktop/overview", new string[] { @"^arcgis desktop \d" }, new string[] { "ArcMap.exe" }),
                P("QGIS", "其他", "https://qgis.org/download/", new string[] { @"^qgis(?:$|[ -]+(?:ltr\b|\d))" }, new string[] { "qgis-bin.exe", "qgis-ltr-bin.exe" }),
                P("ENVI", "其他", "https://www.nv5geospatialsoftware.com/Products/ENVI", new string[] { @"^envi \d+(?:\.\d+)*$" }, new string[] { "idl.exe" }),
                P("ESA SNAP", "其他", "https://step.esa.int/main/download/snap-download/", new string[] { @"^esa[-\s]?snap\b", @"^snap$" }, new string[] { "snap64.exe", "gpt.exe" }),

                // 数据库与数据客户端
                P("Azure Data Studio", "数据库", "https://learn.microsoft.com/en-us/sql/tools/whats-happening-azure-data-studio", new string[] { @"^azure data studio\b" }, new string[] { "azuredatastudio.exe" }),
                P("DBeaver", "数据库", "https://dbeaver.io/download/", new string[] { @"^dbeaver\b" }, new string[] { "dbeaver.exe" }),
                P("PostgreSQL", "数据库", "https://www.postgresql.org/download/windows/", new string[] { @"^postgresql(?:$|[ -]+\d)" }, new string[] { "psql.exe", "postgres.exe" }),
                P("MySQL", "数据库", "https://dev.mysql.com/downloads/", new string[] { @"^mysql(?:$|[ -]+(?:server\b|shell\b|\d))" }, new string[] { "mysqld.exe", "mysql.exe" }),
                P("MariaDB", "数据库", "https://mariadb.org/download/", new string[] { @"^mariadb\b" }, new string[] { "mariadbd.exe" }),
                P("MongoDB", "数据库", "https://www.mongodb.com/try/download/community", new string[] { @"^mongodb(?:$|[ -]+(?:server\b|compass\b|shell\b|\d))" }, new string[] { "mongod.exe", "mongosh.exe" }),
                P("Redis", "数据库", "https://redis.io/downloads/", new string[] { @"^redis\b", @"\bmemurai\b" }, new string[] { "redis-server.exe", "redis-cli.exe" }),
                P("SQL Server LocalDB", "数据库", "https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb", new string[] { @"sql server.*localdb" }, new string[] { "sqllocaldb.exe" }),
                P("SQLite", "数据库", "https://www.sqlite.org/download.html", new string[] { @"^sqlite3?\b" }, new string[] { "sqlite3.exe" }),

                // 容器、版本控制与终端工具
                P("Docker Desktop", "开发工具", "https://www.docker.com/products/docker-desktop/", new string[] { @"^docker desktop\b", @"^docker$" }, new string[] { "docker.exe" }),
                P("Podman", "开发工具", "https://podman.io/", new string[] { @"^podman\b" }, new string[] { "podman.exe" }),
                P("GitHub CLI", "开发工具", "https://cli.github.com/", new string[] { @"^github cli\b" }, new string[] { "gh.exe" }),
                P("Git", "开发工具", "https://git-scm.com/install/windows", new string[] { @"^git$", @"^git\s+\d", @"^git for windows\b" }, new string[] { "git.exe" }),
                P("WSL", "开发工具", "https://learn.microsoft.com/windows/wsl/install", new string[] { @"^windows subsystem for linux\b", @"^wsl$" }, new string[] { "wsl.exe" }),
                P("PowerShell 7", "开发工具", "https://github.com/PowerShell/PowerShell/releases", new string[] { @"^(?:microsoft )?powershell 7\b", @"^pwsh$" }, new string[] { "pwsh.exe" }),
                P("Windows Terminal", "开发工具", "https://github.com/microsoft/terminal", new string[] { @"^windows terminal\b" }, new string[] { "wt.exe" }),
                P("FFmpeg", "开发工具", "https://ffmpeg.org/download.html", new string[] { @"^ffmpeg\b" }, new string[] { "ffmpeg.exe" }),
                P("Postman", "开发工具", "https://www.postman.com/downloads/", new string[] { @"^postman\b" }, new string[] { "Postman.exe" })
            };

            // 移除占位项并预编译所有正则表达式
            var valid = new List<Product>(list.Length);
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i].Patterns.Length == 1 && list[i].Patterns[0] == "__never_direct__") continue;
                var compiled = new Regex[list[i].Patterns.Length];
                for (int j = 0; j < list[i].Patterns.Length; j++)
                {
                    compiled[j] = new Regex(list[i].Patterns[j],
                        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                }
                list[i].CompiledPatterns = compiled;
                valid.Add(list[i]);
            }
            return valid.ToArray();
        }

        static Dictionary<string, Product> BuildExeMap()
        {
            var map = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < Products.Length; i++)
            {
                Product p = Products[i];
                for (int j = 0; j < p.Exes.Length; j++)
                {
                    string exe = p.Exes[j];
                    if (!map.ContainsKey(exe)) map[exe] = p;
                }
            }
            return map;
        }

        // 仅归并产品目录的分类标签，不能用这些词去匹配本机软件名。
        internal static string Category(string label)
        {
            if (label.IndexOf("GIS", StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.Contains("地理信息") || label.Contains("遥感") || label.Contains("科研") ||
                label.Contains("科学计算")) return "其他";
            return label;
        }

        static Product P(string n, string l, string u, string[] p, string[] e)
        {
            return new Product { Name = n, Language = Category(l), Url = u, Patterns = p, Exes = e };
        }

        public static bool IsNoise(string name)
        {
            return !string.IsNullOrEmpty(name) && NoisePattern.IsMatch(name);
        }

        // JRE 与 JDK 可来自同一发行商，单独的运行时没有编译器。
        static readonly Regex JavaRuntime = new Regex(
            @"\b(?:jre(?:\b|\d)|java(?: se)? runtime\b|runtime environment\b)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static Product MatchName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            string trimmed = name.Trim();
            if (trimmed.Length == 0 || IsNoise(trimmed)) return null;
            for (int i = 0; i < Products.Length; i++)
            {
                Regex[] regexes = Products[i].CompiledPatterns;
                for (int j = 0; j < regexes.Length; j++)
                {
                    if (!regexes[j].IsMatch(trimmed)) continue;
                    if (Products[i].Name == "Java JDK" && JavaRuntime.IsMatch(trimmed)) return null;
                    return Products[i];
                }
            }
            return null;
        }

        public static Product MatchExe(string file)
        {
            if (string.IsNullOrEmpty(file)) return null;
            Product p;
            return ExeMap.TryGetValue(file, out p) ? p : null;
        }
    }
}
