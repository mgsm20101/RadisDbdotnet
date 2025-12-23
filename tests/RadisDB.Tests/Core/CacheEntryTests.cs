using RadisDB.Core.Models;
using Xunit;

namespace RadisDB.Tests.Core;

public class CacheEntryTests
{
    [Fact]
    public void IsExpired_Should_Return_False_When_ExpiresAt_Is_Null()
    {
        // Arrange
        var entry = new CacheEntry
        {
            Value = "test value",
            Type = DataType.String,
            ExpiresAt = null
        };

        // Act
        var isExpired = entry.IsExpired;

        // Assert
        Assert.False(isExpired);
    }

    [Fact]
    public void IsExpired_Should_Return_True_When_ExpiresAt_Is_In_Past()
    {
        // Arrange
        var entry = new CacheEntry
        {
            Value = "test value",
            Type = DataType.String,
            ExpiresAt = DateTime.UtcNow.AddSeconds(-10) // 10 seconds ago
        };

        // Act
        var isExpired = entry.IsExpired;

        // Assert
        Assert.True(isExpired);
    }

    [Fact]
    public void IsExpired_Should_Return_False_When_ExpiresAt_Is_In_Future()
    {
        // Arrange
        var entry = new CacheEntry
        {
            Value = "test value",
            Type = DataType.String,
            ExpiresAt = DateTime.UtcNow.AddSeconds(60) // 1 minute from now
        };

        // Act
        var isExpired = entry.IsExpired;

        // Assert
        Assert.False(isExpired);
    }

    [Fact]
    public void CacheEntry_Should_Initialize_With_Current_Time()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;

        // Act
        var entry = new CacheEntry
        {
            Value = "test",
            Type = DataType.String
        };

        var afterCreation = DateTime.UtcNow;

        // Assert
        Assert.True(entry.CreatedAt >= beforeCreation);
        Assert.True(entry.CreatedAt <= afterCreation);
        Assert.True(entry.LastAccessedAt >= beforeCreation);
        Assert.True(entry.LastAccessedAt <= afterCreation);
    }

    [Theory]
    [InlineData(DataType.String, "string value")]
    [InlineData(DataType.List, "list item")]
    [InlineData(DataType.Set, "set member")]
    [InlineData(DataType.Hash, "hash field")]
    public void CacheEntry_Should_Store_Different_Data_Types(DataType type, object value)
    {
        // Arrange & Act
        var entry = new CacheEntry
        {
            Value = value,
            Type = type
        };

        // Assert
        Assert.Equal(type, entry.Type);
        Assert.Equal(value, entry.Value);
    }
}
