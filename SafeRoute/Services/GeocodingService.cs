using SafeRoute.Interfaces;
using SafeRoute.Models;

namespace SafeRoute.Services;

public class GeocodingService : IGeocodingService
{
    public async Task<DestinationModel?> SearchLocationAsync(string place)
    {
        await Task.Delay(1000);


        // Temporary example
        return new DestinationModel
        {
            Address = place,
            Latitude = 35.6762,
            Longitude = 139.6503
        };
    }
}