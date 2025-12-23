using System.Text;

namespace RadisDB.Protocol;

/// <summary>
/// محلل بروتوكول RESP (REdis Serialization Protocol)
/// </summary>
public class RespParser
{
    private const byte SIMPLE_STRING = (byte)'+';
    private const byte ERROR = (byte)'-';
    private const byte INTEGER = (byte)':';
    private const byte BULK_STRING = (byte)'$';
    private const byte ARRAY = (byte)'*';
    private const string CRLF = "\r\n";
    
    /// <summary>
    /// تحليل array من RESP (مثل أمر SET key value)
    /// </summary>
    public static string[] ParseArray(string input)
    {
        if (string.IsNullOrEmpty(input))
            throw new ArgumentException("Input cannot be null or empty");
        
        if (input[0] != '*')
            throw new FormatException($"Expected array marker '*', got '{input[0]}'");
        
        var lines = input.Split(new[] { CRLF }, StringSplitOptions.None);
        
        if (lines.Length < 1)
            throw new FormatException("Invalid RESP format");
        
        // قراءة عدد العناصر
        var countStr = lines[0].Substring(1);
        if (!int.TryParse(countStr, out var count))
            throw new FormatException($"Invalid array count: {countStr}");
        
        var result = new string[count];
        var lineIndex = 1;
        
        for (int i = 0; i < count; i++)
        {
            if (lineIndex >= lines.Length)
                throw new FormatException("Unexpected end of input");
            
            var sizeMarker = lines[lineIndex];
            if (string.IsNullOrEmpty(sizeMarker) || sizeMarker[0] != '$')
                throw new FormatException($"Expected bulk string marker '$', got '{sizeMarker}'");
            
            var sizeStr = sizeMarker.Substring(1);
            if (!int.TryParse(sizeStr, out var size))
                throw new FormatException($"Invalid bulk string size: {sizeStr}");
            
            lineIndex++;
            
            if (size == -1)
            {
                result[i] = null!;
            }
            else
            {
                if (lineIndex >= lines.Length)
                    throw new FormatException("Unexpected end of input");
                
                result[i] = lines[lineIndex];
                lineIndex++;
            }
        }
        
        return result;
    }
    
    /// <summary>
    /// تحليل bulk string من RESP
    /// </summary>
    public static string? ParseBulkString(string input)
    {
        if (string.IsNullOrEmpty(input))
            throw new ArgumentException("Input cannot be null or empty");
        
        if (input[0] != '$')
            throw new FormatException($"Expected bulk string marker '$', got '{input[0]}'");
        
        var lines = input.Split(new[] { CRLF }, StringSplitOptions.None);
        
        if (lines.Length < 2)
            throw new FormatException("Invalid RESP format");
        
        var sizeStr = lines[0].Substring(1);
        if (!int.TryParse(sizeStr, out var size))
            throw new FormatException($"Invalid bulk string size: {sizeStr}");
        
        if (size == -1)
            return null;
        
        return lines[1];
    }
    
    /// <summary>
    /// تحليل integer من RESP
    /// </summary>
    public static long ParseInteger(string input)
    {
        if (string.IsNullOrEmpty(input))
            throw new ArgumentException("Input cannot be null or empty");
        
        if (input[0] != ':')
            throw new FormatException($"Expected integer marker ':', got '{input[0]}'");
        
        var valueStr = input.Substring(1).TrimEnd('\r', '\n');
        if (!long.TryParse(valueStr, out var value))
            throw new FormatException($"Invalid integer value: {valueStr}");
        
        return value;
    }
    
    /// <summary>
    /// قراءة أمر من Stream
    /// </summary>
    public static async Task<string[]?> ReadCommandAsync(Stream stream, CancellationToken ct = default)
    {
        try
        {
            var buffer = new List<byte>();
            var byteBuffer = new byte[1];
            
            // قراءة السطر الأول (مثل *3\r\n)
            var firstLine = await ReadLineFromStreamAsync(stream, ct);
            if (string.IsNullOrEmpty(firstLine))
                return null;
            
            // إذا كان array، نقرأ بقية الأمر
            if (firstLine[0] == '*')
            {
                var count = int.Parse(firstLine.Substring(1));
                var args = new string[count];
                
                for (int i = 0; i < count; i++)
                {
                    // قراءة bulk string size (مثل $3\r\n)
                    var sizeLine = await ReadLineFromStreamAsync(stream, ct);
                    if (string.IsNullOrEmpty(sizeLine) || sizeLine[0] != '$')
                        return null;
                    
                    var size = int.Parse(sizeLine.Substring(1));
                    
                    if (size == -1)
                    {
                        args[i] = null!;
                    }
                    else
                    {
                        // قراءة القيمة الفعلية
                        var value = await ReadLineFromStreamAsync(stream, ct);
                        args[i] = value ?? string.Empty;
                    }
                }
                
                return args;
            }
            
            // أمر بسيط (inline command) - نادر الاستخدام
            return firstLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }
        catch (Exception)
        {
            return null;
        }
    }
    
    private static async Task<string?> ReadLineFromStreamAsync(Stream stream, CancellationToken ct)
    {
        var buffer = new List<byte>();
        var byteBuffer = new byte[1];
        
        while (true)
        {
            var bytesRead = await stream.ReadAsync(byteBuffer, 0, 1, ct);
            if (bytesRead == 0)
                return null; // Connection closed
            
            var b = byteBuffer[0];
            
            if (b == '\r')
            {
                // نتوقع \n بعد \r
                bytesRead = await stream.ReadAsync(byteBuffer, 0, 1, ct);
                if (bytesRead == 0 || byteBuffer[0] != '\n')
                    return null;
                
                // وصلنا لنهاية السطر
                return Encoding.UTF8.GetString(buffer.ToArray());
            }
            
            buffer.Add(b);
        }
    }
}
