[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$ServerPath = "C:\Program Files (x86)\Steam\steamapps\common\Eco\Eco_Data\Server",
    [string]$SaveName = "",
    [switch]$AllSaves,
    [switch]$IncludeBackups,
    [switch]$KeepModState,
    [switch]$StopServer,
    [switch]$Force
)

$ErrorActionPreference = "Stop"

function Resolve-SaveName {
    param([string]$ServerRoot, [string]$ExplicitName)

    if (-not [string]::IsNullOrWhiteSpace($ExplicitName)) {
        return $ExplicitName.Trim()
    }

    $storageConfig = Join-Path $ServerRoot "Configs\Storage.eco"
    if (Test-Path $storageConfig) {
        try {
            $parsed = Get-Content -Path $storageConfig -Raw | ConvertFrom-Json
            if (-not [string]::IsNullOrWhiteSpace($parsed.SaveName)) {
                return $parsed.SaveName.Trim()
            }
        }
        catch {
            Write-Warning "Could not parse '$storageConfig'; defaulting SaveName to 'Game'."
        }
    }

    return "Game"
}

if (-not (Test-Path $ServerPath)) {
    throw "Eco server directory not found at '$ServerPath'. Pass -ServerPath to override."
}

$storageDir = Join-Path $ServerPath "Storage"
if (-not (Test-Path $storageDir)) {
    Write-Host "Storage directory '$storageDir' does not exist. Nothing to reset." -ForegroundColor Green
    return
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
        throw "EcoServer is currently running. Stop it first or pass -StopServer to avoid deleting locked SQLite files."
    }
}

$targetFiles = New-Object System.Collections.Generic.List[System.IO.FileInfo]
$seenPaths = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)

function Add-TargetFile {
    param([System.IO.FileInfo]$File)
    if ($null -eq $File) { return }
    if ($File.Name -ieq "steam_autocloud.vdf") { return }
    if ($seenPaths.Add($File.FullName)) {
        $targetFiles.Add($File)
    }
}

$saveExtensions = @(".eco", ".sqlite", ".sqlite-shm", ".sqlite-wal", ".db")

if ($AllSaves) {
    Get-ChildItem -Path $storageDir -File | Where-Object {
        $ext = $_.Extension.ToLowerInvariant()
        ($saveExtensions -contains $ext) -or ($_.Name -match '\.db(\.|$)')
    } | ForEach-Object { Add-TargetFile $_ }

    if ($IncludeBackups) {
        $backupDir = Join-Path $storageDir "Backup"
        if (Test-Path $backupDir) {
            Get-ChildItem -Path $backupDir -File -Recurse | ForEach-Object { Add-TargetFile $_ }
        }
    }
}
else {
    $resolvedSave = Resolve-SaveName -ServerRoot $ServerPath -ExplicitName $SaveName
    Write-Host "Target save name: '$resolvedSave'" -ForegroundColor Cyan

    $savePatterns = @(
        "$resolvedSave.eco",
        "$resolvedSave.sqlite",
        "$resolvedSave.sqlite-shm",
        "$resolvedSave.sqlite-wal",
        "$resolvedSave.db*"
    )

    foreach ($pattern in $savePatterns) {
        Get-ChildItem -Path $storageDir -Filter $pattern -File -ErrorAction SilentlyContinue |
            ForEach-Object { Add-TargetFile $_ }
    }

    if ($IncludeBackups) {
        $backupDir = Join-Path $storageDir "Backup"
        if (Test-Path $backupDir) {
            Get-ChildItem -Path $backupDir -File -Recurse -ErrorAction SilentlyContinue | Where-Object {
                $_.Name -like "$resolvedSave*"
            } | ForEach-Object { Add-TargetFile $_ }
        }
    }
}

if (-not $KeepModState) {
    foreach ($stateName in @("BetterSkillTree_Onboarding.txt", "BetterSkillTree_Onboarding.txt.tmp")) {
        $statePath = Join-Path $storageDir $stateName
        if (Test-Path $statePath) {
            Add-TargetFile (Get-Item -Path $statePath)
        }
    }
}

if ($targetFiles.Count -eq 0) {
    Write-Host "No matching world or mod state files found in '$storageDir'." -ForegroundColor Green
    return
}

Write-Host ""
Write-Host "Files scheduled for deletion ($($targetFiles.Count)):" -ForegroundColor Yellow
foreach ($file in $targetFiles) {
    Write-Host "  - $($file.FullName)"
}

if (-not $Force -and -not $WhatIfPreference) {
    $confirm = Read-Host "Proceed with deleting these files? (y/N)"
    if ($confirm -notin @("y", "Y", "yes", "YES")) {
        Write-Host "World reset cancelled." -ForegroundColor Cyan
        return
    }
}

$deletedCount = 0
foreach ($file in $targetFiles) {
    if ($PSCmdlet.ShouldProcess($file.FullName, "Delete")) {
        Remove-Item -Path $file.FullName -Force
        $deletedCount++
    }
}

if ($deletedCount -gt 0) {
    Write-Host ""
    Write-Host "World reset complete. Deleted $deletedCount file(s)." -ForegroundColor Green
}
