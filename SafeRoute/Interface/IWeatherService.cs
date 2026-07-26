using SafeRoute.Models;

namespace SafeRoute.Interfaces;

public interface IWeatherService
{
    Task<WeatherModel> GetWeatherAsync(
        double latitude,
        double longitude);
}