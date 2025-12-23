# Reusable .NET Project Settings

This folder contains portable configuration files, scripts, and templates that can be copied to any .NET project.

---

## 📁 Contents

### 1. GitHub Workflows & Templates (`.github/`)

```
.github/
├── workflows/
│   └── ci.yml                    # CI/CD pipeline (build, test, Docker)
├── PULL_REQUEST_TEMPLATE.md      # PR template
└── ISSUE_TEMPLATE/
    ├── bug_report.md             # Bug report template
    └── feature_request.md        # Feature request template
```

**What it does:**
- Automated CI/CD on push/PR to main/develop branches
- Standardized issue tracking and PR process
- Code quality checks (tests, formatting)

### 2. Development Scripts

```
start_dev.ps1                     # Smart dev environment launcher
stop_dev.ps1                      # Graceful shutdown script
```

**Features:**
- Auto-detects project name from `.sln` file
- Auto-detects server project (*.Server, *API, *.Web)
- Single PowerShell window (no terminal spam)
- Customizable ports and configuration
- Works with ANY .NET project

### 3. Documentation Templates

```
CONTRIBUTING.md                   # Contribution guidelines
SECURITY.md                       # Security policy
CHANGELOG.md                      # Version history template
SCRIPTS_README.md                 # Scripts documentation
```

**Why these matter:**
- Professional project appearance
- Clear guidelines for contributors
- Security vulnerability reporting process
- Standardized release notes

### 4. Git Configuration

```
gitignore_additions.txt           # Patterns to add to .gitignore
```

---

## 🚀 How to Use

### Quick Start (Copy Everything)

```powershell
# From your new project root directory:
$settingsPath = "C:\path\to\settings\folder"

# Copy GitHub files
Copy-Item "$settingsPath\.github" -Recurse -Destination ".github" -Force

# Copy scripts
Copy-Item "$settingsPath\start_dev.ps1" -Destination "." -Force
Copy-Item "$settingsPath\stop_dev.ps1" -Destination "." -Force

# Copy documentation
Copy-Item "$settingsPath\CONTRIBUTING.md" -Destination "." -Force
Copy-Item "$settingsPath\SECURITY.md" -Destination "." -Force
Copy-Item "$settingsPath\CHANGELOG.md" -Destination "." -Force
Copy-Item "$settingsPath\SCRIPTS_README.md" -Destination "." -Force
```

### Selective Copy (Pick What You Need)

```powershell
# Only CI/CD
Copy-Item "$settingsPath\.github\workflows" -Recurse -Destination ".github\workflows" -Force

# Only dev scripts
Copy-Item "$settingsPath\start_dev.ps1", "$settingsPath\stop_dev.ps1" -Destination "." -Force

# Only templates
Copy-Item "$settingsPath\.github\ISSUE_TEMPLATE" -Recurse -Destination ".github\ISSUE_TEMPLATE" -Force
Copy-Item "$settingsPath\.github\PULL_REQUEST_TEMPLATE.md" -Destination ".github\" -Force
```

---

## ⚙️ Customization Required

After copying files, make these changes:

### 1. Update `ci.yml`
```yaml
env:
  PROJECT_NAME: 'YourProjectName'  # Change to your actual project name
  DOTNET_VERSION: '8.0.x'          # Change if using different .NET version
```

### 2. Update `start_dev.ps1` (Optional)
```powershell
# Only if your ports are different from defaults:
[int]$TcpPort = 5000,    # Change if needed
[int]$HttpPort = 3000    # Change if needed
```

### 3. Update Documentation URLs
Search and replace in all `.md` files:
- `https://github.com/yourusername/yourproject` → Your actual repo URL
- `security@yourproject.com` → Your actual security contact

### 4. Update `.gitignore`
Add patterns from `gitignore_additions.txt` to your project's `.gitignore`

---

## 📋 Checklist After Copying

- [ ] Copied necessary files to new project
- [ ] Updated `PROJECT_NAME` in `ci.yml`
- [ ] Updated repository URLs in documentation
- [ ] Updated security contact email
- [ ] Added `.gitignore` patterns
- [ ] Tested `start_dev.ps1` in new project
- [ ] Verified GitHub Actions workflow syntax
- [ ] Committed changes to git

---

## 🎯 What Works Out of the Box

These features require **zero customization**:

✅ **Development Scripts**
- Auto-detect project name from `.sln`
- Auto-detect server project
- Auto-detect process name for stopping

✅ **CI/CD Pipeline**
- Build and test execution
- Code formatting checks
- Test result publishing

✅ **Templates**
- Issue templates (bug/feature)
- PR template with checklist

---

## 📦 Folder Structure After Copy

Your new project will look like:

```
YourProject/
├── .github/
│   ├── workflows/
│   │   └── ci.yml
│   ├── PULL_REQUEST_TEMPLATE.md
│   └── ISSUE_TEMPLATE/
│       ├── bug_report.md
│       └── feature_request.md
├── src/
│   └── YourProject.Server/  # Or *.API, *.Web
├── tests/
├── start_dev.ps1
├── stop_dev.ps1
├── CONTRIBUTING.md
├── SECURITY.md
├── CHANGELOG.md
├── SCRIPTS_README.md
├── README.md
└── .gitignore
```

---

## 🧪 Testing After Setup

```powershell
# 1. Test dev scripts
.\start_dev.ps1
# Should open one window with your server

# 2. Stop servers
.\stop_dev.ps1
# Should gracefully stop all processes

# 3. Test CI locally (optional)
# Install act: https://github.com/nektos/act
act -j build-and-test

# 4. Create test branch and PR
git checkout -b test/setup-verification
git add .
git commit -m "test: verify project setup"
git push origin test/setup-verification
# Create PR on GitHub - templates should auto-fill
```

---

## 🆘 Troubleshooting

### Scripts don't find server project
```powershell
# Manually specify:
.\start_dev.ps1 -ServerProject "src\YourProject.API\YourProject.API.csproj"
```

### CI fails on GitHub
- Check `PROJECT_NAME` matches your project
- Ensure `.NET version` matches your project
- Verify all test projects build successfully

### Port conflicts
```powershell
# Use different ports:
.\start_dev.ps1 -HttpPort 5001 -TcpPort 5002
```

---

## 📚 Additional Resources

- [IMPROVEMENTS_SUMMARY.md](../IMPROVEMENTS_SUMMARY.md) - Detailed explanation of all improvements
- [SCRIPTS_README.md](./SCRIPTS_README.md) - Comprehensive scripts documentation
- [CONTRIBUTING.md](./CONTRIBUTING.md) - Contribution guidelines

---

## 📝 Version

These settings are based on:
- **.NET:** 8.0
- **PowerShell:** 5.1+
- **GitHub Actions:** Latest

Compatible with:
- ✅ ASP.NET Core (Web APIs, Blazor, MVC)
- ✅ Console Applications
- ✅ Worker Services
- ✅ Class Libraries
- ✅ Microservices

---

## 💡 Tips

1. **Start Small**: Copy only what you need first
2. **Test Scripts**: Run `start_dev.ps1` before committing
3. **Customize CI**: Add project-specific build steps if needed
4. **Keep Updated**: Periodically sync improvements from original project
5. **Share Knowledge**: Document project-specific customizations in your README

---

## 🤝 Contributing Back

Found improvements? Created useful customizations?

1. Test thoroughly in your environment
2. Share your enhancements with the community
3. Help others benefit from your work!

---

**Ready to use!** Copy these files and boost your project's professionalism instantly. 🚀
