using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class TripLoggerTests
{
    [Fact]
    public void Describe_ValidCustomerName_FormatsAndStoresLastMessage()
    {
        var logger = new TripLogger();

        string result = logger.Describe("  Anna  ", 120);

        Assert.Equal("Anna cyklade i 120 sekunder", result);
        Assert.Equal("Anna cyklade i 120 sekunder", logger.LastMessage);
    }

    [Fact]
    public void Describe_NullCustomerName_ThrowsArgumentNullException()
    {
        var logger = new TripLogger();

        Assert.Throws<ArgumentNullException>(() => logger.Describe(null, 60));
    }

    [Fact]
    public void ParseSeconds_ValidNumber_ReturnsParsedValue()
    {
        var logger = new TripLogger();

        int result = logger.ParseSeconds("45");

        Assert.Equal(45, result);
    }

    [Fact]
    public void ParseSeconds_InvalidText_ReturnsZero()
    {
        var logger = new TripLogger();

        int result = logger.ParseSeconds("ogiltigt");

        Assert.Equal(0, result);
    }

    [Fact]
    public void Fail_Always_ThrowsInvalidOperationException()
    {
        var logger = new TripLogger();

        Assert.Throws<InvalidOperationException>(() => logger.Fail());
    }
}