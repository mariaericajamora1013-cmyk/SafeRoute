using SafeRoute.Models;

namespace SafeRoute.Interfaces;

public interface ILocationService
{
    Task<LocationModel> GetCurrentLocationAsync();
}