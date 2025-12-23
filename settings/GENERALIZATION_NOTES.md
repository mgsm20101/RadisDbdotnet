# 🔄 Generalization Changes

This document describes the changes made to ensure all files are generic and portable to any .NET project.

## 🎯 Key Changes

### 1. Removed Project-Specific References
- ❌ **Before**: `PROJECT_NAME: 'RadisDB'`
- ✅ **After**: `PROJECT_NAME: 'YourProjectName'`

### 2. Updated Default Ports
Changed from Redis-specific ports to ASP.NET Core standards:

| Setting | Old Value | New Value | Reason |
|---------|-----------|-----------|--------|
| `TcpPort` | 6379 | 0 (disabled) | Not all projects need TCP server |
| `HttpPort` | 8080 | 5000 | ASP.NET Core default port |

### 3. Generalized File Paths
All example paths changed from:
- ❌ `C:\path\to\RadisDB\settings`
- ✅ `C:\path\to\settings\folder`

### 4. Auto-Detection Features
Scripts automatically detect:
- ✅ Project name from `*.sln` file
- ✅ Server project from naming patterns (`*.Server.csproj`, `*API.csproj`, `*.Web.csproj`)
- ✅ Process name for graceful shutdown

## 📋 Files Modified

### Core Scripts
1. **start_dev.ps1**
   - Changed default ports to generic values
   - TcpPort=0 (disabled by default, can be enabled)
   - HttpPort=5000 (ASP.NET Core standard)

2. **.github/workflows/ci.yml**
   - PROJECT_NAME changed to 'YourProjectName'
   - All references to RadisDB removed

### Documentation Files
3. **README.md**
   - Updated all path examples
   - Removed project-specific instructions
   - Generalized port customization examples

4. **QUICK_START.md**
   - Changed installation paths to generic examples
   - Removed RadisDB-specific quick start steps

5. **FILE_LIST.md**
   - Updated all copy commands with generic paths
   - Changed source references

6. **SCRIPTS_README.md**
   - Updated parameter defaults documentation
   - Changed port examples to generic values
   - Updated customization examples

7. **CONTRIBUTING.md**
   - Changed test examples from port 6379 to 5000
   - Generalized code examples

## ✨ What Makes These Files Generic?

### Auto-Detection
```powershell
# Project name from solution file
$solutionFile = Get-ChildItem -Filter "*.sln" | Select-Object -First 1
$ProjectName = $solutionFile.BaseName

# Server project from common patterns
$serverProjects = Get-ChildItem -Filter "*.Server.csproj" -Recurse
if (-not $serverProjects) {
    $serverProjects = Get-ChildItem -Filter "*API.csproj" -Recurse
}
if (-not $serverProjects) {
    $serverProjects = Get-ChildItem -Filter "*.Web.csproj" -Recurse
}
```

### Configurable Defaults
```powershell
param(
    [int]$TcpPort = 0,      # 0 = disabled, perfect for HTTP-only APIs
    [int]$HttpPort = 5000   # Standard ASP.NET Core port
)
```

### Single Customization Point
The **only** required change for new projects:
```yaml
# In .github/workflows/ci.yml
env:
  PROJECT_NAME: 'YourActualProjectName'  # ← Only this line
```

## 🎨 Usage Examples

### For HTTP-Only API (Most Common)
```powershell
# No changes needed! Defaults work:
.\start_dev.ps1  # Uses HttpPort=5000, TcpPort=0
```

### For TCP + HTTP Server
```powershell
# Enable TCP with custom port:
.\start_dev.ps1 -TcpPort 6000 -HttpPort 5000
```

### For gRPC or Custom Protocols
```powershell
# Any port combination:
.\start_dev.ps1 -TcpPort 50051 -HttpPort 5000
```

## 🔍 Verification

Run these commands to verify no project-specific references remain:

```powershell
# Check for RadisDB references
Get-ChildItem settings -Recurse -File | Select-String "RadisDB" -List

# Check for hardcoded ports
Get-ChildItem settings -Recurse -File | Select-String "6379|6380" -List

# Should return no results ✅
```

## 📦 Distribution Ready

These files are now ready for:
- ✅ Any .NET 6+ project
- ✅ Any ASP.NET Core web API
- ✅ Any microservice architecture
- ✅ Any Clean Architecture project
- ✅ Any CQRS implementation
- ✅ Projects with or without TCP servers
- ✅ Single or multi-project solutions

## 🚀 Quick Install for New Project

```powershell
# 1. Copy all settings
Copy-Item "C:\path\to\settings\*" -Destination "." -Recurse -Force

# 2. Edit ONE line in .github/workflows/ci.yml
#    PROJECT_NAME: 'YourProjectName'

# 3. Done! Scripts auto-detect everything else.
```

## 🤝 Contributing

If you find any remaining project-specific references:
1. Search for the specific term
2. Replace with generic equivalent
3. Test in a new project
4. Submit your improvements

---

**Last Updated**: December 2025  
**Compatibility**: .NET 6.0+, PowerShell 5.1+
