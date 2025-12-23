using System.ComponentModel.DataAnnotations;

namespace RadisDB.Core.Configuration;

/// <summary>
/// إعدادات RadisDB من Environment Variables
/// </summary>
public class RadisConfiguration
{
    public const string SectionName = "Radis";
    
    /// <summary>
    /// منفذ TCP للاتصال (افتراضي: 6379)
    /// </summary>
    [Range(1, 65535)]
    public int Port { get; set; } = 6379;
    
    /// <summary>
    /// منفذ HTTP للـ health checks و metrics (افتراضي: 8080)
    /// </summary>
    [Range(1, 65535)]
    public int HttpPort { get; set; } = 8080;
    
    /// <summary>
    /// الحد الأقصى للذاكرة بالميجابايت (افتراضي: 256 MB)
    /// </summary>
    [Range(1, int.MaxValue)]
    public int MaxMemoryMb { get; set; } = 256;
    
    /// <summary>
    /// كلمة المرور للمصادقة (null = بدون مصادقة)
    /// </summary>
    public string? Password { get; set; }
    
    /// <summary>
    /// عدد قواعد البيانات (افتراضي: 16)
    /// </summary>
    [Range(1, 256)]
    public int DatabaseCount { get; set; } = 16;
    
    /// <summary>
    /// مستوى السجلات (Debug, Information, Warning, Error)
    /// </summary>
    public string LogLevel { get; set; } = "Information";
    
    /// <summary>
    /// تفعيل جمع المقاييس (Metrics)
    /// </summary>
    public bool MetricsEnabled { get; set; } = true;
    
    /// <summary>
    /// فترة حفظ Snapshot بالثواني (0 = معطّل)
    /// </summary>
    [Range(0, int.MaxValue)]
    public int SnapshotIntervalSeconds { get; set; } = 300; // كل 5 دقائق
    
    /// <summary>
    /// تفعيل حفظ البيانات
    /// </summary>
    public bool PersistenceEnabled { get; set; } = true;
    
    /// <summary>
    /// مسار مجلد حفظ البيانات
    /// </summary>
    public string PersistencePath { get; set; } = "/data";
    
    /// <summary>
    /// الحد الأقصى للاتصالات المتزامنة (0 = غير محدود)
    /// </summary>
    [Range(0, int.MaxValue)]
    public int MaxConnections { get; set; } = 10000;
    
    /// <summary>
    /// الحد الأقصى لعدد الأوامر في الثانية لكل اتصال (0 = غير محدود)
    /// </summary>
    [Range(0, int.MaxValue)]
    public int MaxCommandsPerSecond { get; set; } = 0;
    
    /// <summary>
    /// فترة تنظيف المفاتيح المنتهية بالميلي ثانية
    /// </summary>
    [Range(10, 10000)]
    public int ExpirationCleanupIntervalMs { get; set; } = 100;
    
    /// <summary>
    /// التحقق من صحة الإعدادات
    /// </summary>
    public void Validate()
    {
        if (Port == HttpPort)
        {
            throw new InvalidOperationException("TCP Port and HTTP Port cannot be the same");
        }
        
        if (!string.IsNullOrEmpty(Password) && Password.Length < 8)
        {
            throw new InvalidOperationException("Password must be at least 8 characters long");
        }
        
        if (PersistenceEnabled && string.IsNullOrWhiteSpace(PersistencePath))
        {
            throw new InvalidOperationException("PersistencePath is required when PersistenceEnabled is true");
        }
    }
    
    /// <summary>
    /// هل المصادقة مطلوبة؟
    /// </summary>
    public bool RequiresAuthentication => !string.IsNullOrEmpty(Password);
    
    /// <summary>
    /// الحد الأقصى للذاكرة بالبايت
    /// </summary>
    public long MaxMemoryBytes => (long)MaxMemoryMb * 1024 * 1024;
}
