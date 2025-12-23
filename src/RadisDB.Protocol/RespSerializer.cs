using System.Text;
using RadisDB.Core.Models;

namespace RadisDB.Protocol;

/// <summary>
/// مُنشئ رسائل RESP Protocol
/// </summary>
public class RespSerializer
{
    private const string CRLF = "\r\n";
    
    /// <summary>
    /// تحويل CommandResult إلى RESP format
    /// </summary>
    public static string Serialize(CommandResult result)
    {
        return result.Type switch
        {
            CommandResultType.SimpleString => SerializeSimpleString(result.Value?.ToString() ?? "OK"),
            CommandResultType.Error => SerializeError(result.Error ?? "ERR unknown error"),
            CommandResultType.Integer => SerializeInteger(Convert.ToInt64(result.Value ?? 0)),
            CommandResultType.BulkString => SerializeBulkString(result.Value?.ToString()),
            CommandResultType.Array => SerializeArray((List<string>)result.Value!),
            _ => SerializeError("ERR invalid result type")
        };
    }
    
    /// <summary>
    /// Simple String: +OK\r\n
    /// </summary>
    public static string SerializeSimpleString(string value)
    {
        return $"+{value}{CRLF}";
    }
    
    /// <summary>
    /// Error: -ERR message\r\n
    /// </summary>
    public static string SerializeError(string message)
    {
        return $"-ERR {message}{CRLF}";
    }
    
    /// <summary>
    /// Integer: :1000\r\n
    /// </summary>
    public static string SerializeInteger(long value)
    {
        return $":{value}{CRLF}";
    }
    
    /// <summary>
    /// Bulk String: $5\r\nhello\r\n or $-1\r\n (null)
    /// </summary>
    public static string SerializeBulkString(string? value)
    {
        if (value == null)
            return $"$-1{CRLF}";
        
        var bytes = Encoding.UTF8.GetByteCount(value);
        return $"${bytes}{CRLF}{value}{CRLF}";
    }
    
    /// <summary>
    /// Array: *2\r\n$3\r\nfoo\r\n$3\r\nbar\r\n
    /// </summary>
    public static string SerializeArray(List<string> values)
    {
        if (values == null || values.Count == 0)
            return $"*0{CRLF}";
        
        var sb = new StringBuilder();
        sb.Append($"*{values.Count}{CRLF}");
        
        foreach (var value in values)
        {
            sb.Append(SerializeBulkString(value));
        }
        
        return sb.ToString();
    }
    
    /// <summary>
    /// Null bulk string: $-1\r\n
    /// </summary>
    public static string SerializeNull()
    {
        return $"$-1{CRLF}";
    }
    
    /// <summary>
    /// كتابة response مباشرة إلى Stream
    /// </summary>
    public static async Task WriteResponseAsync(Stream stream, CommandResult result, CancellationToken ct = default)
    {
        var response = Serialize(result);
        var bytes = Encoding.UTF8.GetBytes(response);
        await stream.WriteAsync(bytes, 0, bytes.Length, ct);
        await stream.FlushAsync(ct);
    }
    
    /// <summary>
    /// كتابة string مباشرة إلى Stream
    /// </summary>
    public static async Task WriteStringAsync(Stream stream, string data, CancellationToken ct = default)
    {
        var bytes = Encoding.UTF8.GetBytes(data);
        await stream.WriteAsync(bytes, 0, bytes.Length, ct);
        await stream.FlushAsync(ct);
    }
}
