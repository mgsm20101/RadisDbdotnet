# .NET Project Development Startup Script
# This script starts backend and optionally frontend in separate windows
#
# Usage:
#   .\start_dev.ps1                    # Build and run
#   .\start_dev.ps1 -NoBuild           # Skip build step
#   .\start_dev.ps1 -NoRestore         # Skip package restore
#   .\start_dev.ps1 -Configuration Release  # Use Release config

param(
    [switch]$NoBuild,
    [switch]$NoRestore,
    [string]$Configuration = "Debug",
    [string]$ServerProject = "",  # Auto-detect if empty
    [int]$TcpPort = 6379,         # Customize for your project
    [int]$HttpPort = 8080         # Customize for your project
)

$ErrorActionPreference = "Stop"

# Detect project name from solution file
$solutionFile = Get-ChildItem -Filter "*.sln" | Select-Object -First 1
if ($solutionFile) {
    $ProjectName = $solutionFile.BaseName
} else {
    $ProjectName = "Development"
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  $ProjectName Development Environment" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan

# Get script directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

# Check if solution exists
if (-not $solutionFile) {
    Write-Host "Error: No .sln file found in current directory!" -ForegroundColor Red
    Write-Host "Please run this script from the solution root directory." -ForegroundColor Yellow
    exit 1
}

# Auto-detect server project if not specified
if ([string]::IsNullOrEmpty($ServerProject)) {
    $serverProjects = Get-ChildItem -Path "src" -Filter "*.Server.csproj" -Recurse -ErrorAction SilentlyContinue
    if (-not $serverProjects) {
        $serverProjects = Get-ChildItem -Path "src" -Filter "*API.csproj" -Recurse -ErrorAction SilentlyContinue
    }
    if (-not $serverProjects) {
        $serverProjects = Get-ChildItem -Path "src" -Filter "*.Web.csproj" -Recurse -ErrorAction SilentlyContinue
    }
    
    if ($serverProjects) {
        $ServerProject = $serverProjects[0].FullName
        Write-Host "Auto-detected server project: $($serverProjects[0].Name)" -ForegroundColor Gray
    } else {
        Write-Host "Error: Could not auto-detect server project!" -ForegroundColor Red
        Write-Host "Please specify -ServerProject parameter with path to your startup project." -ForegroundColor Yellow
        exit 1
    }
}
# Kill any existing processes
Write-Host "`n[3/3] Cleaning up old processes..." -ForegroundColor Green
$processName = [System.IO.Path]::GetFileNameWithoutExtension($ServerProject)
Get-Process -Name $processName -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 1

# Start Backend Server in new window
Write-Host "`nStarting Backend Server..." -ForegroundColor Green
$backendScript = @"
`$host.UI.RawUI.WindowTitle = '$ProjectName Backend Server'
Write-Host '========================================' -ForegroundColor Cyan
Write-Host '  $ProjectName Backend Server' -ForegroundColor Yellow
Write-Host '========================================' -ForegroundColor Cyan
Write-Host ''
Write-Host 'HTTP API: http://localhost:$HttpPort' -ForegroundColor White
Write-Host 'Health Endpoint: http://localhost:$HttpPort/health' -ForegroundColor White
$(if ($TcpPort -ne 0) { "Write-Host 'TCP Server: localhost:$TcpPort' -ForegroundColor White" })
Write-Host ''
Write-Host 'Press Ctrl+C to stop the server' -ForegroundColor Yellow
Write-Host '========================================' -ForegroundColor Cyan
Write-Host ''
Set-Location '$scriptDir'
dotnet run --project '$ServerProject' --no-build --configuration $Configuration --no-launch-profile
"@t-Process -Name "RadisDB.Server" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 1

# Start Backend Server in new window
Write-Host "`nStarting Backend Server..." -ForegroundColor Green
$backendScript = @"
`$host.UI.RawUI.WindowTitle = 'RadisDB Backend Server'
Write-Host '========================================' -ForegroundColor Cyan
Write-Host '  RadisDB Backend Server' -ForegroundColor Yellow
Write-Host '========================================' -ForegroundColor Cyan
Write-Host ''
Write-Host 'TCP Server: localhost:6379' -ForegroundColor White
Write-Host 'HTTP API: http://localhost:8080' -ForegroundColor White
Write-Host 'Health: http://localhost:8080/health' -ForegroundColor White
Write-Host 'Metrics: http://localhost:8080/metrics' -ForegroundColor White
Write-Host ''
Write-Host 'Press Ctrl+C to stop the server' -ForegroundColor Yellow
Write-Host '========================================' -ForegroundColor Cyan
Write-Host ''
Set-Location '$scriptDir'
dotnet run --project src\RadisDB.Server --no-build --configuration $Configuration --no-launch-profile
"@

$backendScriptPath = Join-Path $env:TEMP "$($ProjectName)_backend_start.ps1"
Set-Content -Path $backendScriptPath -Value $backendScript -Encoding UTF8

Start-Process powershell -ArgumentList "-NoExit", "-ExecutionPolicy", "Bypass", "-File", $backendScriptPath

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Development Environment Started!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Backend Server:" -ForegroundColor Yellow
Write-Host "  HTTP: http://localhost:$HttpPort" -ForegroundColor White
$(if ($TcpPort -ne 0) { "Write-Host '  TCP: localhost:$TcpPort' -ForegroundColor White" })
Write-Host ""
Write-Host "Useful Commands:" -ForegroundColor Yellow
Write-Host "  dotnet test               - Run all tests" -ForegroundColor White
Write-Host "  .\stop_dev.ps1            - Stop all servers" -ForegroundColor White
Write-Host ""
Write-Host "To stop all servers, close the PowerShell windows or run:" -ForegroundColor Yellow
Write-Host "  .\stop_dev.ps1" -ForegroundColor White
Write-Host ""
