<p align="center">
  <img src="assets/NS-256.png" width="88" alt="NS">
</p>
<h1 align="center">NS · Windows 开发环境扫描与诊断</h1>
<p align="center">查清本机装了哪些开发工具、各自的版本和安装目录，排查终端找不到命令的原因。</p>
<p align="center">
  <a href="https://github.com/iceadsdsa/NS/releases/latest/download/NS-Windows.zip"><strong>下载 Windows 便携版</strong></a> ·
  <a href="https://github.com/iceadsdsa/NS/releases">版本记录</a> ·
  <a href="docs/guide.md">扫描与配置说明</a> ·
  <a href="https://github.com/iceadsdsa/NS/issues">反馈问题</a>
</p>
<p align="center">Windows 10 / 11　·　简体中文 / English　·　浅色、深色与跟随系统</p>

![NS 浅色环境概览，显示工具版本、安装位置、PATH 状态和识别来源](docs/overview.png)

> 两张界面截图均使用示例数据。实际结果取决于本机安装内容、权限和扫描范围。

## 快速开始

1. 在 [Releases](https://github.com/iceadsdsa/NS/releases/latest) 下载 **`NS-Windows.zip`**。标有 `Source code` 的压缩包供自行编译使用。
2. 完整解压到一个新文件夹，保留 `NS.exe` 同级的两个 WebView2 DLL 和 `runtimes` 文件夹。从 1.x 升级时也要完整解压。
3. 双击 **`NS.exe`**，程序会以当前用户权限自动扫描。安装或卸载工具后按 **F5** 刷新。

运行需要 .NET Framework 4.6.2 或更高版本。完整界面使用 WebView2 Runtime，初始化失败时会尝试切换到基础模式。普通桌面扫描不依赖默认浏览器，也不监听本地端口。

## 用 NS 排查问题

| 你遇到的情况 | 可以这样检查 |
| --- | --- |
| 装了多个 Python，分不清版本 | 在「环境概览」按 **Ctrl + F** 搜索 Python，比较版本、安装路径和识别来源。不同安装目录可以各自保留一条记录。 |
| 安装了工具，终端却找不到命令 | 先看该条目的 PATH 标记，再到「PATH 诊断」检查用户和系统路径中的失效目录、重复项和商店占位项。 |
| 不确定是否需要配置 JAVA_HOME | 打开「配置教程」查看备份、修改、验证和回退步骤。**未配置通常不影响使用**，有些工具会自动发现运行时。仅在项目或工具明确要求时修改。 |
| 想查找官方下载地址 | 在「官方下载」按名称、类别或网址搜索。已识别的项目显示安装标记，有版本信息时一并显示。 |
| 需要交给同事排查 | 导出 Markdown、JSON 或文本报告。分享前先检查用户名、机器名、安装路径和环境变量值。 |

<details>
<summary><strong>查看深色模式下的官方下载页</strong></summary>

![NS 深色官方下载页，展示分类、版本标记、官网和安装指南](docs/catalog.png)

</details>

## 扫描如何工作

NS 从注册表、MSIX、WinGet、PATH、运行时与项目目录收集线索，交叉核对包元数据、命令入口和文件，再按名称、版本及位置合并结果。扫描时不会运行发现的命令，也不会导入项目代码。

- **下载目录与安装状态分开维护。** 2.0.0 提供 105 个官网或安装指南入口。只有扫描发现对应项目，才会显示安装标记。未收录的开发工具也可以通过用途声明和有效入口被识别。
- **项目依赖有搜索范围。** 默认检查常用工程目录及部分磁盘浅层目录。特殊目录可以在 PowerShell 中临时指定，多个路径用分号分隔。在解压目录运行下面两行即可，不会写入系统设置。

```powershell
$env:NS_PROJECT_ROOTS = 'D:\Work;E:\Repos'
.\NS.exe
```

扫描会限制目录深度和数量。动态版本、缺少元数据或无权访问的安装目录可能漏检。更多细节见[识别依据和扫描范围](docs/guide.md)。

## 本地数据与操作权限

扫描在本机完成，不上传扫描结果，也不会自动修改注册表、PATH 或项目文件。界面缓存优先写入程序目录的 `.ns-data`，不可用时尝试 `%LOCALAPPDATA%\NS`。

「配置」打开 Windows 环境变量设置。「官网」访问第三方网站。卸载操作需要确认，随后交给 Windows 登记的卸载程序处理。使用 **Esc** 可关闭当前弹窗或菜单。

## 从源码构建

在 Windows 10 / 11 上使用 Windows PowerShell 和 .NET Framework 4.6.2 或以上版本。首次构建会从 NuGet 下载固定版本的 WebView2 SDK 并校验 SHA-256，后续构建复用本地缓存。

```powershell
git clone https://github.com/iceadsdsa/NS.git
cd NS
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
.\dist\NS.exe
```

构建脚本自动运行扫描器测试，成功时输出 `ALL PASS`。桌面回归测试、命令行导出和官网链接维护见[使用与开发指南](docs/guide.md)。WebView2 组件的许可见 [WebView2-LICENSE.txt](WebView2-LICENSE.txt)。

提交[漏检或误报反馈](https://github.com/iceadsdsa/NS/issues)时，请注明 NS 版本、Windows 版本、安装方式和预期结果，并把个人目录替换成示例路径。

本项目使用 AI 辅助开发。
