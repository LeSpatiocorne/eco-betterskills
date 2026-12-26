param(
    [string]$ServerPath = "C:\Program Files (x86)\Steam\steamapps\common\Eco\Eco_Data\Server",
    [switch]$SkipTests,
    [switch]$Clean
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

$repoRoot = Split-Path -Parent $PSScriptRoot
$slnPath = Join-Path $repoRoot "BetterSkillTree.sln"
$dotnet = Resolve-DotNet10

if (-not $SkipTests) {
    Write-Host "Running unit tests with $dotnet..." -ForegroundColor Cyan
    & $dotnet test $slnPath --configuration Release --verbosity normal
    if ($LASTEXITCODE -ne 0) {
        throw "Unit tests failed with exit code $LASTEXITCODE."
    }
}

if (-not (Test-Path $ServerPath)) {
    throw "Eco server directory not found at '$ServerPath'. Pass -ServerPath to override."
}

$userCodeRoot = Join-Path $ServerPath "Mods\UserCode\BetterSkillTree"
if ($Clean -and (Test-Path $userCodeRoot)) {
    Write-Host "Cleaning existing deployment at $userCodeRoot..." -ForegroundColor Yellow
    Remove-Item -Path $userCodeRoot -Recurse -Force
}

$mappings = @(
    @{ Source = Join-Path $repoRoot "src\BetterSkillTree.Core";         Target = Join-Path $userCodeRoot "Core" },
    @{ Source = Join-Path $repoRoot "src\BetterSkillTree.Eco";          Target = Join-Path $userCodeRoot "Eco" },
    @{ Source = Join-Path $repoRoot "src\BetterSkillTree.Eco.UserCode"; Target = Join-Path $userCodeRoot "UserCode" }
)

$deployedFiles = @()
foreach ($map in $mappings) {
    $srcDir = $map.Source
    $dstDir = $map.Target

    $files = Get-ChildItem -Path $srcDir -Filter "*.cs" -Recurse |
        Where-Object { $_.FullName -notmatch "\\(bin|obj)\\" }

    foreach ($file in $files) {
        $relative = $file.FullName.Substring($srcDir.Length).TrimStart('\', '/')
        $destFile = Join-Path $dstDir $relative
        $destParent = Split-Path -Parent $destFile
        if (-not (Test-Path $destParent)) {
            New-Item -ItemType Directory -Path $destParent -Force | Out-Null
        }
        Copy-Item -Path $file.FullName -Destination $destFile -Force
        $deployedFiles += $destFile
    }
}

Write-Host ""
Write-Host "Deployed $($deployedFiles.Count) C# source file(s) to:" -ForegroundColor Green
Write-Host "  $userCodeRoot"
foreach ($f in $deployedFiles) {
    Write-Host "  - $($f.Substring($userCodeRoot.Length).TrimStart('\'))"
}
Write-Host ""
Write-Host "Next: launch EcoServer.exe (or start a local game/server) to compile and test BetterSkillTree." -ForegroundColor Cyan
