# Development Scripts

This directory contains PowerShell scripts for managing the development environment.

## Quick Start

```powershell
# Start all services
.\start_dev.ps1

# Stop all services
.\stop_dev.ps1
```

## Scripts Overview

### `start_dev.ps1`
Starts the development environment in separate PowerShell windows.

**Features:**
- Auto-detects project from `.sln` file
- Auto-detects server project (*.Server.csproj, *API.csproj, *.Web.csproj)
- Builds solution before starting (optional)
- Restores NuGet packages (optional)
- Opens backend in dedicated window
- Customizable ports and configuration

**Usage:**
```powershell
# Standard usage (build + restore + run)
.\start_dev.ps1

# Skip build step
.\start_dev.ps1 -NoBuild

# Skip restore step
.\start_dev.ps1 -NoRestore

# Use Release configuration
.\start_dev.ps1 -Configuration Release

# Specify custom ports
.\start_dev.ps1 -TcpPort 6000 -HttpPort 5000

# Specify server project manually
.\start_dev.ps1 -ServerProject "src\MyProject.API\MyProject.API.csproj"

# Combine options
.\start_dev.ps1 -NoBuild -NoRestore -Configuration Release
```

**Parameters:**
- `-NoBuild`: Skip building the solution
- `-NoRestore`: Skip restoring NuGet packages
- `-Configuration`: Build configuration (Debug/Release, default: Debug)
- `-ServerProject`: Path to server project (auto-detected if empty)
- `-TcpPort`: TCP port number (default: 0 = disabled)
- `-HttpPort`: HTTP port number (default: 5000)

### `stop_dev.ps1`
Gracefully stops all development server processes.

**Features:**
- Auto-detects process name from project
- Stops all matching processes
- Verifies successful shutdown
- Handles multiple instances

**Usage:**
```powershell
# Standard usage (auto-detect)
.\stop_dev.ps1

# Specify process name manually
.\stop_dev.ps1 -ProcessName "MyProject.Server"
```

**Parameters:**
- `-ProcessName`: Process name to stop (auto-detected if empty)

## Customization for Your Project

### Modify Default Ports
Edit `start_dev.ps1` and change these lines:
```powershell
[int]$TcpPort = 6000,    # Change to your TCP port (0 to disable)
[int]$HttpPort = 5000    # Change to your HTTP port
```

### Change Project Detection
By default, scripts search for:
1. `*.Server.csproj`
2. `*API.csproj`
3. `*.Web.csproj`

To add more patterns, edit the `$serverProjects` detection logic.

### Add Frontend Support
To launch a frontend alongside backend, add this to `start_dev.ps1`:

```powershell
# Start Frontend in new window
$frontendScript = @"
`$host.UI.RawUI.WindowTitle = '$ProjectName Frontend'
Write-Host 'Starting Frontend...'
Set-Location '$scriptDir'
npm run dev  # or your frontend command
"@

$frontendScriptPath = Join-Path $env:TEMP "$($ProjectName)_frontend_start.ps1"
Set-Content -Path $frontendScriptPath -Value $frontendScript -Encoding UTF8
Start-Process powershell -ArgumentList "-NoExit", "-ExecutionPolicy", "Bypass", "-File", $frontendScriptPath
```

## Troubleshooting

### "Execution policy" error
Run PowerShell as Administrator and execute:
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Processes won't stop
Close PowerShell windows manually or use Task Manager to end processes.

### Auto-detection fails
Manually specify the server project:
```powershell
.\start_dev.ps1 -ServerProject "path\to\your\project.csproj"
```

### Port already in use
Change the ports:
```powershell
.\start_dev.ps1 -TcpPort 5001 -HttpPort 8081
```

## Integration with VS Code

Add these tasks to `.vscode/tasks.json`:

```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "Start Dev Environment",
      "type": "shell",
      "command": ".\\start_dev.ps1",
      "problemMatcher": []
    },
    {
      "label": "Stop Dev Environment",
      "type": "shell",
      "command": ".\\stop_dev.ps1",
      "problemMatcher": []
    }
  ]
}
```

Then use `Ctrl+Shift+P` → `Tasks: Run Task` → Select task.

## Integration with GitHub Actions

These scripts are complementary to CI/CD. For automated testing, see:
- `.github/workflows/ci.yml` - CI/CD pipeline
- `CONTRIBUTING.md` - Contribution guidelines

---

**Note:** These scripts are designed to be portable. Copy them to any .NET project and they will auto-adapt to your project structure.
