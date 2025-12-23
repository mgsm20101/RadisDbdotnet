using RadisDB.Core.Interfaces;
using RadisDB.Core.Models;
using System.Collections.Concurrent;

namespace RadisDB.Infrastructure.Storage;

public class RadisStore : IRadisStore
{
    private readonly ConcurrentDictionary<string, CacheEntry> _store = new();

    public Task<bool> SetAsync(string key, string value, TimeSpan? expiration = null, CancellationToken ct = default)
    {
        var entry = new CacheEntry
        {
            Value = value,
            Type = DataType.String,
            ExpiresAt = expiration.HasValue ? DateTime.UtcNow.Add(expiration.Value) : null,
            CreatedAt = DateTime.UtcNow,
            LastAccessedAt = DateTime.UtcNow
        };

        _store.AddOrUpdate(key, entry, (k, old) => entry);
        return Task.FromResult(true);
    }

    public Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _store.TryRemove(key, out _);
                return Task.FromResult<string?>(null);
            }

            entry.LastAccessedAt = DateTime.UtcNow;
            return Task.FromResult(entry.Value?.ToString());
        }

        return Task.FromResult<string?>(null);
    }

    public Task<bool> DeleteAsync(string key, CancellationToken ct = default)
    {
        var removed = _store.TryRemove(key, out _);
        return Task.FromResult(removed);
    }

    public Task<bool> ExistsAsync(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _store.TryRemove(key, out _);
                return Task.FromResult(false);
            }
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task<long> IncrementAsync(string key, CancellationToken ct = default)
    {
        return IncrementByAsync(key, 1, ct);
    }

    public Task<long> DecrementAsync(string key, CancellationToken ct = default)
    {
        return IncrementByAsync(key, -1, ct);
    }

    private Task<long> IncrementByAsync(string key, long amount, CancellationToken ct = default)
    {
        var newValue = _store.AddOrUpdate(
            key,
            k => new CacheEntry
            {
                Value = amount,
                Type = DataType.String,
                CreatedAt = DateTime.UtcNow,
                LastAccessedAt = DateTime.UtcNow
            },
            (k, old) =>
            {
                if (old.IsExpired)
                {
                    return new CacheEntry
                    {
                        Value = amount,
                        Type = DataType.String,
                        CreatedAt = DateTime.UtcNow,
                        LastAccessedAt = DateTime.UtcNow
                    };
                }

                if (long.TryParse(old.Value?.ToString(), out var current))
                {
                    old.Value = current + amount;
                    old.LastAccessedAt = DateTime.UtcNow;
                    return old;
                }

                throw new InvalidOperationException("ERR value is not an integer or out of range");
            }
        );

        return Task.FromResult((long)(newValue.Value ?? 0));
    }

    public Task<int> AppendAsync(string key, string value, CancellationToken ct = default)
    {
        var entry = _store.AddOrUpdate(
            key,
            k => new CacheEntry
            {
                Value = value,
                Type = DataType.String,
                CreatedAt = DateTime.UtcNow,
                LastAccessedAt = DateTime.UtcNow
            },
            (k, old) =>
            {
                if (old.IsExpired)
                {
                    return new CacheEntry
                    {
                        Value = value,
                        Type = DataType.String,
                        CreatedAt = DateTime.UtcNow,
                        LastAccessedAt = DateTime.UtcNow
                    };
                }

                old.Value = (old.Value?.ToString() ?? "") + value;
                old.LastAccessedAt = DateTime.UtcNow;
                return old;
            }
        );

        return Task.FromResult(entry.Value?.ToString()?.Length ?? 0);
    }

    public Task<int> StrLenAsync(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _store.TryRemove(key, out _);
                return Task.FromResult(0);
            }
            return Task.FromResult(entry.Value?.ToString()?.Length ?? 0);
        }
        return Task.FromResult(0);
    }

    public Task<Dictionary<string, string?>> MGetAsync(string[] keys, CancellationToken ct = default)
    {
        var results = new Dictionary<string, string?>();
        
        foreach (var key in keys)
        {
            if (_store.TryGetValue(key, out var entry))
            {
                if (entry.IsExpired)
                {
                    _store.TryRemove(key, out _);
                    results[key] = null;
                }
                else
                {
                    entry.LastAccessedAt = DateTime.UtcNow;
                    results[key] = entry.Value?.ToString();
                }
            }
            else
            {
                results[key] = null;
            }
        }
        
        return Task.FromResult(results);
    }

    public Task<bool> MSetAsync(Dictionary<string, string> keyValues, CancellationToken ct = default)
    {
        foreach (var kvp in keyValues)
        {
            var entry = new CacheEntry
            {
                Value = kvp.Value,
                Type = DataType.String,
                CreatedAt = DateTime.UtcNow,
                LastAccessedAt = DateTime.UtcNow
            };
            _store.AddOrUpdate(kvp.Key, entry, (k, old) => entry);
        }
        return Task.FromResult(true);
    }

    public Task<bool> ExpireAsync(string key, int seconds, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _store.TryRemove(key, out _);
                return Task.FromResult(false);
            }

            entry.ExpiresAt = DateTime.UtcNow.AddSeconds(seconds);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task<long> TtlAsync(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _store.TryRemove(key, out _);
                return Task.FromResult(-2L); // Key doesn't exist
            }

            if (!entry.ExpiresAt.HasValue)
            {
                return Task.FromResult(-1L); // Key exists but has no expiration
            }

            var ttl = (long)(entry.ExpiresAt.Value - DateTime.UtcNow).TotalSeconds;
            return Task.FromResult(ttl > 0 ? ttl : -2L);
        }

        return Task.FromResult(-2L); // Key doesn't exist
    }

    public Task<bool> PersistAsync(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _store.TryRemove(key, out _);
                return Task.FromResult(false);
            }

            entry.ExpiresAt = null;
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task<List<string>> KeysAsync(string pattern = "*", CancellationToken ct = default)
    {
        // Simple pattern matching (* = all, or exact match)
        var keys = _store.Keys
            .Where(key =>
            {
                if (_store.TryGetValue(key, out var entry) && entry.IsExpired)
                {
                    _store.TryRemove(key, out _);
                    return false;
                }

                if (pattern == "*")
                    return true;

                // Simple pattern support: prefix* or *suffix or exact
                if (pattern.EndsWith("*"))
                    return key.StartsWith(pattern[..^1]);
                if (pattern.StartsWith("*"))
                    return key.EndsWith(pattern[1..]);

                return key == pattern;
            })
            .ToList();

        return Task.FromResult(keys);
    }

    public Task FlushAsync(CancellationToken ct = default)
    {
        _store.Clear();
        return Task.CompletedTask;
    }

    public Task<int> DbSizeAsync(CancellationToken ct = default)
    {
        // Clean expired keys first
        var expiredKeys = _store
            .Where(kvp => kvp.Value.IsExpired)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _store.TryRemove(key, out _);
        }

        return Task.FromResult(_store.Count);
    }

    public Task<DatabaseStats> GetStatsAsync(CancellationToken ct = default)
    {
        // Clean expired keys first
        var expiredKeys = _store
            .Where(kvp => kvp.Value.IsExpired)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _store.TryRemove(key, out _);
        }

        var stats = new DatabaseStats
        {
            KeyCount = _store.Count,
            EstimatedMemoryUsage = EstimateMemoryUsage(),
            KeysWithExpiration = _store.Count(kvp => kvp.Value.ExpiresAt.HasValue)
        };

        return Task.FromResult(stats);
    }

    private long EstimateMemoryUsage()
    {
        long totalBytes = 0;
        foreach (var kvp in _store)
        {
            // Key size
            totalBytes += kvp.Key.Length * 2; // UTF-16 chars

            // Value size
            var valueStr = kvp.Value.Value?.ToString();
            if (valueStr != null)
            {
                totalBytes += valueStr.Length * 2;
            }

            // Overhead: CacheEntry object + DateTime fields
            totalBytes += 100; // Approximate overhead
        }
        return totalBytes;
    }

    public int RemoveExpiredKeys(int batchSize = 100)
    {
        var expiredKeys = _store
            .Where(kvp => kvp.Value.IsExpired)
            .Select(kvp => kvp.Key)
            .Take(batchSize)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _store.TryRemove(key, out _);
        }

        return expiredKeys.Count;
    }
}
