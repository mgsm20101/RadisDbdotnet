using RadisDB.Protocol;
using Xunit;

namespace RadisDB.Tests.Protocol;

public class RespParserTests
{
    [Fact]
    public void ParseArray_Should_Parse_Simple_SET_Command()
    {
        // Arrange
        var input = "*3\r\n$3\r\nSET\r\n$3\r\nkey\r\n$5\r\nvalue\r\n";

        // Act
        var result = RespParser.ParseArray(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Length);
        Assert.Equal("SET", result[0]);
        Assert.Equal("key", result[1]);
        Assert.Equal("value", result[2]);
    }

    [Fact]
    public void ParseArray_Should_Parse_GET_Command()
    {
        // Arrange
        var input = "*2\r\n$3\r\nGET\r\n$6\r\nmykey1\r\n";

        // Act
        var result = RespParser.ParseArray(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Length);
        Assert.Equal("GET", result[0]);
        Assert.Equal("mykey1", result[1]);
    }

    [Fact]
    public void ParseArray_Should_Throw_When_Input_Is_Empty()
    {
        // Arrange
        var input = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => RespParser.ParseArray(input));
    }

    [Fact]
    public void ParseArray_Should_Throw_When_Not_Starting_With_Array_Marker()
    {
        // Arrange
        var input = "+OK\r\n";

        // Act & Assert
        Assert.Throws<FormatException>(() => RespParser.ParseArray(input));
    }

    [Fact]
    public void ParseBulkString_Should_Parse_Simple_String()
    {
        // Arrange
        var input = "$5\r\nhello\r\n";

        // Act
        var result = RespParser.ParseBulkString(input);

        // Assert
        Assert.Equal("hello", result);
    }

    [Fact]
    public void ParseBulkString_Should_Return_Null_For_Negative_Length()
    {
        // Arrange
        var input = "$-1\r\n";

        // Act
        var result = RespParser.ParseBulkString(input);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ParseInteger_Should_Parse_Positive_Number()
    {
        // Arrange
        var input = ":1000\r\n";

        // Act
        var result = RespParser.ParseInteger(input);

        // Assert
        Assert.Equal(1000, result);
    }

    [Fact]
    public void ParseInteger_Should_Parse_Negative_Number()
    {
        // Arrange
        var input = ":-42\r\n";

        // Act
        var result = RespParser.ParseInteger(input);

        // Assert
        Assert.Equal(-42, result);
    }

    [Fact]
    public void ParseInteger_Should_Throw_When_Not_Starting_With_Colon()
    {
        // Arrange
        var input = "1000\r\n";

        // Act & Assert
        Assert.Throws<FormatException>(() => RespParser.ParseInteger(input));
    }

    [Theory]
    [InlineData("*3\r\n$4\r\nMSET\r\n$2\r\nk1\r\n$2\r\nv1\r\n", "MSET", "k1", "v1")]
    [InlineData("*4\r\n$3\r\nSET\r\n$3\r\nkey\r\n$5\r\nvalue\r\n$2\r\nEX\r\n", "SET", "key", "value", "EX")]
    public void ParseArray_Should_Parse_Commands_With_Multiple_Arguments(string input, params string[] expected)
    {
        // Act
        var result = RespParser.ParseArray(input);

        // Assert
        Assert.Equal(expected.Length, result.Length);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i], result[i]);
        }
    }
}
