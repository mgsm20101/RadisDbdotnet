using RadisDB.Core.Configuration;
using RadisDB.Core.Interfaces;
using RadisDB.Core.Models;

namespace RadisDB.Infrastructure.Storage;

public class DatabaseManager : IDatabaseManager
{
    private readonly IRadisStore[] _databases;

    public DatabaseManager(RadisConfiguration config)
    {
        _databases = new IRadisStore[config.DatabaseCount];
        for (int i = 0; i < config.DatabaseCount; i++)
        {
            _databases[i] = new RadisStore();
        }
    }

    public IRadisStore GetDatabase(int databaseId)
    {
        if (databaseId < 0 || databaseId >= _databases.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(databaseId), 
                $"Database ID must be between 0 and {_databases.Length - 1}");
        }

        return _databases[databaseId];
    }

    public bool IsValidDatabaseId(int databaseId)
    {
        return databaseId >= 0 && databaseId < _databases.Length;
    }

    public async Task FlushAllAsync(CancellationToken ct = default)
    {
        foreach (var db in _databases)
        {
            await db.FlushAsync(ct);
        }
    }

    public async Task<List<DatabaseStats>> GetAllStatsAsync(CancellationToken ct = default)
    {
        var statsTasks = _databases.Select(db => db.GetStatsAsync(ct)).ToArray();
        var results = await Task.WhenAll(statsTasks);
        return results.ToList();
    }

    public async Task<long> GetTotalMemoryUsageAsync(CancellationToken ct = default)
    {
        var stats = await GetAllStatsAsync(ct);
        return stats.Sum(s => s.EstimatedMemoryUsage);
    }

    public int DatabaseCount => _databases.Length;
}
