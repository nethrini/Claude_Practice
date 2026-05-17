using Claude_Code;
using Claude_Code.Controllers;
using Microsoft.Extensions.Logging;
using Moq;

namespace Claude_Code.Tests;

public class WeatherForecastControllerTests
{
    private static readonly string[] ValidSummaries =
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild",
        "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly Mock<ILogger<WeatherForecastController>> _loggerMock;
    private readonly WeatherForecastController _controller;

    public WeatherForecastControllerTests()
    {
        _loggerMock = new Mock<ILogger<WeatherForecastController>>();
        _controller = new WeatherForecastController(_loggerMock.Object);
    }

    [Fact]
    public void Get_HappyPath_ReturnsFiveForecasts()
    {
        // Arrange — controller already constructed in ctor

        // Act
        var result = _controller.Get().ToList();

        // Assert
        Assert.Equal(5, result.Count);
    }

    [Fact]
    public void Get_HappyPath_ReturnsNonNullCollection()
    {
        // Arrange — controller already constructed in ctor

        // Act
        var result = _controller.Get();

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void Get_HappyPath_EachForecastDateIsFutureDay()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var result = _controller.Get().ToList();

        // Assert
        foreach (var forecast in result)
            Assert.True(forecast.Date > today,
                $"Expected a future date but got {forecast.Date}");
    }

    [Fact]
    public void Get_HappyPath_DatesSpanConsecutiveFiveDays()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Now);
        var expectedDates = Enumerable.Range(1, 5)
            .Select(i => today.AddDays(i))
            .ToList();

        // Act
        var result = _controller.Get().ToList();
        var actualDates = result.Select(f => f.Date).ToList();

        // Assert
        Assert.Equal(expectedDates, actualDates);
    }

    [Fact]
    public void Get_HappyPath_TemperatureCIsWithinValidRange()
    {
        // Arrange — controller already constructed in ctor

        // Act
        var result = _controller.Get().ToList();

        // Assert
        foreach (var forecast in result)
        {
            Assert.True(forecast.TemperatureC >= -20,
                $"TemperatureC {forecast.TemperatureC} is below minimum -20");
            Assert.True(forecast.TemperatureC < 55,
                $"TemperatureC {forecast.TemperatureC} is at or above maximum 55");
        }
    }

    [Fact]
    public void Get_HappyPath_SummaryIsFromValidSet()
    {
        // Arrange — controller already constructed in ctor

        // Act
        var result = _controller.Get().ToList();

        // Assert
        foreach (var forecast in result)
        {
            Assert.NotNull(forecast.Summary);
            Assert.Contains(forecast.Summary, ValidSummaries);
        }
    }

    [Fact]
    public void Get_HappyPath_SummaryIsNeverNullOrEmpty()
    {
        // Arrange — controller already constructed in ctor

        // Act
        var result = _controller.Get().ToList();

        // Assert
        foreach (var forecast in result)
            Assert.False(string.IsNullOrEmpty(forecast.Summary));
    }

    [Theory]
    [InlineData(0,   32)]
    [InlineData(100, 211)]  // (int)(100/0.5556)=179; 32+179=211 — not 212 due to truncation
    [InlineData(-20, -3)]   // (int)(-20/0.5556)=-35 (truncates toward zero); 32-35=-3
    [InlineData(54,  129)]  // (int)(54/0.5556)=97; 32+97=129
    public void WeatherForecast_TemperatureF_MatchesFormula(int tempC, int expectedTempF)
    {
        // Arrange
        var forecast = new WeatherForecast { TemperatureC = tempC };

        // Act
        var tempF = forecast.TemperatureF;

        // Assert
        Assert.Equal(expectedTempF, tempF);
    }

    [Fact]
    public void Get_CalledMultipleTimes_EachCallReturnsFiveItems()
    {
        // Arrange — controller already constructed in ctor

        // Act
        var first  = _controller.Get().ToList();
        var second = _controller.Get().ToList();

        // Assert
        Assert.Equal(5, first.Count);
        Assert.Equal(5, second.Count);
    }

    [Fact]
    public void Get_HappyPath_DoesNotThrow()
    {
        // Arrange — controller already constructed in ctor

        // Act & Assert
        var ex = Record.Exception(() => _controller.Get().ToList());
        Assert.Null(ex);
    }
}
