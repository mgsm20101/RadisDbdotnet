namespace RadisDB.Core.Models;

/// <summary>
/// نتيجة تنفيذ أمر
/// </summary>
public class CommandResult
{
    /// <summary>
    /// هل نجح الأمر؟
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// القيمة المرجعة (إن وجدت)
    /// </summary>
    public object? Value { get; set; }
    
    /// <summary>
    /// رسالة الخطأ (إن وجدت)
    /// </summary>
    public string? Error { get; set; }
    
    /// <summary>
    /// نوع النتيجة (للـ RESP protocol)
    /// </summary>
    public CommandResultType Type { get; set; }
    
    /// <summary>
    /// إنشاء نتيجة ناجحة
    /// </summary>
    public static CommandResult Ok(object? value = null, CommandResultType type = CommandResultType.SimpleString)
    {
        return new CommandResult
        {
            Success = true,
            Value = value ?? "OK",
            Type = type
        };
    }
    
    /// <summary>
    /// إنشاء نتيجة بخطأ
    /// </summary>
    public static CommandResult Fail(string error)
    {
        return new CommandResult
        {
            Success = false,
            Error = error,
            Type = CommandResultType.Error
        };
    }
    
    /// <summary>
    /// نتيجة null
    /// </summary>
    public static CommandResult Null()
    {
        return new CommandResult
        {
            Success = true,
            Value = null,
            Type = CommandResultType.BulkString
        };
    }
}

/// <summary>
/// نوع نتيجة الأمر (حسب RESP protocol)
/// </summary>
public enum CommandResultType
{
    SimpleString,   // +OK
    Error,          // -ERR
    Integer,        // :100
    BulkString,     // $5\r\nhello
    Array           // *2\r\n...
}
