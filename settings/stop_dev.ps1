# .NET Project Development Stop Script
# Gracefully stops all development server processes

param(
    [string]$ProcessName = ""  # Auto-detect if empty
)

$ErrorActionPreference = "Continue"

# Detect project name from solution file
$solutionFile = Get-ChildItem -Filter "*.sln" | Select-Object -First 1
if ($solutionFile) {
    $ProjectName = $solutionFile.BaseName
} else {
    $ProjectName = "Project"
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Stopping $ProjectName Development Environment" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan

# Auto-detect process name if not specified
if ([string]::IsNullOrEmpty($ProcessName)) {
    $serverProjects = Get-ChildItem -Path "src" -Filter "*.Server.csproj" -Recurse -ErrorAction SilentlyContinue
    if (-not $serverProjects) {
        $serverProjects = Get-ChildItem -Path "src" -Filter "*API.csproj" -Recurse -ErrorAction SilentlyContinue
    }
    if (-not $serverProjects) {
        $serverProjects = Get-ChildItem -Path "src" -Filter "*.Web.csproj" -Recurse -ErrorAction SilentlyContinue
    }
    
    if ($serverProjects) {
        $ProcessName = [System.IO.Path]::GetFileNameWithoutExtension($serverProjects[0].Name)
    } else {
        Write-Host "`nWarning: Could not auto-detect process name" -ForegroundColor Yellow
        Write-Host "Searching for all .NET processes..." -ForegroundColor Gray
        $ProcessName = "dotnet"
    }
}

# Find and stop processes
$processes = Get-Process -Name $ProcessName -ErrorAction SilentlyContinue

if ($processes) {
    Write-Host "`nFound $($processes.Count) $ProcessName process(es)" -ForegroundColor Yellow
    
    foreach ($proc in $processes) {
        Write-Host "  Stopping process $($proc.Id) - $($proc.ProcessName)..." -ForegroundColor Gray
        try {
            $proc | Stop-Process -Force
            Write-Host "    Stopped" -ForegroundColor Green
        }
        catch {
            Write-Host "    Failed: $_" -ForegroundColor Red
        }
    }
    
    Start-Sleep -Seconds 2
    
    # Verify all stopped
    $remaining = Get-Process -Name $ProcessName -ErrorAction SilentlyContinue
    if ($remaining) {
        Write-Host "`nWarning: Some processes still running!" -ForegroundColor Red
        Write-Host "You may need to close PowerShell windows manually." -ForegroundColor Yellow
    } else {
        Write-Host "`nAll $ProjectName processes stopped successfully!" -ForegroundColor Green
    }
} else {
    Write-Host "`nNo $ProcessName processes found" -ForegroundColor Yellow
}

Write-Host "========================================" -ForegroundColor Cyan
