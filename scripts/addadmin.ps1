[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$UserId = "76561198059358888",
    [string]$ServerPath = "C:\Program Files (x86)\Steam\steamapps\common\Eco\Eco_Data\Server",
    [switch]$StopServer
)

$ErrorActionPreference = "Stop"

$trimmedUserId = $UserId.Trim()
if ([string]::IsNullOrWhiteSpace($trimmedUserId)) {
    throw "UserId must not be empty."
}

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
        throw "EcoServer is currently running. Stop it first or pass -StopServer so Users.eco is not overwritten on shutdown."
    }
}

$configsDir = Join-Path $ServerPath "Configs"
$usersFile = Join-Path $configsDir "Users.eco"
$usersTemplate = Join-Path $configsDir "Users.eco.template"

if (-not (Test-Path $usersFile)) {
    if (-not (Test-Path $usersTemplate)) {
        throw "Neither '$usersFile' nor '$usersTemplate' was found."
    }

    if ($PSCmdlet.ShouldProcess($usersFile, "Initialize from Users.eco.template")) {
        Copy-Item -Path $usersTemplate -Destination $usersFile -Force
        Write-Host "Initialized '$usersFile' from template." -ForegroundColor Cyan
    }
    else {
        return
    }
}

$rawJson = Get-Content -Path $usersFile -Raw -Encoding UTF8
$config = $rawJson | ConvertFrom-Json

$adminsCollection = $config.UserPermission.Admins.Collection.'System.String'
if ($null -eq $adminsCollection) {
    throw "Unexpected structure in '$usersFile': missing UserPermission.Admins.Collection.'System.String'."
}

$adminList = New-Object 'System.Collections.Generic.List[string]'
if ($null -ne $adminsCollection.'$values') {
    foreach ($entry in $adminsCollection.'$values') {
        $val = [string]$entry
        if (-not [string]::IsNullOrWhiteSpace($val)) {
            $adminList.Add($val)
        }
    }
}

if ($adminList.Contains($trimmedUserId)) {
    Write-Host "User ID '$trimmedUserId' is already an admin in '$usersFile'." -ForegroundColor Green
    return
}

$adminList.Add($trimmedUserId)
[string[]]$updatedAdmins = $adminList.ToArray()
$adminsCollection.'$values' = $updatedAdmins

$serialized = $config | ConvertTo-Json -Depth 20
if ($PSCmdlet.ShouldProcess($usersFile, "Add '$trimmedUserId' to Admins")) {
    $tempFile = "$usersFile.tmp"
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($tempFile, $serialized + [Environment]::NewLine, $utf8NoBom)
    Move-Item -Path $tempFile -Destination $usersFile -Force
    Write-Host "Added user ID '$trimmedUserId' to Admins in '$usersFile'." -ForegroundColor Green
}
