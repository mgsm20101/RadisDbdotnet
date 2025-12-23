using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using RadisDB.Core.Configuration;
using RadisDB.Core.Interfaces;
using RadisDB.Infrastructure.Commands;
using RadisDB.Infrastructure.Storage;
using RadisDB.Infrastructure.Persistence;
using RadisDB.Security;
using RadisDB.Server;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(new JsonFormatter())
    .CreateLogger();

// Auto-recovery loop
int restartCount = 0;
const int MAX_RESTARTS = 5;

while (restartCount < MAX_RESTARTS)
{
    try
    {
        if (restartCount > 0)
        {
            Log.Warning("Restarting server (attempt {Attempt}/{Max})", restartCount, MAX_RESTARTS);
            await Task.Delay(TimeSpan.FromSeconds(2)); // Wait before restart
        }

        Log.Information("Starting RadisDB Server");

        var builder = WebApplication.CreateBuilder(args);

        // Add Serilog
        builder.Host.UseSerilog();

        // Configuration
        var config = new RadisConfiguration();
        builder.Configuration.Bind(config);
        config.Validate();
        builder.Services.AddSingleton(config);

        // Core services
        builder.Services.AddSingleton<IDatabaseManager, DatabaseManager>();
        builder.Services.AddSingleton<ICommandProcessor, CommandProcessor>();
        builder.Services.AddSingleton<AuthenticationService>();
        builder.Services.AddSingleton<SessionManager>();
        builder.Services.AddSingleton<ConnectionManager>();
        builder.Services.AddSingleton<SnapshotPersistence>();

    // TCP Server
    builder.Services.AddHostedService<TcpServer>();

    // Expiration Manager
    builder.Services.AddHostedService<ExpirationManager>();

    // Health checks
    builder.Services.AddHealthChecks()
        .AddCheck("tcp_server", () => 
            Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("TCP Server is running"));

    var app = builder.Build();

    // Load snapshot on startup (restore data)
    var persistence = app.Services.GetRequiredService<SnapshotPersistence>();
    var loaded = await persistence.LoadSnapshotAsync();
    if (loaded)
    {
        Log.Information("Data restored from snapshot");
    }

    // Register shutdown handler (save snapshot before exit)
    var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
    lifetime.ApplicationStopping.Register(() =>
    {
        try
        {
            Log.Information("Server shutting down, saving snapshot...");
            persistence.SaveSnapshotAsync().GetAwaiter().GetResult();
            Log.Information("Snapshot saved successfully");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to save snapshot on shutdown");
        }
    });

    // Health endpoint
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var result = System.Text.Json.JsonSerializer.Serialize(new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    description = e.Value.Description
                })
            });
            await context.Response.WriteAsync(result);
        }
    });

    // Info endpoint
    app.MapGet("/info", (IDatabaseManager dbManager) =>
    {
        var stats = dbManager.GetAllStatsAsync().Result;
        return Results.Ok(new
        {
            version = "1.0.0",
            databases = stats.Select((s, i) => new
            {
                id = i,
                keyCount = s.KeyCount,
                memoryBytes = s.EstimatedMemoryUsage,
                expiringKeys = s.KeysWithExpiration
            })
        });
    });

    // Root endpoint
    app.MapGet("/", () => new
    {
        name = "RadisDB",
        version = "1.0.0",
        description = "In-memory key-value store compatible with Redis protocol",
        endpoints = new
        {
            health = "/health",
            info = "/info",
            tcp = $"localhost:{config.Port}"
        }
    });

    Log.Information("HTTP Server configured on port {Port}", config.HttpPort);
    Log.Information("TCP Server will start on port {Port}", config.Port);
    
    app.Run($"http://*:{config.HttpPort}");
    
    // Normal exit
    restartCount = MAX_RESTARTS; // Exit loop on normal shutdown
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    
    // Save snapshot before restart
    try
    {
        var config = new RadisConfiguration();
        var dbManager = new DatabaseManager(config);
        var persistence = new SnapshotPersistence(
            dbManager, 
            config, 
            new Microsoft.Extensions.Logging.Abstractions.NullLogger<SnapshotPersistence>());
        
        await persistence.SaveSnapshotAsync();
        Log.Information("Emergency snapshot saved before restart");
    }
    catch (Exception saveEx)
    {
        Log.Error(saveEx, "Failed to save emergency snapshot");
    }
    
    restartCount++;
    
    if (restartCount >= MAX_RESTARTS)
    {
        Log.Fatal("Maximum restart attempts reached ({Max}). Server will exit.", MAX_RESTARTS);
        return 1;
    }
}
finally
{
    if (restartCount >= MAX_RESTARTS)
    {
        Log.CloseAndFlush();
    }
}
}

// Too many restarts
Log.Fatal("Server failed to start after {Max} attempts", MAX_RESTARTS);

return 0;
