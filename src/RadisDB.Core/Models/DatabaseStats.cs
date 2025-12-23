namespace RadisDB.Core.Models;

/// <summary>
/// إحصائيات قاعدة بيانات واحدة
/// </summary>
public class DatabaseStats
{
    /// <summary>
    /// رقم قاعدة البيانات
    /// </summary>
    public int DatabaseId { get; set; }
    
    /// <summary>
    /// عدد المفاتيح
    /// </summary>
    public int KeyCount { get; set; }
    
    /// <summary>
    /// عدد المفاتيح التي لها expiration
    /// </summary>
    public int KeysWithExpiration { get; set; }
    
    /// <summary>
    /// الذاكرة المستخدمة التقريبية (بالبايت)
    /// </summary>
    public long EstimatedMemoryUsage { get; set; }
}
