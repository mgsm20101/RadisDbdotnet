namespace RadisDB.Core.Models;

/// <summary>
/// أنواع البيانات المدعومة في RadisDB
/// </summary>
public enum DataType
{
    /// <summary>
    /// نص بسيط (String)
    /// </summary>
    String,
    
    /// <summary>
    /// قائمة مرتبة (List)
    /// </summary>
    List,
    
    /// <summary>
    /// مجموعة غير مرتبة (Set)
    /// </summary>
    Set,
    
    /// <summary>
    /// خريطة من المفاتيح والقيم (Hash)
    /// </summary>
    Hash
}
