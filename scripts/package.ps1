param(
    [string]$Version = "1.0.0",
    [string]$OutputDir = "",
    [switch]$SkipTests
)

$ErrorActionPreference = "Stop"

function Resolve-DotNet10 {
    $x64Dotnet = "C:\Program Files\dotnet\dotnet.exe"
    if (Test-Path $x64Dotnet) {
        return $x64Dotnet
    }

    $cmd = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($null -ne $cmd) {
        return $cmd.Source
    }

    throw "Could not find .NET SDK. Please install .NET 10 SDK (x64)."
}

$trimmedVersion = $Version.Trim()
if ([string]::IsNullOrWhiteSpace($trimmedVersion)) {
    throw "Version must not be empty."
}

$repoRoot = Split-Path -Parent $PSScriptRoot
$slnPath = Join-Path $repoRoot "BetterSkillTree.sln"

if (-not $SkipTests) {
    $dotnet = Resolve-DotNet10
    Write-Host "Running unit tests with $dotnet..." -ForegroundColor Cyan
    & $dotnet test $slnPath --configuration Release --verbosity normal
    if ($LASTEXITCODE -ne 0) {
        throw "Unit tests failed with exit code $LASTEXITCODE."
    }
}

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $repoRoot "dist"
}

if (-not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
}

$zipPath = Join-Path $OutputDir "BetterSkillTree-$trimmedVersion.zip"
if (Test-Path $zipPath) {
    Remove-Item -Path $zipPath -Force
}

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$mappings = @(
    @{ Source = Join-Path $repoRoot "src\BetterSkillTree.Core";         Prefix = "Mods/UserCode/BetterSkillTree/Core" },
    @{ Source = Join-Path $repoRoot "src\BetterSkillTree.Eco";          Prefix = "Mods/UserCode/BetterSkillTree/Eco" },
    @{ Source = Join-Path $repoRoot "src\BetterSkillTree.Eco.UserCode"; Prefix = "Mods/UserCode/BetterSkillTree/UserCode" }
)

$archivedEntries = New-Object 'System.Collections.Generic.List[string]'

$archive = [System.IO.Compression.ZipFile]::Open($zipPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($map in $mappings) {
        $srcDir = $map.Source
        $files = Get-ChildItem -Path $srcDir -Filter "*.cs" -Recurse |
            Where-Object { $_.FullName -notmatch "\\(bin|obj)\\" } |
            Sort-Object FullName

        foreach ($file in $files) {
            $relative = $file.FullName.Substring($srcDir.Length).TrimStart('\', '/').Replace('\', '/')
            $entryName = "$($map.Prefix)/$relative"
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $archive,
                $file.FullName,
                $entryName,
                [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
            $archivedEntries.Add($entryName)
        }
    }

    $readmePath = Join-Path $repoRoot "README.md"
    if (Test-Path $readmePath) {
        $readmeEntry = "Mods/UserCode/BetterSkillTree/README.md"
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
            $archive,
            $readmePath,
            $readmeEntry,
            [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
        $archivedEntries.Add($readmeEntry)
    }
}
finally {
    $archive.Dispose()
}

$zipInfo = Get-Item -Path $zipPath
$sizeKb = [Math]::Round($zipInfo.Length / 1KB, 2)
$sha256 = (Get-FileHash -Path $zipPath -Algorithm SHA256).Hash

Write-Host ""
Write-Host "Packaged BetterSkillTree archive:" -ForegroundColor Green
Write-Host "  Path   : $zipPath"
Write-Host "  Size   : $sizeKb KB"
Write-Host "  SHA256 : $sha256"
Write-Host "  Entries ($($archivedEntries.Count)):"
foreach ($entry in $archivedEntries) {
    Write-Host "    - $entry"
}
Write-Host ""
Write-Host "Install: extract into the Eco server root folder (or upload directly to mod.io)." -ForegroundColor Cyan
