using SafeRoute.Interfaces;
using SafeRoute.Models;

namespace SafeRoute.Services;

public class NavigationService : INavigationService
{
    public async Task<RouteModel> GetRouteAsync(
        LocationModel origin,
        LocationModel destination)
    {

        await Task.Delay(1000);


        return new RouteModel
        {
            DistanceKm = 380,

            TravelHours = 8,

            TravelMinutes = 20,

            TrafficStatus = "Moderate Traffic",

            StartLocation = origin.Address,

            Destination = destination.Address
        };
    }
}