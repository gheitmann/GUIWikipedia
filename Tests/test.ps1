param(
    [switch]$Live,
    [string]$MediaPortalPath = "C:\Program Files\Team MediaPortal\MediaPortal",
    [string]$Title = "Berlin",
    [string]$Language = "German"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestWikipedia.exe"
$plugin = Join-Path $root "dist\GUIWikipedia.dll"
if (-not (Test-Path $plugin)) {
    & (Join-Path $root "build.ps1") -MediaPortalPath $MediaPortalPath
    if ($LASTEXITCODE -ne 0) { throw "Plugin build failed." }
}
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll `
    (Join-Path $root "Tests\TestWikipedia.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
if (-not $Live) {
    Write-Host "Compiled $exe. Run with -Live to fetch a Wikipedia article."
    exit 0
}
$env:MP_ROOT = $MediaPortalPath
Push-Location $MediaPortalPath
try {
    & $exe $plugin $Title $Language
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
