# Contributing Guide

Thank you for your interest in contributing to this project! 🎉

## How to Contribute

### 1. Setup Local Environment

```bash
# Clone repository
git clone https://github.com/yourusername/yourproject.git
cd yourproject

# Restore packages
dotnet restore

# Build
dotnet build

# Run tests
dotnet test

# Start development environment
.\start_dev.ps1
```

### 2. Git Workflow

#### Branching Strategy
```
main          - Production-ready code (stable releases)
develop       - Integration branch for features
feature/*     - New features (branch from develop)
bugfix/*      - Bug fixes (branch from develop)
hotfix/*      - Critical fixes for production (branch from main)
release/*     - Release preparation (branch from develop)
```

#### Creating a Branch
```bash
# For new feature
git checkout -b feature/my-new-feature develop

# For bug fix
git checkout -b bugfix/fix-issue-123 develop

# For hotfix (critical production issue)
git checkout -b hotfix/critical-fix main
```

#### Commit Messages
Follow [Conventional Commits](https://www.conventionalcommits.org/):

```
feat: add new sorting algorithm
fix: resolve memory leak in background processor
docs: update architecture documentation
test: add integration tests for API endpoints
refactor: simplify data access layer
perf: optimize database queries
chore: update dependencies to latest versions
ci: update build pipeline configuration
```

### 3. Development Process

#### Before Starting
1. Open an Issue to discuss the proposed change
2. Wait for maintainer approval
3. Review project documentation to understand architecture

#### During Development
1. **Write Tests First** (TDD preferred)
2. **Follow Clean Architecture** principles
3. **Use async/await** for all I/O operations
4. **Add Structured Logging** where appropriate
5. **Document Decisions** in project documentation

#### Code Style
```csharp
// ✅ Good
public async Task<string?> GetAsync(string key, CancellationToken ct = default)
{
    if (string.IsNullOrEmpty(key))
        throw new ArgumentException("Key cannot be empty", nameof(key));

    if (!_store.TryGetValue(key, out var entry))
        return null;

    if (IsExpired(entry))
    {
        await DeleteAsync(key, ct);
        return null;
    }

    return entry.Value as string;
}

// ❌ Bad
public string Get(string key) // Missing async, no cancellation token
{
    var entry = _store[key]; // May throw KeyNotFoundException
    if (entry.ExpiresAt < DateTime.UtcNow) // Direct comparison without helper
        _store.Remove(key);
    return (string)entry.Value; // Unsafe cast
}
```

### 4. Testing Requirements

#### Unit Tests (Required)
```csharp
[Fact]
public async Task MethodName_Should_ExpectedBehavior()
{
    // Arrange
    var sut = new SystemUnderTest();
    
    // Act
    var result = await sut.MethodAsync("input");
    
    // Assert
    Assert.NotNull(result);
    Assert.Equal("expected", result.Property);
}
```

#### Integration Tests (Recommended for APIs)
```csharp
[Fact]
public async Task Api_Should_ReturnExpectedResponse()
{
    // Arrange
    using var client = new HttpClient();
    
    // Act
    var response = await client.GetAsync("http://localhost/api/endpoint");
    
    // Assert
    Assert.True(response.IsSuccessStatusCode);
}
```

### 5. Pull Request Process

#### Before Creating PR
- [ ] All tests passing (`dotnet test`)
- [ ] Code formatted (`dotnet format`)
- [ ] Documentation updated
- [ ] No merge conflicts with `develop`
- [ ] Clear commit messages

#### PR Template
Use the template located in `.github/PULL_REQUEST_TEMPLATE.md`

#### Review Process
1. **Automated Checks**: CI/CD must pass
2. **Code Review**: Code will be reviewed by a maintainer
3. **Testing**: Changes will be tested manually
4. **Documentation**: Ensure documentation is clear
5. **Approval**: After approval, the PR will be merged

### 6. Architecture Guidelines

#### Clean Architecture Layers
```
Core (Domain)
  ↓ depends on nothing
Infrastructure
  ↓ depends on Core
Server/API
  ↓ depends on Core + Infrastructure
```

#### Key Principles
1. **Single Responsibility**: Each class has one responsibility
2. **Dependency Injection**: Use DI for all dependencies
3. **Interface Segregation**: Small, focused interfaces
4. **Immutability**: Prefer immutable objects where possible
5. **Error Handling**: Use exceptions wisely, don't swallow them

### 7. Performance Considerations

#### Do's ✅
- Use `ConcurrentDictionary` for thread safety
- Use `ValueTask` for hot paths
- Avoid boxing/unboxing in critical loops
- Use `Span<T>` and `Memory<T>` for buffer operations
- Benchmark changes with `BenchmarkDotNet`

#### Don'ts ❌
- Don't use `lock` unless necessary
- Don't use `Task.Result` or `.Wait()` (deadlock risk)
- Don't use `string.Split()` in hot paths (use Span)
- Don't allocate large arrays without ArrayPool

### 8. Documentation

#### Code Comments
```csharp
// ❌ Bad: stating the obvious
// Increment counter by 1
counter++;

// ✅ Good: explaining WHY
// Retry count is limited to prevent infinite loops in case of network issues
if (retryCount > MAX_RETRIES)
    throw new MaxRetriesExceededException();
```

#### ai_context.md Updates
When adding a new feature or architectural decision, update the following sections:
- **Architectural Decisions**: If it's a new design decision
- **Supported Commands**: If it's a new Redis command
- **Known Issues**: If it's a known issue
- **Roadmap**: If it affects the future plan

### 9. Common Pitfalls

#### ⚠️ Thread Safety
```csharp
// ❌ Bad: race condition
if (_store.ContainsKey(key))
    _store[key] = value; // Key might be deleted between check and assignment

// ✅ Good: atomic operation
_store.AddOrUpdate(key, value, (k, old) => value);
```

#### ⚠️ Async/Await
```csharp
// ❌ Bad: blocks thread
var result = SomeAsyncMethod().Result;

// ✅ Good: proper async
var result = await SomeAsyncMethod();
```

#### ⚠️ Resource Disposal
```csharp
// ❌ Bad: might leak
var client = new TcpClient();
client.Connect("localhost", 5000);  // Use your project's port
// ... forgot to dispose

// ✅ Good: guaranteed disposal
using var client = new TcpClient();
```

### 10. Getting Help

- **Questions?** Open a [Discussion](https://github.com/yourusername/yourproject/discussions)
- **Bug Report?** Open an [Issue](https://github.com/yourusername/yourproject/issues/new?template=bug_report.md)
- **Feature Request?** Open an [Issue](https://github.com/yourusername/yourproject/issues/new?template=feature_request.md)
- **Security Issue?** See [SECURITY.md](SECURITY.md)

---

## Code of Conduct

We are committed to providing a welcoming and inclusive environment. All contributors must:
- Be respectful and professional
- Accept constructive criticism gracefully
- Focus on what is best for the project
- Show empathy towards other community members

Unacceptable behavior includes harassment, trolling, personal attacks, or any behavior that would be inappropriate in a professional setting.

---

Thank you for contributing! 💙
