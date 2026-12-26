[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$ServerPath = "C:\Program Files (x86)\Steam\steamapps\common\Eco\Eco_Data\Server",
    [switch]$KeepState,
    [switch]$StopServer
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $ServerPath)) {
    throw "Eco server directory not found at '$ServerPath'. Pass -ServerPath to override."
}

$resolvedServerPath = (Resolve-Path $ServerPath).Path.TrimEnd('\')
$runningServer = Get-Process -Name "EcoServer" -ErrorAction SilentlyContinue | Where-Object {
    $_.Path -and $_.Path.StartsWith($resolvedServerPath, [System.StringComparison]::OrdinalIgnoreCase)
}
if ($null -ne $runningServer) {
    if ($StopServer) {
        if ($PSCmdlet.ShouldProcess("EcoServer", "Stop running server process")) {
            Write-Host "Stopping running EcoServer process..." -ForegroundColor Yellow
            $runningServer | Stop-Process -Force
            $runningServer | Wait-Process -Timeout 15 -ErrorAction SilentlyContinue
        }
    }
    else {
        throw "EcoServer is currently running. Stop it first or pass -StopServer."
    }
}

$targets = @()

$modDir = Join-Path $ServerPath "Mods\UserCode\BetterSkillTree"
if (Test-Path $modDir) {
    $targets += $modDir
}

if (-not $KeepState) {
    $stateFiles = @(
        (Join-Path $ServerPath "Storage\BetterSkillTree_Onboarding.txt"),
        (Join-Path $ServerPath "Storage\BetterSkillTree_Onboarding.txt.tmp")
    )
    foreach ($sf in $stateFiles) {
        if (Test-Path $sf) {
            $targets += $sf
        }
    }
}

if ($targets.Count -eq 0) {
    Write-Host "Nothing to clean. BetterSkillTree is not present in '$ServerPath'." -ForegroundColor Green
    return
}

$removed = @()
foreach ($target in $targets) {
    if ($PSCmdlet.ShouldProcess($target, "Remove")) {
        Remove-Item -Path $target -Recurse -Force
        $removed += $target
    }
}

if ($removed.Count -gt 0) {
    Write-Host "Cleaned $($removed.Count) BetterSkillTree path(s) from '$ServerPath':" -ForegroundColor Green
    foreach ($item in $removed) {
        Write-Host "  - $item"
    }
}
