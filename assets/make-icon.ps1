# Render the path-only NS.svg master with Windows' built-in WPF geometry parser.
# Use absolute, user-space linear gradients and opaque #RRGGBB path fills.
param([string]$OutDir = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing, WindowsBase, PresentationCore
[xml]$source = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'NS.svg') -Raw -Encoding UTF8
$view = $source.svg.viewBox -split '\s+'
$side = [double]$view[2]
$brushes = @{}
foreach ($grad in $source.svg.defs.linearGradient) {
    $brush = [Windows.Media.LinearGradientBrush]::new()
    $brush.MappingMode = 'Absolute'
    $brush.StartPoint = [Windows.Point]::new([double]$grad.x1,[double]$grad.y1)
    $brush.EndPoint = [Windows.Point]::new([double]$grad.x2,[double]$grad.y2)
    foreach ($stop in $grad.stop) {
        $color = [Windows.Media.ColorConverter]::ConvertFromString($stop.'stop-color')
        $brush.GradientStops.Add([Windows.Media.GradientStop]::new($color,[double]$stop.offset))
    }
    $brush.Freeze()
    $brushes["url(#$($grad.id))"] = $brush
}
$art = [Windows.Media.DrawingVisual]::new()
$context = $art.RenderOpen()
try {
    foreach ($path in $source.svg.path) {
        $fill = $brushes[$path.fill]
        if (!$fill) { $fill = [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString($path.fill)) }
        $context.DrawGeometry($fill, $null, [Windows.Media.Geometry]::Parse($path.d))
    }
} finally { $context.Close() }

function Render-Icon([int]$n) {
    # Supersample the vector at each output size before resolving edge pixels.
    $pixels = if ($n -lt 128) { 8 * $n } else { 4 * $n }
    $art.Transform = [Windows.Media.ScaleTransform]::new($pixels / $side, $pixels / $side)
    $raster = [Windows.Media.Imaging.RenderTargetBitmap]::new($pixels, $pixels, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
    $raster.Render($art)
    $downscaled = [Windows.Media.Imaging.TransformedBitmap]::new($raster, [Windows.Media.ScaleTransform]::new($n/$pixels, $n/$pixels))
    $image = [Windows.Media.Imaging.FormatConvertedBitmap]::new($downscaled,[Windows.Media.PixelFormats]::Bgra32,$null,0)
    $bmp = [System.Drawing.Bitmap]::new($n,$n,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $rect = [System.Drawing.Rectangle]::new(0,0,$n,$n)
    $data = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::WriteOnly, $bmp.PixelFormat)
    try { $image.CopyPixels([Windows.Int32Rect]::Empty,$data.Scan0,$data.Stride*$n,$data.Stride) }
    finally { $bmp.UnlockBits($data) }
    return $bmp
}

function Get-DibBytes([System.Drawing.Bitmap]$bmp) {
    $n = $bmp.Width
    $rect = New-Object System.Drawing.Rectangle(0, 0, $n, $n)
    $bd = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::ReadOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $stride = $bd.Stride
    $raw = New-Object byte[] ($stride * $n)
    [System.Runtime.InteropServices.Marshal]::Copy($bd.Scan0, $raw, 0, $raw.Length)
    $bmp.UnlockBits($bd)
    $maskRow = [int]([math]::Floor(($n + 31) / 32) * 4)
    $ms = New-Object System.IO.MemoryStream
    $bw = New-Object System.IO.BinaryWriter($ms)
    $bw.Write([int]40); $bw.Write([int]$n); $bw.Write([int]($n * 2))
    $bw.Write([int16]1); $bw.Write([int16]32); $bw.Write([int]0)
    $bw.Write([int]($n * $n * 4 + $maskRow * $n))
    $bw.Write([int]0); $bw.Write([int]0); $bw.Write([int]0); $bw.Write([int]0)
    for ($y = $n - 1; $y -ge 0; $y--) { $bw.Write($raw, $y * $stride, $n * 4) }
    # Legacy Windows clients read this bottom-up, DWORD-aligned transparency mask.
    $mask = New-Object byte[] ($maskRow * $n)
    for ($y = 0; $y -lt $n; $y++) {
        for ($x = 0; $x -lt $n; $x++) {
            if ($raw[$y * $stride + 4 * $x + 3] -eq 0) {
                $i = ($n - 1 - $y) * $maskRow + ($x -shr 3)
                $mask[$i] = $mask[$i] -bor (128 -shr ($x % 8))
            }
        }
    }
    $bw.Write($mask)
    $bw.Dispose()
    return , $ms.ToArray()
}

function Get-PngBytes([System.Drawing.Bitmap]$bmp) {
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $ms.Dispose()
    return , $ms.ToArray()
}

$sizes = 16, 20, 24, 32, 40, 48, 64, 96, 128, 256
$images = @()
foreach ($n in $sizes) {
    $bmp = Render-Icon $n
    if ($n -eq 256) {
        $images += , (Get-PngBytes $bmp)
        $bmp.Save((Join-Path $OutDir 'NS-256.png'), [System.Drawing.Imaging.ImageFormat]::Png)
    } else {
        $images += , (Get-DibBytes $bmp)
    }
    $bmp.Dispose()
}

$ico = New-Object System.IO.MemoryStream
$w = New-Object System.IO.BinaryWriter($ico)
$w.Write([int16]0); $w.Write([int16]1); $w.Write([int16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $n = $sizes[$i]; $len = $images[$i].Length
    $dim = if ($n -ge 256) { 0 } else { $n }
    $w.Write([byte]$dim); $w.Write([byte]$dim); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([int16]1); $w.Write([int16]32); $w.Write([int]$len); $w.Write([int]$offset)
    $offset += $len
}
foreach ($img in $images) { $w.Write($img) }
$w.Flush()
[System.IO.File]::WriteAllBytes((Join-Path $OutDir 'NS.ico'), $ico.ToArray())
Write-Host "NS.ico written ($($sizes -join ', ') px, $($ico.Length) bytes)"
$w.Dispose()
