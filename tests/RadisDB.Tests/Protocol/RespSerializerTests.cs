using RadisDB.Core.Models;
using RadisDB.Protocol;
using Xunit;

namespace RadisDB.Tests.Protocol;

public class RespSerializerTests
{
    [Fact]
    public void SerializeSimpleString_Should_Return_Correct_Format()
    {
        // Arrange
        var value = "OK";

        // Act
        var result = RespSerializer.SerializeSimpleString(value);

        // Assert
        Assert.Equal("+OK\r\n", result);
    }

    [Fact]
    public void SerializeError_Should_Return_Correct_Format()
    {
        // Arrange
        var message = "unknown command";

        // Act
        var result = RespSerializer.SerializeError(message);

        // Assert
        Assert.Equal("-ERR unknown command\r\n", result);
    }

    [Fact]
    public void SerializeInteger_Should_Return_Correct_Format()
    {
        // Arrange
        var value = 1234L;

        // Act
        var result = RespSerializer.SerializeInteger(value);

        // Assert
        Assert.Equal(":1234\r\n", result);
    }

    [Fact]
    public void SerializeBulkString_Should_Return_Correct_Format()
    {
        // Arrange
        var value = "hello";

        // Act
        var result = RespSerializer.SerializeBulkString(value);

        // Assert
        Assert.Equal("$5\r\nhello\r\n", result);
    }

    [Fact]
    public void SerializeBulkString_Should_Handle_Null()
    {
        // Arrange
        string? value = null;

        // Act
        var result = RespSerializer.SerializeBulkString(value);

        // Assert
        Assert.Equal("$-1\r\n", result);
    }

    [Fact]
    public void SerializeArray_Should_Return_Correct_Format()
    {
        // Arrange
        var values = new List<string> { "foo", "bar" };

        // Act
        var result = RespSerializer.SerializeArray(values);

        // Assert
        Assert.Equal("*2\r\n$3\r\nfoo\r\n$3\r\nbar\r\n", result);
    }

    [Fact]
    public void SerializeArray_Should_Handle_Empty_List()
    {
        // Arrange
        var values = new List<string>();

        // Act
        var result = RespSerializer.SerializeArray(values);

        // Assert
        Assert.Equal("*0\r\n", result);
    }

    [Fact]
    public void Serialize_CommandResult_SimpleString_Should_Work()
    {
        // Arrange
        var commandResult = CommandResult.Ok("PONG");

        // Act
        var result = RespSerializer.Serialize(commandResult);

        // Assert
        Assert.Equal("+PONG\r\n", result);
    }

    [Fact]
    public void Serialize_CommandResult_Error_Should_Work()
    {
        // Arrange
        var commandResult = CommandResult.Fail("invalid syntax");

        // Act
        var result = RespSerializer.Serialize(commandResult);

        // Assert
        Assert.Equal("-ERR invalid syntax\r\n", result);
    }

    [Fact]
    public void Serialize_CommandResult_Integer_Should_Work()
    {
        // Arrange
        var commandResult = CommandResult.Ok(42, CommandResultType.Integer);

        // Act
        var result = RespSerializer.Serialize(commandResult);

        // Assert
        Assert.Equal(":42\r\n", result);
    }

    [Fact]
    public void Serialize_CommandResult_Null_Should_Work()
    {
        // Arrange
        var commandResult = CommandResult.Null();

        // Act
        var result = RespSerializer.Serialize(commandResult);

        // Assert
        Assert.Equal("$-1\r\n", result);
    }

    [Theory]
    [InlineData("", "$0\r\n\r\n")]
    [InlineData("test", "$4\r\ntest\r\n")]
    [InlineData("hello world", "$11\r\nhello world\r\n")]
    public void SerializeBulkString_Should_Handle_Different_Lengths(string input, string expected)
    {
        // Act
        var result = RespSerializer.SerializeBulkString(input);

        // Assert
        Assert.Equal(expected, result);
    }
}
