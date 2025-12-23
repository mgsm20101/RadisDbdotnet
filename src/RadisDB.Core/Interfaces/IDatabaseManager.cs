using RadisDB.Core.Models;

namespace RadisDB.Core.Interfaces;

/// <summary>
/// مدير قواعد البيانات المتعددة (16 database)
/// </summary>
public interface IDatabaseManager
{
    /// <summary>
    /// الحصول على قاعدة بيانات محددة
    /// </summary>
    IRadisStore GetDatabase(int databaseId);
    
    /// <summary>
    /// التحقق من صحة رقم قاعدة البيانات
    /// </summary>
    bool IsValidDatabaseId(int databaseId);
    
    /// <summary>
    /// حذف جميع المفاتيح في جميع قواعد البيانات
    /// </summary>
    Task FlushAllAsync(CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على إحصائيات جميع قواعد البيانات
    /// </summary>
    Task<List<DatabaseStats>> GetAllStatsAsync(CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على الذاكرة المستخدمة الكلية
    /// </summary>
    Task<long> GetTotalMemoryUsageAsync(CancellationToken ct = default);
    
    /// <summary>
    /// عدد قواعد البيانات المتاحة
    /// </summary>
    int DatabaseCount { get; }
}
