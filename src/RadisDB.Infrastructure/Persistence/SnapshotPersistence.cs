using Microsoft.Extensions.Logging;
using RadisDB.Core.Configuration;
using RadisDB.Core.Interfaces;
using RadisDB.Core.Models;
using System.Text.Json;

namespace RadisDB.Infrastructure.Persistence;

/// <summary>
/// حفظ واسترجاع snapshots للبيانات
/// </summary>
public class SnapshotPersistence : IDisposable
{
    private readonly IDatabaseManager _databaseManager;
    private readonly RadisConfiguration _config;
    private readonly ILogger<SnapshotPersistence> _logger;
    private readonly string _snapshotPath;
    private bool _disposed;

    public SnapshotPersistence(
        IDatabaseManager databaseManager,
        RadisConfiguration config,
        ILogger<SnapshotPersistence> logger)
    {
        _databaseManager = databaseManager;
        _config = config;
        _logger = logger;
        
        // مسار الـ snapshot
        var dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        Directory.CreateDirectory(dataPath);
        _snapshotPath = Path.Combine(dataPath, "radis_snapshot.json");
    }

    /// <summary>
    /// حفظ snapshot لجميع databases
    /// </summary>
    public async Task SaveSnapshotAsync(CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Starting snapshot save to {Path}", _snapshotPath);

            var snapshot = new Snapshot
            {
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0",
                Databases = new List<DatabaseSnapshot>()
            };

            // جمع بيانات كل database
            for (int i = 0; i < _databaseManager.DatabaseCount; i++)
            {
                var db = _databaseManager.GetDatabase(i);
                var stats = await db.GetStatsAsync(ct);

                if (stats.KeyCount == 0)
                    continue; // تخطي databases الفارغة

                var dbSnapshot = new DatabaseSnapshot
                {
                    Id = i,
                    Entries = new Dictionary<string, SnapshotEntry>()
                };

                // جمع كل المفاتيح
                var keys = await db.KeysAsync("*", ct);
                
                foreach (var key in keys)
                {
                    var value = await db.GetAsync(key, ct);
                    if (value == null) continue;

                    var ttl = await db.TtlAsync(key, ct);
                    
                    dbSnapshot.Entries[key] = new SnapshotEntry
                    {
                        Value = value,
                        ExpiresInSeconds = ttl > 0 ? (int)ttl : null
                    };
                }

                if (dbSnapshot.Entries.Count > 0)
                    snapshot.Databases.Add(dbSnapshot);
            }

            // حفظ كـ JSON
            var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_snapshotPath, json, ct);

            _logger.LogInformation(
                "Snapshot saved successfully. Total keys: {KeyCount}, Databases: {DbCount}",
                snapshot.Databases.Sum(d => d.Entries.Count),
                snapshot.Databases.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save snapshot");
            throw;
        }
    }

    /// <summary>
    /// تحميل snapshot من الملف
    /// </summary>
    public async Task<bool> LoadSnapshotAsync(CancellationToken ct = default)
    {
        try
        {
            if (!File.Exists(_snapshotPath))
            {
                _logger.LogInformation("No snapshot file found at {Path}", _snapshotPath);
                return false;
            }

            _logger.LogInformation("Loading snapshot from {Path}", _snapshotPath);

            var json = await File.ReadAllTextAsync(_snapshotPath, ct);
            var snapshot = JsonSerializer.Deserialize<Snapshot>(json);

            if (snapshot == null)
            {
                _logger.LogWarning("Snapshot file is empty or invalid");
                return false;
            }

            _logger.LogInformation(
                "Snapshot loaded. Version: {Version}, Timestamp: {Timestamp}, Databases: {DbCount}",
                snapshot.Version,
                snapshot.Timestamp,
                snapshot.Databases.Count);

            // استرجاع البيانات لكل database
            int totalKeys = 0;
            foreach (var dbSnapshot in snapshot.Databases)
            {
                var db = _databaseManager.GetDatabase(dbSnapshot.Id);

                foreach (var entry in dbSnapshot.Entries)
                {
                    // استخدام SetAsync مع TTL إذا كان موجود
                    TimeSpan? expiration = null;
                    if (entry.Value.ExpiresInSeconds.HasValue && entry.Value.ExpiresInSeconds.Value > 0)
                    {
                        expiration = TimeSpan.FromSeconds(entry.Value.ExpiresInSeconds.Value);
                    }
                    
                    await db.SetAsync(entry.Key, entry.Value.Value, expiration, ct);

                    totalKeys++;
                }
            }

            _logger.LogInformation(
                "Snapshot restored successfully. Total keys restored: {KeyCount}",
                totalKeys);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load snapshot");
            return false;
        }
    }

    /// <summary>
    /// حذف snapshot file
    /// </summary>
    public void DeleteSnapshot()
    {
        try
        {
            if (File.Exists(_snapshotPath))
            {
                File.Delete(_snapshotPath);
                _logger.LogInformation("Snapshot file deleted");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete snapshot");
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}

/// <summary>
/// Snapshot model
/// </summary>
public class Snapshot
{
    public DateTime Timestamp { get; set; }
    public string Version { get; set; } = "1.0.0";
    public List<DatabaseSnapshot> Databases { get; set; } = new();
}

public class DatabaseSnapshot
{
    public int Id { get; set; }
    public Dictionary<string, SnapshotEntry> Entries { get; set; } = new();
}

public class SnapshotEntry
{
    public string Value { get; set; } = string.Empty;
    public int? ExpiresInSeconds { get; set; }
}
