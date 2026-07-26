using SafeRoute.Models;

namespace SafeRoute.Interfaces;

public interface IGeocodingService
{
    Task<DestinationModel?> SearchLocationAsync(string place);
}