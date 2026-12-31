<#
.SYNOPSIS
    Builds dist\PlainStart-Store.msix, the package to upload to the Microsoft Store.

.DESCRIPTION
    The package is unsigned: Microsoft signs it after certification. IdentityName, Publisher and
    PublisherDisplayName are the ones Partner Center shows under PlainStart > Product identity; the
    Store refuses any other. A fork needs its own.

.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-store.ps1
#>
[CmdletBinding()]
param(
    [string]$IdentityName = 'haykb.PlainStart',
    [string]$Publisher = 'CN=4C279C7B-19F4-412F-9D39-CFDE416B105C',
    [string]$PublisherDisplayName = 'haykb',
    # Four parts; the Store requires the last one to be 0. Default: the project's version.
    [string]$Version
)

$ErrorActionPreference = 'Stop'

$repo    = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repo 'src\PlainStart\PlainStart.csproj'
$dist    = Join-Path $repo 'dist'
$layout  = Join-Path $dist 'store'
$package = Join-Path $dist 'PlainStart-Store.msix'

if (-not $Version) { $Version = ([xml](Get-Content $project -Raw)).SelectSingleNode('//Version').InnerText + '.0' }
if ($Version -notmatch '^[1-9]\d*\.\d+\.\d+\.0$') { throw "Version must look like 1.2.3.0, not '$Version'." }

$sdk = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.*\x64\makeappx.exe" -ErrorAction SilentlyContinue |
    Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1
if (-not $sdk) { throw "Building the package needs the Windows SDK:  winget install Microsoft.WindowsSDK.10.0.26100" }
$sdk = $sdk.DirectoryName

if (Test-Path $layout) { Remove-Item $layout -Recurse -Force }
Write-Host "Building a self-contained PlainStart..."
& dotnet publish $project -c Release -r win-x64 --self-contained true -p:DebugType=none -o $layout --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (exit code $LASTEXITCODE)." }

# ---- pictures, all drawn from the icon's 1024 px master ----
Add-Type -AssemblyName System.Drawing
$assets = Join-Path $layout 'Assets'
New-Item -ItemType Directory $assets | Out-Null
$master = [System.Drawing.Image]::FromFile((Join-Path $repo 'docs\icon\PlainStart-1024.png'))
function Save-Logo([string]$name, [int]$size, [double]$fill) {
    $bitmap = New-Object System.Drawing.Bitmap $size, $size
    $g = [System.Drawing.Graphics]::FromImage($bitmap)
    $g.InterpolationMode = 'HighQualityBicubic'
    $g.PixelOffsetMode = 'HighQuality'
    $icon = [int][math]::Round($size * $fill)
    $at = [int][math]::Floor(($size - $icon) / 2)
    $g.DrawImage($master, (New-Object System.Drawing.Rectangle $at, $at, $icon, $icon))
    $g.Dispose()
    $bitmap.Save((Join-Path $assets "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()
}
try {
    foreach ($scale in 100, 125, 150, 200, 400) {
        Save-Logo "StoreLogo.scale-$scale" ([int][math]::Round(50 * $scale / 100)) 1
        Save-Logo "Square44x44Logo.scale-$scale" ([int][math]::Round(44 * $scale / 100)) 1
        Save-Logo "Square150x150Logo.scale-$scale" ([int][math]::Round(150 * $scale / 100)) 0.6
    }
    foreach ($size in 16, 20, 24, 30, 32, 36, 40, 48, 60, 64, 72, 80, 96, 256) {
        Save-Logo "Square44x44Logo.targetsize-$size" $size 1
        Save-Logo "Square44x44Logo.targetsize-${size}_altform-unplated" $size 1
    }
}
finally { $master.Dispose() }

# ---- manifest ----
$manifest = Get-Content (Join-Path $repo 'packaging\AppxManifest.xml') -Raw -Encoding UTF8
$values = @{ IdentityName = $IdentityName; Publisher = $Publisher; PublisherDisplayName = $PublisherDisplayName; Version = $Version }
foreach ($name in $values.Keys) {
    $manifest = $manifest.Replace("{$name}", [System.Security.SecurityElement]::Escape($values[$name]))
}
[IO.File]::WriteAllText((Join-Path $layout 'AppxManifest.xml'), $manifest)

# ---- resource index and package ----
$config = Join-Path $dist 'priconfig.xml'
& (Join-Path $sdk 'makepri.exe') createconfig /cf $config /dq en-US /o | Out-Null
if ($LASTEXITCODE -ne 0) { throw "makepri createconfig failed (exit code $LASTEXITCODE)." }
# Without this, makepri splits the pictures over several .pri files meant for a bundle.
[xml]$xml = Get-Content $config -Raw
$split = $xml.SelectSingleNode('//packaging')
if ($split) { [void]$split.ParentNode.RemoveChild($split); $xml.Save($config) }
& (Join-Path $sdk 'makepri.exe') new /pr $layout /cf $config /mn (Join-Path $layout 'AppxManifest.xml') /of (Join-Path $layout 'resources.pri') /o | Out-Null
if ($LASTEXITCODE -ne 0) { throw "makepri new failed (exit code $LASTEXITCODE)." }
Remove-Item $config

& (Join-Path $sdk 'makeappx.exe') pack /d $layout /p $package /o | Out-Null
if ($LASTEXITCODE -ne 0) { throw "makeappx failed (exit code $LASTEXITCODE)." }

$size = [math]::Round((Get-Item $package).Length / 1MB, 1)
Write-Host ""
Write-Host "Done: $package ($size MB), $IdentityName $Version"
