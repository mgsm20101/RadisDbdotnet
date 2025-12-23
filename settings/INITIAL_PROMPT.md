# 🚀 Initial Prompt Template

Use this prompt at the **start of a new chat** after copying the settings package to your new project.

---

## 📋 Basic Prompt (Copy & Paste)

```
I've reviewed the ai_context.md file. I've copied the settings files to a new project and need your help with setup.

Project Information:
- Name: [Your project name]
- Type: [Web API / gRPC / Blazor / Console App]
- Architecture: [Clean Architecture / N-Tier / MVC / etc.]
- Language: C# [Version]
- .NET: [6 / 7 / 8]

Current Structure:
- Solution File: [filename.sln]
- Server/API Project: [project-name.csproj]
- Ports: HTTP=[5000] TCP=[0 or port number]

Required Actions:
1. Review ci.yml settings
2. Verify start_dev.ps1
3. [Any additional settings]

Do you need more information?
```

---

## ⚡ Quick Prompt (Minimal)

```
Copied settings to [ProjectName] project - [Project Type].
Ports: HTTP=[number] TCP=[number or 0].
Review ai_context.md and configure settings.
```

---

## 🎯 Detailed Prompt (Comprehensive)

```
Hello! I've reviewed ai_context.md and ready to start.

📦 New Project Information:
───────────────────────────────
Name: [Project name in English]
Description: [Brief project description]
Type: [Web API / gRPC Service / Blazor App / etc.]
Architecture: [Clean Architecture / Vertical Slices / etc.]

🛠️ Technical Environment:
───────────────────────────────
- .NET Version: [6.0 / 7.0 / 8.0]
- C# Version: [10 / 11 / 12]
- Database: [SQL Server / PostgreSQL / MongoDB / etc.]
- ORM: [EF Core / Dapper / etc.]
- Testing: [xUnit / NUnit / MSTest]

📁 Project Structure:
───────────────────────────────
Solution File: [name.sln]
Server Project: [src/ProjectName.API/ProjectName.API.csproj]
Core Projects: [List of core projects]
Test Projects: [List of test projects]

🌐 Network Settings:
───────────────────────────────
HTTP Port: [5000]
HTTPS Port: [5001]
TCP Port: [0 = disabled / or port number]
gRPC Port: [if applicable]

📋 Required Actions:
───────────────────────────────
1. ✅ Update PROJECT_NAME in .github/workflows/ci.yml
2. ✅ Review start_dev.ps1 settings
3. ✅ Verify stop_dev.ps1 works correctly
4. ✅ Update CONTRIBUTING.md with project info
5. ✅ Review SECURITY.md
6. ✅ Setup CHANGELOG.md for first release
7. [ ] [Any additional actions]

🎯 Goal of This Conversation:
───────────────────────────────
[Describe what you want to achieve: initial setup / fix issue / add feature / etc.]

❓ Questions:
───────────────────────────────
[Any specific questions you need answered]

Do you need additional information before starting?
```

---

## 🔥 Super Quick (One-Liner)

```
Settings copied to [ProjectName] - [Type]. Review ai_context.md and update PROJECT_NAME in ci.yml.
```

---

## 📝 Smart Prompt (Context-Aware)

```
Reviewed ai_context.md for the new project.

Project: [Name] - [Description]
Tech Stack: .NET [8] + [Database] + [Framework]
Architecture: [Architecture Pattern]
Status: Settings copied and ready for setup

Priorities:
1. 🔴 [High priority]
2. 🟡 [Medium priority]
3. 🟢 [Low priority]

Expected Issues:
- [Any issues you expect or want to avoid]

Start with: [First step you want]
```

---

## 🎨 Custom Templates by Project Type

### Web API Project
```
Copied settings to new Web API:
- Name: [ProjectName]
- Endpoints: REST + [Swagger/OpenAPI]
- Auth: [JWT / OAuth / API Key]
- Database: [Type]
- Port: [5000]

Review ai_context.md and configure settings. Start with ci.yml?
```

### Microservices Project
```
Copied settings to Microservice:
- Name: [ServiceName]
- Domain: [Business Domain]
- Communication: [HTTP / gRPC / Message Queue]
- Ports: HTTP=[5000] gRPC=[5001]

Review ai_context.md. Need Docker + Kubernetes configs setup.
```

### Blazor Project
```
Copied settings to Blazor App:
- Name: [ProjectName]
- Type: [Server / WebAssembly / Hybrid]
- API Backend: [Yes/No]
- Port: [5000]

Review ai_context.md and configure development settings.
```

### Console App / Background Service
```
Copied settings to Background Service:
- Name: [ServiceName]
- Type: [Worker Service / Console App]
- Function: [Job Description]
- Execution: [Continuous / Scheduled]

Review ai_context.md. Ports not required. Only need CI/CD setup.
```

---

## 💡 Pro Tips

### When to use each prompt:

| Prompt Type | Use When | Best For |
|------------|----------|----------|
| **Basic** | Standard setup | Most projects |
| **Quick** | Simple project | Quick start |
| **Detailed** | Complex project | Enterprise apps |
| **One-Liner** | Minimal setup | POC/Demo |
| **Smart** | Need guidance | First-time users |
| **Custom** | Specific type | Domain-specific |

### What NOT to include:
- ❌ Sensitive data (passwords, keys, tokens)
- ❌ Personal information
- ❌ Production URLs/IPs
- ❌ Customer/client names

### What TO include:
- ✅ Project structure
- ✅ Tech stack
- ✅ Architecture pattern
- ✅ Development ports
- ✅ Current issues/blockers

---

## 🔄 Follow-up Prompts

After initial setup, use these for ongoing work:

```
# For debugging
"Encountered an issue with [component/feature]. Review ai_context.md for context."

# For new feature
"Want to add [feature]. Review ai_context.md to ensure architecture compatibility."

# For refactoring
"Want to refactor [component]. Review ai_context.md for previous decisions."

# For testing
"Want to write tests for [feature]. Review ai_context.md for quality standards."

# For deployment
"Ready for deployment. Review ai_context.md and verify CI/CD is ready."
```

---

## 📚 Related Files

- `ai_context.md` - Main context file (MUST exist in your project)
- `README.md` - Settings package documentation
- `QUICK_START.md` - 5-minute setup guide
- `GENERALIZATION_NOTES.md` - How files were made generic

---

## ✅ Checklist Before First Prompt

- [ ] Copied all `settings/` files to new project
- [ ] Created/updated `ai_context.md` with project info
- [ ] Reviewed `QUICK_START.md`
- [ ] Know your project name and type
- [ ] Know your ports (HTTP/TCP/gRPC)
- [ ] Identified the main server/API project file
- [ ] Ready to start coding!

---

**Now copy your chosen prompt and start chatting!** 🚀
