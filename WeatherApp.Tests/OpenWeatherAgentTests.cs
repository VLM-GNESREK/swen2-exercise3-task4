using System.Net;
using System.Text.Json;
using Moq;
using Moq.Protected;
using WeatherApp.Models;
using WeatherApp.Services;
using Xunit;

namespace WeatherApp.Tests
{
    public class OpenWeatherAgentTests
    {
        [Fact]
        public async Task GetWeatherAsync_ReturnsData_OnSuccess()
        {
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            
            var fakeResponse = new WeatherResponse
            {
                Lat = 48.2081,
                Lon = 16.3713,
                Timezone = "Europe/Vienna",
                Data = new List<WeatherData>
                {
                    new WeatherData { Temp = 288.15, Humidity = 67 }
                }
            };

            var json = JsonSerializer.Serialize(fakeResponse);

            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>
                (
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(json)
                });
            
            var httpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("https://api.openweathermap.org/")
            };

            var agent = new OpenWeatherAgent(httpClient);

            var result = await agent.GetWeatherAsync(48.2081, 16.3713, DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            Assert.NotNull(result);
            Assert.Equal(288.15, result.Data[0].Temp);

            handlerMock.Protected().Verify
            (
                "SendAsync",
                Times.Exactly(1),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            );
        }
    }
}