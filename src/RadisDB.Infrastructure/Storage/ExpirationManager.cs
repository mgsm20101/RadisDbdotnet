using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RadisDB.Core.Configuration;
using RadisDB.Core.Interfaces;

namespace RadisDB.Infrastructure.Storage;

public class ExpirationManager : IHostedService, IDisposable
{
    private readonly IDatabaseManager _databaseManager;
    private readonly RadisConfiguration _config;
    private readonly ILogger<ExpirationManager> _logger;
    private Timer? _cleanupTimer;
    private bool _disposed;

    public ExpirationManager(
        IDatabaseManager databaseManager,
        RadisConfiguration config,
        ILogger<ExpirationManager> logger)
    {
        _databaseManager = databaseManager;
        _config = config;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting Expiration Manager with cleanup interval: {Interval}ms", 
            _config.ExpirationCleanupIntervalMs);

        _cleanupTimer = new Timer(
            CleanupExpiredKeys,
            null,
            TimeSpan.FromMilliseconds(_config.ExpirationCleanupIntervalMs),
            TimeSpan.FromMilliseconds(_config.ExpirationCleanupIntervalMs)
        );

        return Task.CompletedTask;
    }

    private void CleanupExpiredKeys(object? state)
    {
        try
        {
            int totalRemoved = 0;
            int databaseCount = _databaseManager.DatabaseCount;

            for (int i = 0; i < databaseCount; i++)
            {
                var db = _databaseManager.GetDatabase(i);
                if (db is RadisStore store)
                {
                    int removed = store.RemoveExpiredKeys(batchSize: 100);
                    totalRemoved += removed;
                }
            }

            if (totalRemoved > 0)
            {
                _logger.LogDebug("Cleaned up {Count} expired keys across all databases", totalRemoved);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during expired keys cleanup");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping Expiration Manager");
        _cleanupTimer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _cleanupTimer?.Dispose();
            _disposed = true;
        }
    }
}
