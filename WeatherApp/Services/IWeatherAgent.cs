using WeatherApp.Models;

namespace WeatherApp.Services
{
    public interface IWeatherAgent
    {
        Task<WeatherResponse?> GetWeatherAsync(double lat, double lon, long unixTime);
    }
}