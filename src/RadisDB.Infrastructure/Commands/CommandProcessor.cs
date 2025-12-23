using Microsoft.Extensions.Logging;
using RadisDB.Core.Interfaces;
using RadisDB.Core.Models;
using RadisDB.Security;
using System.Diagnostics;

namespace RadisDB.Infrastructure.Commands;

public class CommandProcessor : ICommandProcessor
{
    private readonly IDatabaseManager _databaseManager;
    private readonly AuthenticationService _authService;
    private readonly SessionManager _sessionManager;
    private readonly ILogger<CommandProcessor> _logger;

    public CommandProcessor(
        IDatabaseManager databaseManager,
        AuthenticationService authService,
        SessionManager sessionManager,
        ILogger<CommandProcessor> logger)
    {
        _databaseManager = databaseManager;
        _authService = authService;
        _sessionManager = sessionManager;
        _logger = logger;
    }

    public async Task<CommandResult> ExecuteAsync(
        string command,
        string[] arguments,
        int databaseId,
        bool isAuthenticated,
        CancellationToken ct = default)
    {
        try
        {
            command = command.ToUpperInvariant();

            // Authentication check
            if (_authService.RequiresAuthentication && !isAuthenticated && command != "AUTH")
            {
                return CommandResult.Fail("NOAUTH Authentication required");
            }

            // Validate database ID for commands that use it
            if (command != "SELECT" && command != "AUTH" && command != "PING" && 
                !_databaseManager.IsValidDatabaseId(databaseId))
            {
                return CommandResult.Fail($"ERR invalid database ID: {databaseId}");
            }

            var store = command == "FLUSHALL" || command == "SELECT" || command == "AUTH" || command == "PING" || command == "INFO"
                ? null
                : _databaseManager.GetDatabase(databaseId);

            var result = command switch
            {
                // String Operations
                "GET" => await HandleGetAsync(store!, arguments, ct),
                "SET" => await HandleSetAsync(store!, arguments, ct),
                "DEL" => await HandleDelAsync(store!, arguments, ct),
                "EXISTS" => await HandleExistsAsync(store!, arguments, ct),
                "INCR" => await HandleIncrAsync(store!, arguments, ct),
                "DECR" => await HandleDecrAsync(store!, arguments, ct),
                "APPEND" => await HandleAppendAsync(store!, arguments, ct),
                "STRLEN" => await HandleStrLenAsync(store!, arguments, ct),
                "MGET" => await HandleMGetAsync(store!, arguments, ct),
                "MSET" => await HandleMSetAsync(store!, arguments, ct),

                // Expiration
                "EXPIRE" => await HandleExpireAsync(store!, arguments, ct),
                "TTL" => await HandleTtlAsync(store!, arguments, ct),
                "PERSIST" => await HandlePersistAsync(store!, arguments, ct),

                // Database
                "SELECT" => HandleSelect(arguments),
                "DBSIZE" => await HandleDbSizeAsync(store!, ct),
                "FLUSHDB" => await HandleFlushDbAsync(store!, ct),
                "FLUSHALL" => await HandleFlushAllAsync(ct),
                "KEYS" => await HandleKeysAsync(store!, arguments, ct),

                // Security & Utility
                "AUTH" => HandleAuth(arguments),
                "PING" => HandlePing(arguments),
                "INFO" => await HandleInfoAsync(arguments, databaseId, ct),

                _ => CommandResult.Fail($"ERR unknown command '{command}'")
            };

            _logger.LogDebug("Command executed: {Command} on DB {Database}", command, databaseId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing command: {Command}", command);
            return CommandResult.Fail($"ERR {ex.Message}");
        }
    }

    public bool IsValidCommand(string command)
    {
        var supportedCommands = GetSupportedCommands();
        return supportedCommands.Contains(command.ToUpperInvariant());
    }

    public List<string> GetSupportedCommands()
    {
        return new List<string>
        {
            "GET", "SET", "DEL", "EXISTS", "INCR", "DECR", "APPEND", "STRLEN", "MGET", "MSET",
            "EXPIRE", "TTL", "PERSIST",
            "SELECT", "DBSIZE", "FLUSHDB", "FLUSHALL", "KEYS",
            "AUTH", "PING", "INFO"
        };
    }

    // String Operations
    private async Task<CommandResult> HandleGetAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'GET' command");

        var value = await store.GetAsync(args[0], ct);
        return value == null ? CommandResult.Null() : CommandResult.Ok(value);
    }

