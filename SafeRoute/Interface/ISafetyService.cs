using SafeRoute.Models;

namespace SafeRoute.Interfaces;

public interface ISafetyService
{
    Task<SafetyModel> CheckSafetyAsync(
        LocationModel location);
}