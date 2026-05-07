using WeatherApp.Models;
using System.Net.Http.Json;

namespace WeatherApp.Services
{
    public class OpenWeatherAgent : IWeatherAgent
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "KEY";

        public  OpenWeatherAgent(HttpClient httpClient)
        {
            _httpClient = httpClient;

            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri("https://api.openweathermap.org/");
            }
        }

        public async Task<WeatherResponse?> GetWeatherAsync(double lat, double lon, long unixTime)
        {
            string path = $"data/3.0/onecall/timemachine?lat={lat}&lon={lon}&dt={unixTime}&appid={ApiKey}&units=metric";

            try
            {
                var response = await _httpClient.GetAsync(path);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<WeatherResponse>();
            }
            catch (HttpRequestException ex)
            {
                System.Console.WriteLine($"Request error: {ex.Message}");
                return null;
            }
        }
    }
}