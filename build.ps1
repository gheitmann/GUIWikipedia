param(
    [string]$MediaPortalPath = "C:\Program Files\Team MediaPortal\MediaPortal",
    [string]$Output = "dist",
    [string]$Version = "1.39.0.6"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$source = Join-Path $root "Source"
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "C# compiler not found: $csc" }

$core = Join-Path $MediaPortalPath "Core.dll"
$utils = Join-Path $MediaPortalPath "Utils.dll"
$commonUtils = Join-Path $MediaPortalPath "Common.Utils.dll"
$dialogs = Join-Path $MediaPortalPath "plugins\Windows\Dialogs.dll"
foreach ($file in @($core, $utils, $commonUtils, $dialogs)) {
    if (-not (Test-Path $file)) { throw "MediaPortal assembly not found: $file" }
}
if (-not [System.IO.Path]::IsPathRooted($Output)) { $Output = Join-Path $root $Output }
if (-not (Test-Path $Output)) { New-Item -ItemType Directory -Path $Output | Out-Null }
$Output = (Resolve-Path $Output).Path

$dll = Join-Path $Output "GUIWikipedia.dll"
& $csc /nologo /target:library /platform:anycpu /optimize+ /warn:0 "/out:$dll" `
    "/reference:$core" "/reference:$utils" "/reference:$commonUtils" "/reference:$dialogs" `
    /reference:System.dll /reference:System.Core.dll /reference:System.Data.dll `
    /reference:System.Drawing.dll /reference:System.Windows.Forms.dll `
    "/resource:$source\Wikipedia.gif,GUIWikipedia.Wikipedia.gif" `
    "/resource:$source\WikipediaDisabled.gif,GUIWikipedia.WikipediaDisabled.gif" `
    (Join-Path $source "GUIWikipedia.cs") `
    (Join-Path $source "WikipediaArticle.cs") `
    (Join-Path $source "WikipediaImage.cs") `
    (Join-Path $source "Properties\AssemblyInfo.cs") `
    (Join-Path $source "SolutionInfo.cs")
if ($LASTEXITCODE -ne 0) { throw "Compilation failed." }

$assembly = [Reflection.AssemblyName]::GetAssemblyName($dll)
Write-Host ("Assembly: {0} {1} {2}" -f $assembly.Name, $assembly.Version, $assembly.ProcessorArchitecture)
if ($assembly.ProcessorArchitecture -ne "MSIL") { throw "Expected AnyCPU/MSIL assembly." }
if ($assembly.Version -ne [Version]"1.39.0.0") { throw 'Assembly version must stay 1.39.0.0 because of CompatibleVersion("Own").' }

$stage = Join-Path $Output "package"
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Path (Join-Path $stage "Plugins\Windows") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "Skins") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "Source") -Force | Out-Null
Copy-Item $dll (Join-Path $stage "Plugins\Windows\GUIWikipedia.dll")
Copy-Item (Join-Path $root "Skins\*") (Join-Path $stage "Skins") -Recurse -Force
Copy-Item (Join-Path $root "README.md") (Join-Path $stage "README.md")
Copy-Item (Join-Path $root "SKINNING.md") (Join-Path $stage "SKINNING.md")
Copy-Item (Join-Path $root "NOTICE.md") (Join-Path $stage "NOTICE.md")
Copy-Item (Join-Path $root "LICENSE") (Join-Path $stage "LICENSE")
Copy-Item (Join-Path $source "*.cs") (Join-Path $stage "Source")
Copy-Item (Join-Path $source "Properties\AssemblyInfo.cs") (Join-Path $stage "Source")

$zip = Join-Path $Output ("GUIWikipedia-{0}-AnyCPU.zip" -f $Version)
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zip -CompressionLevel Optimal
$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLower()
"$hash  $(Split-Path -Leaf $zip)" | Set-Content "$zip.sha256" -NoNewline

$mpe1 = Join-Path $Output ("GUIWikipedia-{0}.mpe1" -f $Version)
python (Join-Path $root "tools\build_mpe1.py") --config (Join-Path $root "packaging\mpe1.json") --output $mpe1
if ($LASTEXITCODE -ne 0) { throw "MPE1 build failed." }
python (Join-Path $root "tools\verify_mpe1.py") $mpe1
if ($LASTEXITCODE -ne 0) { throw "MPE1 verification failed." }

Write-Host "Built $dll"
Write-Host "Packaged $zip"
Write-Host "Packaged $mpe1"
