# 使用与开发指南

[返回 NS 主页](../README.md)

## 启动与使用

双击解压目录中的 `NS.exe`，自行编译时在 `dist` 目录中运行。桌面版在自己的窗口内使用 WebView2 显示内嵌页面，扫描结果通过 WebView2 消息传递。正常启动不需要打开默认浏览器，也不监听本地端口。WebView2 初始化失败时会切换到基础模式，仍可扫描、搜索和打开安装目录。

界面缓存默认保存在程序目录的 `.ns-data` 下，目录无法使用时尝试 `%LOCALAPPDATA%\NS`。仅显式使用无界面服务或浏览器预览时才启用回环服务。

概览、分类筛选、搜索、报告与命令行使用同一份开发环境清单。报告中含本机安装路径和 PATH 诊断信息，分享前请检查内容。

## 打开目录与官网

安装位置、PATH 条目和详情页都使用 Windows 的文件夹关联。请在系统或文件管理器中设置默认打开方式，NS 不指定管理器的可执行文件。定位文件时会请求选中目标，能否高亮取决于文件管理器的支持。如果选中请求失败，NS 会重试打开文件所在目录。失效的 PATH 目录不可打开。

点击“官网”时，NS 仅接受内置目录中的 HTTPS 地址。桌面版优先通过 Windows 请求默认浏览器打开。检测到默认 Edge 正以管理员身份运行，或 Windows 拒绝启动浏览器时，NS 会用独立的 WebView2 隐私窗口打开官网。该窗口禁用本机消息桥和宿主对象。Windows 接受启动请求并不能保证浏览器最终加载成功。

## 扫描范围

- **环境概览**：
  - 启动时和按 F5 时重新扫描。先从注册表、MSIX、WinGet、PATH、运行时和项目目录寻找安装证据，再识别工具。查看详情可以核对发现路径。不会执行被扫描的命令或导入项目代码。
  - Windows 工具会核对命令名、可执行文件结构和可用的版本资源。目录外的独立工具需要产品名及明确的编译、调试或构建用途。普通应用不会仅因有安装记录就被收录。
  - Node.js 项目核对直接依赖、实际模块清单和入口文件。未收录的命令还需开发用途和对应脚本。Python 检查解释器、用户包目录、Conda 和虚拟环境的发行包元数据、版本及模块文件。识别目录外工具时还检查开发用途分类与命令入口。
  - Maven 和 Gradle 项目需能解析出 Spring Boot 版本，并在本地仓库找到对应版本且包含运行时类的 JAR。VS Code 扩展会核对发布者、扩展标识、版本、入口和卸载标记。SDK 内置工具可单独列出，扫描结果不代表命令已经加入 PATH。
  - 项目发现覆盖当前工作目录、固定磁盘浅层目录和常用工程目录（如 Projects、Code、source\repos）。额外工程目录可在启动前用用户环境变量 `NS_PROJECT_ROOTS` 指定，多个路径用分号隔开，例如 `D:\Work;E:\Repos`。不需要为每个项目添加规则。
  - 常用和额外工程目录向下检查两层，每层每个目录最多取 80 个子目录，合计最多访问 256 个目录。特殊包管理布局、动态版本、无权读取、位置超出范围或缺少可靠元数据时可能漏检。未标记不等于未安装。
  - **跨源智能融合与清洗**：穿透 Python 3.14+ 启动器定位真实解释器，区分 `.NET SDK` 与纯 Runtime 目录，过滤 `WindowsApps` 0 字节商店空壳别名，并将注册表、`PATH` 与磁盘目录合并去重。
  - **响应式可排序表格**：支持按技术栈分类胶囊快筛、`Ctrl+F` 即时搜索、多列自然排序、打开安装路径和查看详情。有可执行文件记录时，还可以在详情中定位程序文件。
  - **一键导出诊断报告**：支持直接复制 Markdown 摘要，或导出 `.md`、`.json`、`.txt` 完整报告。
- **系统与 PATH 诊断**：
  - 无 WMI 极速读取操作系统版本、CPU、物理内存、NS 自身实时内存占用与各磁盘分区空间。
  - 检测 `JAVA_HOME`、`PYTHONPATH`、`GOPATH`、`DOTNET_ROOT` 等 14 项核心开发环境变量配置及路径有效性。点击标题展开或收起，使用 −、百分比、+ 按钮缩小、复位或放大变量卡片（80% 至 160%）。
  - “配置教程”从判断是否需要设置开始，通过 11 步 JDK 示例说明备份、填写、验证与还原，逐项说明 14 个变量的用途和风险。命令可选中复制，NS 不代为执行。“配置”直接打开 Windows 环境变量对话框，由用户决定是否修改。
  - 逐条体检系统与用户 `PATH`，自动高亮**悬空失效目录（Missing）**、**重复冗余路径（Duplicate）**与**商店占位别名（Store Stub）**。
