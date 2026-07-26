using SafeRoute.Models;

namespace SafeRoute.Interfaces;

public interface INavigationService
{
    Task<RouteModel> GetRouteAsync(
        LocationModel origin,
        LocationModel destination);
}