    private async Task<CommandResult> HandleSetAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length < 2)
            return CommandResult.Fail("ERR wrong number of arguments for 'SET' command");

        var key = args[0];
        var value = args[1];
        TimeSpan? expiration = null;

        // Parse EX or PX options
        for (int i = 2; i < args.Length; i++)
        {
            if (args[i].Equals("EX", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                if (int.TryParse(args[i + 1], out var seconds))
                {
                    expiration = TimeSpan.FromSeconds(seconds);
                    i++;
                }
            }
            else if (args[i].Equals("PX", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                if (int.TryParse(args[i + 1], out var milliseconds))
                {
                    expiration = TimeSpan.FromMilliseconds(milliseconds);
                    i++;
                }
            }
        }

        await store.SetAsync(key, value, expiration, ct);
        return CommandResult.Ok("OK");
    }

    private async Task<CommandResult> HandleDelAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length == 0)
            return CommandResult.Fail("ERR wrong number of arguments for 'DEL' command");

        int deletedCount = 0;
        foreach (var key in args)
        {
            if (await store.DeleteAsync(key, ct))
                deletedCount++;
        }

        return CommandResult.Ok(deletedCount, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandleExistsAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'EXISTS' command");

        var exists = await store.ExistsAsync(args[0], ct);
        return CommandResult.Ok(exists ? 1 : 0, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandleIncrAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'INCR' command");

        try
        {
            var newValue = await store.IncrementAsync(args[0], ct);
            return CommandResult.Ok(newValue, CommandResultType.Integer);
        }
        catch (InvalidOperationException ex)
        {
            return CommandResult.Fail(ex.Message);
        }
    }

    private async Task<CommandResult> HandleDecrAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'DECR' command");

        try
        {
            var newValue = await store.DecrementAsync(args[0], ct);
            return CommandResult.Ok(newValue, CommandResultType.Integer);
        }
        catch (InvalidOperationException ex)
        {
            return CommandResult.Fail(ex.Message);
        }
    }

    private async Task<CommandResult> HandleAppendAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 2)
            return CommandResult.Fail("ERR wrong number of arguments for 'APPEND' command");

        var length = await store.AppendAsync(args[0], args[1], ct);
        return CommandResult.Ok(length, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandleStrLenAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'STRLEN' command");

        var length = await store.StrLenAsync(args[0], ct);
        return CommandResult.Ok(length, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandleMGetAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length == 0)
            return CommandResult.Fail("ERR wrong number of arguments for 'MGET' command");

        var values = await store.MGetAsync(args, ct);
        return CommandResult.Ok(values, CommandResultType.Array);
    }

    private async Task<CommandResult> HandleMSetAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length == 0 || args.Length % 2 != 0)
            return CommandResult.Fail("ERR wrong number of arguments for 'MSET' command");

        var keyValues = new Dictionary<string, string>();
        for (int i = 0; i < args.Length; i += 2)
        {
            keyValues[args[i]] = args[i + 1];
        }

        await store.MSetAsync(keyValues, ct);
        return CommandResult.Ok("OK");
    }

    // Expiration
    private async Task<CommandResult> HandleExpireAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 2)
            return CommandResult.Fail("ERR wrong number of arguments for 'EXPIRE' command");

        if (!int.TryParse(args[1], out var seconds))
            return CommandResult.Fail("ERR value is not an integer or out of range");

        var result = await store.ExpireAsync(args[0], seconds, ct);
        return CommandResult.Ok(result ? 1 : 0, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandleTtlAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'TTL' command");

        var ttl = await store.TtlAsync(args[0], ct);
        return CommandResult.Ok(ttl, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandlePersistAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'PERSIST' command");

        var result = await store.PersistAsync(args[0], ct);
        return CommandResult.Ok(result ? 1 : 0, CommandResultType.Integer);
    }

    // Database
    private CommandResult HandleSelect(string[] args)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'SELECT' command");

        if (!int.TryParse(args[0], out var databaseId))
            return CommandResult.Fail("ERR invalid DB index");

        if (!_databaseManager.IsValidDatabaseId(databaseId))
            return CommandResult.Fail("ERR invalid DB index");

        return CommandResult.Ok("OK", CommandResultType.SimpleString);
    }

    private async Task<CommandResult> HandleDbSizeAsync(IRadisStore store, CancellationToken ct)
    {
        var size = await store.DbSizeAsync(ct);
        return CommandResult.Ok(size, CommandResultType.Integer);
    }

    private async Task<CommandResult> HandleFlushDbAsync(IRadisStore store, CancellationToken ct)
    {
        await store.FlushAsync(ct);
        return CommandResult.Ok("OK");
    }

    private async Task<CommandResult> HandleFlushAllAsync(CancellationToken ct)
    {
        await _databaseManager.FlushAllAsync(ct);
        return CommandResult.Ok("OK");
    }

    private async Task<CommandResult> HandleKeysAsync(IRadisStore store, string[] args, CancellationToken ct)
    {
        var pattern = args.Length > 0 ? args[0] : "*";
        var keys = await store.KeysAsync(pattern, ct);
        return CommandResult.Ok(keys, CommandResultType.Array);
    }

    // Security & Utility
    private CommandResult HandleAuth(string[] args)
    {
        if (args.Length != 1)
            return CommandResult.Fail("ERR wrong number of arguments for 'AUTH' command");

        if (!_authService.RequiresAuthentication)
            return CommandResult.Fail("ERR Client sent AUTH, but no password is set");

        var isValid = _authService.Authenticate(args[0]);
        return isValid ? CommandResult.Ok("OK") : CommandResult.Fail("ERR invalid password");
    }

    private CommandResult HandlePing(string[] args)
    {
        if (args.Length == 0)
            return CommandResult.Ok("PONG");

        return CommandResult.Ok(args[0]);
    }

    private async Task<CommandResult> HandleInfoAsync(string[] args, int currentDb, CancellationToken ct)
    {
        var section = args.Length > 0 ? args[0].ToLowerInvariant() : "all";

        var info = new List<string>();

        if (section == "all" || section == "server")
        {
            info.Add("# Server");
            info.Add("radisdb_version:1.0.0");
            info.Add("os:Windows");
            info.Add($"process_id:{Environment.ProcessId}");
            info.Add($"uptime_in_seconds:{(int)(DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime()).TotalSeconds}");
        }

        if (section == "all" || section == "stats")
        {
            info.Add("");
            info.Add("# Stats");
            var allStats = await _databaseManager.GetAllStatsAsync(ct);
            var totalKeys = allStats.Sum(s => s.KeyCount);
            var totalMemory = allStats.Sum(s => s.EstimatedMemoryUsage);
            info.Add($"total_keys:{totalKeys}");
            info.Add($"used_memory:{totalMemory}");
            info.Add($"used_memory_human:{FormatBytes(totalMemory)}");
        }

        if (section == "all" || section == "clients")
        {
            info.Add("");
            info.Add("# Clients");
            info.Add($"connected_clients:{_sessionManager.GetActiveSessionCount()}");
        }

        if (section == "all" || section == "database")
        {
            info.Add("");
            info.Add("# Database");
            var allStats = await _databaseManager.GetAllStatsAsync(ct);
            for (int i = 0; i < allStats.Count; i++)
            {
                if (allStats[i].KeyCount > 0)
                {
                    info.Add($"db{i}:keys={allStats[i].KeyCount},expires={allStats[i].KeysWithExpiration}");
                }
            }
        }

        return CommandResult.Ok(string.Join("\r\n", info));
    }

    private static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##}{sizes[order]}";
    }
}