- **官方下载中心**：
  - 常用环境、框架和工具优先展示。需要通过包管理器或命令行安装的项目提供官方安装指南。只给本机扫描清单中有同名记录的项目标记版本，未标记的库可能已在某个项目或虚拟环境中安装。
  - 下载筛选将 JavaScript 和 TypeScript 合并为“JS / TS”。Kotlin、Scala、Dart、R、Ruby、Lua、Perl 及部分辅助工具归入“其他”。可用原语言、名称、命令、关键词或网址搜索，例如用 Dart 查找 Flutter，用 K8s 查找 kubectl。
  - 下载项目由 `Catalog.Downloads` 提供，官网按钮和检查脚本读取同一份清单。只增加下载入口时，在 `BuildDownloads` 中维护即可。`Catalog.Products` 提供基础身份规则，`src/PackageDiscovery.cs` 解析安装证据。识别出已知项目后才关联官网下载项。未知开发工具不会借用同名项目的官网。
- **关于与安全**：
  - 说明扫描范围、系统操作和键盘快捷键。

## 官网链接检查

独立脚本直接读取 `src\Catalog.cs` 构建的有效目录。NS 启动、扫描和进入下载页时均不会触发检查。开发者可以在项目目录运行一次，也可以保留一个定期检查的窗口。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Check-OfficialLinks.ps1
# 每 24 小时重新读取目录并检查，按 Ctrl+C 停止
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Check-OfficialLinks.ps1 -EveryHours 24
```

脚本仅探测目录中的公开 HTTPS 地址，不读取本机扫描结果，不保存安装包。默认并发 8，每次请求超时 15 秒，超时或连接中断时重试一次。先发 HEAD，必要时发 GET 读取响应头。检查结果覆盖写入 `dist\dev\official-links.csv`，可用 `-Report` 指定文件。

- `OK` 表示收到 2xx 响应，可通过 URL 与 Destination 比对跳转。HTTP 可达性不能证明网站归属或判断产品是否仍受支持。
- `Review` 表示需要复核，包括跨主机跳转（同名 www 前缀除外）、降级、超时或 403 等。遇到跨主机跳转会停下，核对厂商公告后再更新源地址。
- `Broken` 表示 GET 返回 404 或 410。单次执行全部通过返回 0，需复核返回 1，存在失效链接返回 2。脚本不会自动改写源码，修订官网地址后需重新构建。
- 已停止支持的工具保留原识别名称，入口指向厂商的迁移说明，如 [Azure Data Studio](https://learn.microsoft.com/en-us/sql/tools/whats-happening-azure-data-studio) 和 [ArcGIS Desktop](https://www.esri.com/en-us/arcgis/products/arcgis-desktop/overview)。Windsurf 按新版入口归入 [Devin Desktop](https://devin.ai/download)。

下载页排序参考 [Stack Overflow 开发者调查](https://survey.stackoverflow.co/2025/technology/)，兼顾 Windows 常用工具链。排序仅用于展示，不表示实时用户数排名。配置教程中有关 Path 备份的说明可参考 [Microsoft 的 setx 限制](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/setx)。

## 构建

使用 Windows 10/11 的 .NET Framework 4.6.2 或以上完整版、系统编译器和系统自带的 WinMetadata。首次构建从 NuGet 获取指定版本的 Microsoft.Web.WebView2 SDK 并校验，后续使用 dist/dev 缓存。SDK 许可见 [WebView2-LICENSE.txt](../WebView2-LICENSE.txt)。

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

构建产物：

- `dist\NS.exe`：主程序。移动时需一并保留同目录的两个 WebView2 DLL、runtimes 文件夹和许可文件。
- `dist\dev\`：自动化单元测试与实机渲染截图工具（`ScannerTests.exe` / `UiPreview.exe`），构建时自动运行单元测试并在全部通过时输出 `ALL PASS`。

运行 `dist\dev\UiPreview.exe --desktop-test` 可测试实际桌面窗口、扫描结果渲染、页面切换和缩放。测试宿主先验证本机扫描，再使用仅存在于测试窗口的模拟报告，逐一核对目录中所有分类的筛选数量及行标签。测试还会验证安装位置、PATH、文件定位和官网按钮发出的请求，模拟系统调用，不启动外部应用。测试结束后窗口自动关闭。

## 命令行模式

以下示例在源码根目录运行。便携版用户在解压目录里运行时，请去掉命令中的 dist 文件夹前缀。报告默认写入 NS.exe 所在目录，无法写入时尝试系统临时目录。重复运行会覆盖同名报告。

```powershell
# 生成纯文本环境与 PATH 体检报告 (ns-scan.txt)
dist\NS.exe --scan

# 生成结构化 JSON 完整诊断报告 (ns-scan.json)
dist\NS.exe --json
```

## 快捷键

- `F5`：立即重新并行扫描本机环境
- `Ctrl + F`：聚焦当前视图的即时搜索框
- `Esc`：关闭教程、详情、卸载确认弹窗或导出菜单
