namespace RadisDB.Core.Models;

/// <summary>
/// مدخل في قاعدة البيانات يحتوي على البيانات والمعلومات الخاصة به
/// </summary>
public class CacheEntry
{
    /// <summary>
    /// القيمة المخزنة
    /// </summary>
    public object Value { get; set; } = null!;
    
    /// <summary>
    /// نوع البيانات
    /// </summary>
    public DataType Type { get; set; }
    
    /// <summary>
    /// وقت انتهاء الصلاحية (null = لا ينتهي)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
    
    /// <summary>
    /// وقت آخر وصول للقيمة (للـ LRU إذا احتجناه لاحقاً)
    /// </summary>
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// وقت الإنشاء
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// هل المفتاح منتهي الصلاحية؟
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
}
