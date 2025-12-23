using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RadisDB.Core.Configuration;

/// <summary>
/// Extension methods لتسهيل تكوين RadisConfiguration
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    /// إضافة RadisConfiguration من Environment Variables
    /// </summary>
    public static IServiceCollection AddRadisConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // قراءة من Environment Variables أولاً
        var config = new RadisConfiguration
        {
            Port = GetEnvInt("RADIS_PORT", 6379),
            HttpPort = GetEnvInt("RADIS_HTTP_PORT", 8080),
            MaxMemoryMb = GetEnvInt("RADIS_MAX_MEMORY_MB", 256),
            Password = Environment.GetEnvironmentVariable("RADIS_PASSWORD"),
            DatabaseCount = GetEnvInt("RADIS_DATABASE_COUNT", 16),
            LogLevel = Environment.GetEnvironmentVariable("RADIS_LOG_LEVEL") ?? "Information",
            MetricsEnabled = GetEnvBool("RADIS_METRICS_ENABLED", true),
            SnapshotIntervalSeconds = GetEnvInt("RADIS_SNAPSHOT_INTERVAL_SEC", 300),
            PersistenceEnabled = GetEnvBool("RADIS_PERSISTENCE_ENABLED", true),
            PersistencePath = Environment.GetEnvironmentVariable("RADIS_PERSISTENCE_PATH") ?? "/data",
            MaxConnections = GetEnvInt("RADIS_MAX_CONNECTIONS", 10000),
            MaxCommandsPerSecond = GetEnvInt("RADIS_MAX_COMMANDS_PER_SEC", 0),
            ExpirationCleanupIntervalMs = GetEnvInt("RADIS_EXPIRATION_CLEANUP_MS", 100)
        };
        
        // التحقق من صحة الإعدادات
        config.Validate();
        
        // تسجيل كـ Singleton
        services.AddSingleton(config);
        
        return services;
    }
    
    private static int GetEnvInt(string key, int defaultValue)
    {
        var value = Environment.GetEnvironmentVariable(key);
        return int.TryParse(value, out var result) ? result : defaultValue;
    }
    
    private static bool GetEnvBool(string key, bool defaultValue)
    {
        var value = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrEmpty(value))
            return defaultValue;
            
        return value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
               value.Equals("1", StringComparison.OrdinalIgnoreCase) ||
               value.Equals("yes", StringComparison.OrdinalIgnoreCase);
    }
}
