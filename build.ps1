$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$csc64 = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$csc = if (Test-Path $csc64) { $csc64 } else { Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { Write-Error 'csc.exe not found (.NET Framework 4.x required)'; exit 1 }
New-Item -ItemType Directory -Force -Path dist, dist\dev, assets | Out-Null

if (!(Test-Path assets\NS.ico) -or !(Test-Path assets\NS-256.png) -or
    (Get-Item assets\NS.svg).LastWriteTimeUtc -gt (Get-Item assets\NS.ico).LastWriteTimeUtc -or
    (Get-Item assets\make-icon.ps1).LastWriteTimeUtc -gt (Get-Item assets\NS.ico).LastWriteTimeUtc) {
    & (Join-Path $PSScriptRoot 'assets\make-icon.ps1')
}

# 固定官方 WebView2 SDK，在构建时校验并部署。用户运行 NS.exe 时不下载任何文件。
$version = '1.0.2903.40'
$zip = Join-Path $PSScriptRoot "dist\dev\Microsoft.Web.WebView2.$version.zip"
$hash = 'EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74'
if (!(Test-Path -LiteralPath $zip) -or (Get-FileHash -LiteralPath $zip).Hash -ne $hash) {
    $url = "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg"
    Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $zip
}
if ((Get-FileHash -LiteralPath $zip).Hash -ne $hash) { throw 'WebView2 SDK checksum mismatch' }
$sdk = Join-Path $PSScriptRoot "dist\dev\WebView2-$version"
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    foreach ($path in @('lib/net462/Microsoft.Web.WebView2.Core.dll','lib/net462/Microsoft.Web.WebView2.WinForms.dll',
                        'build/native/x64/WebView2Loader.dll','build/native/x86/WebView2Loader.dll','build/native/arm64/WebView2Loader.dll')) {
        $target = Join-Path $sdk $path
        New-Item -ItemType Directory -Force -Path (Split-Path $target) | Out-Null
        [IO.Compression.ZipFileExtensions]::ExtractToFile($archive.GetEntry($path), $target, $true)
    }
} finally { $archive.Dispose() }
$core = "$sdk\lib\net462\Microsoft.Web.WebView2.Core.dll"
$forms = "$sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll"
# 按 SDK 目录结构部署微软原签名组件，不在运行时写入或加载内嵌 DLL。
foreach ($out in @('dist', 'dist\dev')) {
    Copy-Item -LiteralPath $core, $forms -Destination $out -Force
    foreach ($arch in @('x64','x86','arm64')) {
        $native = Join-Path $out "runtimes\win-$arch\native"
        New-Item -ItemType Directory -Force -Path $native | Out-Null
        Copy-Item -LiteralPath "$sdk\build\native\$arch\WebView2Loader.dll" -Destination $native -Force
    }
}
Copy-Item -LiteralPath WebView2-LICENSE.txt -Destination dist -Force
$framework = Split-Path -Parent $csc
$metadata = Join-Path $env:WINDIR 'System32\WinMetadata'
$embeddedResources = @(
    "/r:$framework\System.Runtime.dll",
    "/r:$metadata\Windows.System.winmd",
    "/r:$metadata\Windows.Foundation.winmd",
    "/r:$metadata\Windows.Storage.winmd",
    "/r:$core",
    "/r:$forms",
    "/resource:WebView2-LICENSE.txt,NS.WebView2.License",
    "/resource:assets\NS.ico,NS.ui.NS.ico",
    "/resource:assets\NS.svg,NS.ui.NS.svg",
    "/resource:src\ui\index.html,NS.ui.index.html",
    "/resource:src\ui\styles.css,NS.ui.styles.css",
    "/resource:src\ui\app.js,NS.ui.app.js"
)

$uiSources = 'src\Catalog.cs', 'src\Scanner.cs', 'src\Discovery.cs', 'src\PackageDiscovery.cs', 'src\Lang.cs', 'src\UiControls.cs', 'src\MainForm.cs', 'src\DesktopWindow.cs', 'src\SystemLauncher.cs'

& $csc /nologo /optimize+ /codepage:65001 /target:winexe /platform:anycpu /win32manifest:app.manifest /win32icon:assets\NS.ico `
    /r:System.dll /r:System.Web.Extensions.dll /r:System.Xml.dll /r:System.IO.Compression.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    $embeddedResources `
    /out:dist\NS.exe $uiSources src\Program.cs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& $csc /nologo /optimize+ /codepage:65001 /target:exe /platform:anycpu `
    /r:System.dll /r:System.Web.Extensions.dll /r:System.Xml.dll /r:System.IO.Compression.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    $embeddedResources `
    /out:dist\dev\UiPreview.exe $uiSources tests\UiPreview.cs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& $csc /nologo /optimize+ /codepage:65001 /target:exe /platform:anycpu /r:System.dll /r:System.Web.Extensions.dll /r:System.Xml.dll /r:System.IO.Compression.dll `
    /out:dist\dev\ScannerTests.exe tests\ScannerTests.cs src\Catalog.cs src\Scanner.cs src\Discovery.cs src\PackageDiscovery.cs src\Lang.cs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& .\dist\dev\ScannerTests.exe
exit $LASTEXITCODE
