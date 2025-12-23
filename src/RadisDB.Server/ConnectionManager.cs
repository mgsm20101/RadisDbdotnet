using Microsoft.Extensions.Logging;
using RadisDB.Core.Configuration;
using System.Collections.Concurrent;
using System.Net.Sockets;

namespace RadisDB.Server;

public class ConnectionManager
{
    private readonly ConcurrentDictionary<string, TcpClient> _connections = new();
    private readonly RadisConfiguration _config;
    private readonly ILogger<ConnectionManager> _logger;
    private int _currentConnections;

    public ConnectionManager(RadisConfiguration config, ILogger<ConnectionManager> logger)
    {
        _config = config;
        _logger = logger;
    }

    public bool TryAddConnection(string connectionId, TcpClient client)
    {
        if (_currentConnections >= _config.MaxConnections)
        {
            _logger.LogWarning("Maximum connections ({Max}) reached", _config.MaxConnections);
            return false;
        }

        if (_connections.TryAdd(connectionId, client))
        {
            Interlocked.Increment(ref _currentConnections);
            _logger.LogDebug("Connection added: {ConnectionId}. Total: {Count}", 
                connectionId, _currentConnections);
            return true;
        }

        return false;
    }

    public void RemoveConnection(string connectionId)
    {
        if (_connections.TryRemove(connectionId, out var client))
        {
            try
            {
                client.Close();
            }
            catch
            {
                // Ignore errors during close
            }

            Interlocked.Decrement(ref _currentConnections);
            _logger.LogDebug("Connection removed: {ConnectionId}. Total: {Count}", 
                connectionId, _currentConnections);
        }
    }

    public int GetActiveConnectionsCount() => _currentConnections;

    public TcpClient? GetConnection(string connectionId)
    {
        return _connections.TryGetValue(connectionId, out var client) ? client : null;
    }

    public void DisconnectAll()
    {
        _logger.LogInformation("Disconnecting all {Count} connections", _currentConnections);
        
        foreach (var kvp in _connections)
        {
            try
            {
                kvp.Value.Close();
            }
            catch
            {
                // Ignore errors
            }
        }

        _connections.Clear();
        _currentConnections = 0;
    }
}
