# Quick Start Guide - Using Settings in New Project

## 🚀 5-Minute Setup

### Step 1: Copy Files (Choose One Method)

#### Method A: PowerShell Script (Fastest)
```powershell
# Navigate to your NEW project root
cd C:\path\to\YourNewProject

# Run this one command:
$source = "C:\path\to\settings\folder"
Copy-Item "$source\.github" -Recurse -Destination "." -Force
Copy-Item "$source\*.ps1" -Destination "." -Force
Copy-Item "$source\CONTRIBUTING.md","$source\SECURITY.md","$source\CHANGELOG.md","$source\SCRIPTS_README.md" -Destination "." -Force
```

#### Method B: Manual Copy
1. Copy `settings\.github` folder → Your project root
2. Copy `settings\start_dev.ps1` → Your project root
3. Copy `settings\stop_dev.ps1` → Your project root
4. Copy `settings\*.md` files → Your project root

### Step 2: Customize (2 Minutes)

#### Edit `.github/workflows/ci.yml`
```yaml
# Line 8-10, change:
env:
  PROJECT_NAME: 'YourProjectName'  # ← Change this only
```

#### Edit Documentation (Optional)
Search and replace in all `.md` files:
- Find: `yourusername/yourproject`
- Replace: `your-github-username/your-repo-name`

### Step 3: Test Scripts

```powershell
# Build and start development environment
.\start_dev.ps1

# In another terminal, stop it
.\stop_dev.ps1
```

---

## ✅ Verification Checklist

Run these commands to verify setup:

```powershell
# 1. Check files exist
Test-Path .github\workflows\ci.yml
Test-Path start_dev.ps1
Test-Path CONTRIBUTING.md

# 2. Test dev script (dry run)
.\start_dev.ps1 -WhatIf

# 3. Verify git integration
git status  # Should show new files

# 4. Add to git
git add .github start_dev.ps1 stop_dev.ps1 *.md
git commit -m "chore: add development workflow and templates"
git push
```

---

## 🎯 What You Get Immediately

After this 5-minute setup:

✅ **Start/Stop Scripts**
```powershell
.\start_dev.ps1  # One command to start everything
.\stop_dev.ps1   # One command to stop everything
```

✅ **CI/CD on GitHub**
- Automatic build on every push
- Automatic tests on every PR
- Code quality checks

✅ **Professional Templates**
- Issue templates for bugs/features
- PR template with checklist
- Contribution guidelines

---

## 🔧 Common Customizations

### Change Ports
```powershell
# Edit start_dev.ps1, line ~15-16:
[int]$TcpPort = 5000,    # Your port here
[int]$HttpPort = 3000    # Your port here
```

### Disable Docker Build in CI
```yaml
# In ci.yml, comment out or remove:
# docker-build:
#   ...entire job...
```

### Add More Issue Templates
Copy and customize from `.github/ISSUE_TEMPLATE/bug_report.md`

---

## 📱 Quick Reference Commands

```powershell
# Daily development
.\start_dev.ps1                   # Start working
.\stop_dev.ps1                    # Done for the day

# Custom scenarios
.\start_dev.ps1 -NoBuild          # Skip build, just run
.\start_dev.ps1 -Configuration Release  # Test release build
.\start_dev.ps1 -ServerProject "src\Custom\Custom.csproj"  # Manual project

# Testing
dotnet test                       # Run tests locally
dotnet build                      # Build solution
dotnet format --verify-no-changes # Check formatting
```

---

## 🆘 Troubleshooting (30 Seconds)

### "Cannot find server project"
```powershell
# Solution 1: Ensure your server project matches pattern
# *.Server.csproj, *API.csproj, or *.Web.csproj

# Solution 2: Specify manually
.\start_dev.ps1 -ServerProject "src\YourApp.API\YourApp.API.csproj"
```

### "CI fails on GitHub"
```yaml
# Check ci.yml line 8:
PROJECT_NAME: 'YourProjectName'  # Must match your project
```

### "Port already in use"
```powershell
# Use different ports:
.\start_dev.ps1 -HttpPort 5001
```

---

## 📚 Next Steps

1. **Read Full Documentation**: See [README.md](README.md)
2. **Customize Further**: See [SCRIPTS_README.md](SCRIPTS_README.md)
3. **Understand Workflow**: See [CONTRIBUTING.md](CONTRIBUTING.md)

---

**That's it!** You're ready to start professional development. 🎉

**Time Investment:** 5 minutes setup → ∞ productivity gains
