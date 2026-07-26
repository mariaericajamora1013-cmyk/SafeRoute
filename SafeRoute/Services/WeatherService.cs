using SafeRoute.Interfaces;
using SafeRoute.Models;

namespace SafeRoute.Services;

public class WeatherService : IWeatherService
{
    public Task<WeatherModel> GetWeatherAsync(
        double latitude,
        double longitude)
    {
        return Task.FromResult(new WeatherModel());
    }
}