using System.Collections.Concurrent;

namespace RadisDB.Security;

public class SessionManager
{
    private readonly ConcurrentDictionary<string, ClientSession> _sessions = new();

    public ClientSession CreateSession(string connectionId, int databaseId = 0)
    {
        var session = new ClientSession
        {
            ConnectionId = connectionId,
            IsAuthenticated = false,
            CurrentDatabaseId = databaseId,
            CreatedAt = DateTime.UtcNow,
            LastActivityAt = DateTime.UtcNow
        };

        _sessions.TryAdd(connectionId, session);
        return session;
    }

    public void Authenticate(string connectionId)
    {
        if (_sessions.TryGetValue(connectionId, out var session))
        {
            session.IsAuthenticated = true;
            session.LastActivityAt = DateTime.UtcNow;
        }
    }

    public ClientSession? GetSession(string connectionId)
    {
        if (_sessions.TryGetValue(connectionId, out var session))
        {
            session.LastActivityAt = DateTime.UtcNow;
            return session;
        }
        return null;
    }

    public bool UpdateDatabase(string connectionId, int databaseId)
    {
        if (_sessions.TryGetValue(connectionId, out var session))
        {
            session.CurrentDatabaseId = databaseId;
            session.LastActivityAt = DateTime.UtcNow;
            return true;
        }
        return false;
    }

    public void RemoveSession(string connectionId)
    {
        _sessions.TryRemove(connectionId, out _);
    }

    public int GetActiveSessionCount() => _sessions.Count;

    public IEnumerable<ClientSession> GetAllSessions() => _sessions.Values;
}

public class ClientSession
{
    public string ConnectionId { get; set; } = string.Empty;
    public bool IsAuthenticated { get; set; }
    public int CurrentDatabaseId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastActivityAt { get; set; }
}
