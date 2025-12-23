using RadisDB.Core.Models;

namespace RadisDB.Core.Interfaces;

/// <summary>
/// واجهة التخزين الأساسية لقاعدة البيانات
/// </summary>
public interface IRadisStore
{
    #region String Operations
    
    /// <summary>
    /// تخزين قيمة نصية
    /// </summary>
    Task<bool> SetAsync(string key, string value, TimeSpan? expiration = null, CancellationToken ct = default);
    
    /// <summary>
    /// استرجاع قيمة نصية
    /// </summary>
    Task<string?> GetAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// حذف مفتاح
    /// </summary>
    Task<bool> DeleteAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// التحقق من وجود مفتاح
    /// </summary>
    Task<bool> ExistsAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// زيادة قيمة رقمية
    /// </summary>
    Task<long> IncrementAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// تقليل قيمة رقمية
    /// </summary>
    Task<long> DecrementAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// إضافة نص لنهاية القيمة
    /// </summary>
    Task<int> AppendAsync(string key, string value, CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على طول النص
    /// </summary>
    Task<int> StrLenAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على عدة قيم دفعة واحدة
    /// </summary>
    Task<Dictionary<string, string?>> MGetAsync(string[] keys, CancellationToken ct = default);
    
    /// <summary>
    /// تخزين عدة قيم دفعة واحدة
    /// </summary>
    Task<bool> MSetAsync(Dictionary<string, string> keyValues, CancellationToken ct = default);
    
    #endregion
    
    #region Expiration Operations
    
    /// <summary>
    /// تعيين وقت انتهاء للمفتاح (بالثواني)
    /// </summary>
    Task<bool> ExpireAsync(string key, int seconds, CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على الوقت المتبقي للمفتاح (بالثواني، -1 = لا ينتهي، -2 = غير موجود)
    /// </summary>
    Task<long> TtlAsync(string key, CancellationToken ct = default);
    
    /// <summary>
    /// إزالة وقت الانتهاء من المفتاح
    /// </summary>
    Task<bool> PersistAsync(string key, CancellationToken ct = default);
    
    #endregion
    
    #region Database Operations
    
    /// <summary>
    /// البحث عن مفاتيح بنمط معين (KEYS pattern)
    /// </summary>
    Task<List<string>> KeysAsync(string pattern, CancellationToken ct = default);
    
    /// <summary>
    /// حذف جميع المفاتيح في قاعدة البيانات
    /// </summary>
    Task FlushAsync(CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على عدد المفاتيح
    /// </summary>
    Task<int> DbSizeAsync(CancellationToken ct = default);
    
    /// <summary>
    /// الحصول على إحصائيات قاعدة البيانات
    /// </summary>
    Task<DatabaseStats> GetStatsAsync(CancellationToken ct = default);
    
    #endregion
}
