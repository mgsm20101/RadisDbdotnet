using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RadisDB.Core.Configuration;
using RadisDB.Core.Interfaces;
using RadisDB.Protocol;
using RadisDB.Security;
using System.Net;
using System.Net.Sockets;

namespace RadisDB.Server;

public class TcpServer : IHostedService, IDisposable
{
    private readonly TcpListener _listener;
    private readonly ICommandProcessor _commandProcessor;
    private readonly SessionManager _sessionManager;
    private readonly ConnectionManager _connectionManager;
    private readonly RadisConfiguration _config;
    private readonly ILogger<TcpServer> _logger;
    private readonly CancellationTokenSource _cts = new();
    private bool _disposed;

    public TcpServer(
        ICommandProcessor commandProcessor,
        SessionManager sessionManager,
        ConnectionManager connectionManager,
        RadisConfiguration config,
        ILogger<TcpServer> logger)
    {
        _commandProcessor = commandProcessor;
        _sessionManager = sessionManager;
        _connectionManager = connectionManager;
        _config = config;
        _logger = logger;
        _listener = new TcpListener(IPAddress.Any, config.Port);
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _listener.Start();
        _logger.LogInformation("TCP Server started on port {Port}", _config.Port);
        
        // Start accepting clients in background
        _ = Task.Run(() => AcceptClientsAsync(_cts.Token), cancellationToken);
        
        return Task.CompletedTask;
    }

    private async Task AcceptClientsAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                _logger.LogDebug("Waiting for client connection...");
                var client = await _listener.AcceptTcpClientAsync(ct);
                var connectionId = Guid.NewGuid().ToString();

                _logger.LogDebug("Client attempting to connect: {ConnectionId}", connectionId);

                if (_connectionManager.TryAddConnection(connectionId, client))
                {
                    _logger.LogInformation("New client connected: {ConnectionId}", connectionId);
                    
                    // Handle client in background
                    _ = Task.Run(() => HandleClientAsync(client, connectionId, ct), ct);
                }
                else
                {
                    _logger.LogWarning("Connection limit reached. Rejecting connection.");
                    client.Close();
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Accept loop cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accepting client connection");
                // Don't break - continue accepting other connections
            }
        }
        
        _logger.LogInformation("Accept loop ended");
    }

    private async Task HandleClientAsync(TcpClient client, string connectionId, CancellationToken ct)
    {
        var session = _sessionManager.CreateSession(connectionId);
        _logger.LogDebug("Created session for {ConnectionId}", connectionId);
        
        try
        {
            using var stream = client.GetStream();
            _logger.LogDebug("Got network stream for {ConnectionId}", connectionId);

            while (!ct.IsCancellationRequested && client.Connected)
            {
                try
                {
                    _logger.LogDebug("Waiting for command from {ConnectionId}", connectionId);
                    
                    // Read command from client
                    var commandArray = await RespParser.ReadCommandAsync(stream, ct);
                    
                    if (commandArray == null || commandArray.Length == 0)
                    {
                        _logger.LogDebug("Received null/empty command from {ConnectionId}, closing", connectionId);
                        break; // Client disconnected
                    }

                    _logger.LogDebug("Received command from {ConnectionId}: {Command}", connectionId, string.Join(" ", commandArray));

                    var command = commandArray[0];
                    var arguments = commandArray.Skip(1).ToArray();

                    // Execute command
                    var result = await _commandProcessor.ExecuteAsync(
                        command,
                        arguments,
                        session.CurrentDatabaseId,
                        session.IsAuthenticated,
                        ct
                    );

                    _logger.LogDebug("Command executed for {ConnectionId}: Success={Success}", connectionId, result.Success);

                    // Handle SELECT command specially
                    if (command.Equals("SELECT", StringComparison.OrdinalIgnoreCase) && result.Success)
                    {
                        if (int.TryParse(arguments[0], out var newDbId))
                        {
                            _sessionManager.UpdateDatabase(connectionId, newDbId);
                        }
                    }

                    // Handle AUTH command specially
                    if (command.Equals("AUTH", StringComparison.OrdinalIgnoreCase) && result.Success)
                    {
                        _sessionManager.Authenticate(connectionId);
                    }

                    // Send response
                    await SendResponseAsync(stream, result, ct);
                    _logger.LogDebug("Response sent to {ConnectionId}", connectionId);
                }
                catch (IOException ioEx)
                {
                    _logger.LogDebug(ioEx, "IO error for {ConnectionId}, client disconnected", connectionId);
                    // Client disconnected
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error handling command for connection {ConnectionId}", connectionId);
                    
                    // Send error response
                    var errorResult = Core.Models.CommandResult.Fail($"ERR {ex.Message}");
                    await SendResponseAsync(stream, errorResult, ct);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error handling client {ConnectionId}", connectionId);
        }
        finally
        {
            _logger.LogInformation("Client disconnected: {ConnectionId}", connectionId);
            _sessionManager.RemoveSession(connectionId);
            _connectionManager.RemoveConnection(connectionId);
            client.Close();
        }
    }

    private async Task SendResponseAsync(NetworkStream stream, Core.Models.CommandResult result, CancellationToken ct)
    {
        string response;

        if (!result.Success)
        {
            response = RespSerializer.SerializeError(result.Error ?? "ERR unknown error");
        }
        else if (result.Value == null)
        {
            response = RespSerializer.SerializeBulkString(null);
        }
        else if (result.Value is string str)
        {
            response = RespSerializer.SerializeSimpleString(str);
        }
        else if (result.Value is int || result.Value is long)
        {
            response = RespSerializer.SerializeInteger(Convert.ToInt64(result.Value));
        }
        else if (result.Value is string[] strArray)
        {
            response = RespSerializer.SerializeArray(strArray.ToList());
        }
        else if (result.Value is List<string> strList)
        {
            response = RespSerializer.SerializeArray(strList);
        }
        else if (result.Value is Dictionary<string, string?> dict)
        {
            response = RespSerializer.SerializeArray(dict.Values.Where(v => v != null).Select(v => v!).ToList());
        }
        else
        {
            response = RespSerializer.SerializeBulkString(result.Value.ToString());
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(response);
        await stream.WriteAsync(bytes, ct);
        await stream.FlushAsync(ct);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping TCP Server");
        _cts.Cancel();
        _listener.Stop();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _cts.Cancel();
            _cts.Dispose();
            _listener.Stop();
            _disposed = true;
        }
    }
}
