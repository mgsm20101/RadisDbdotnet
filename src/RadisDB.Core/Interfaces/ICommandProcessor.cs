using RadisDB.Core.Models;

namespace RadisDB.Core.Interfaces;

/// <summary>
/// معالج الأوامر الواردة
/// </summary>
public interface ICommandProcessor
{
    /// <summary>
    /// تنفيذ أمر
    /// </summary>
    /// <param name="command">اسم الأمر</param>
    /// <param name="arguments">المعاملات</param>
    /// <param name="databaseId">رقم قاعدة البيانات الحالية</param>
    /// <param name="isAuthenticated">هل المستخدم مصادق؟</param>
    /// <param name="ct">رمز الإلغاء</param>
    Task<CommandResult> ExecuteAsync(
        string command, 
        string[] arguments, 
        int databaseId,
        bool isAuthenticated,
        CancellationToken ct = default);
    
    /// <summary>
    /// التحقق من أن الأمر موجود
    /// </summary>
    bool IsValidCommand(string command);
    
    /// <summary>
    /// الحصول على قائمة الأوامر المدعومة
    /// </summary>
    List<string> GetSupportedCommands();
}
