using SafeRoute.Interfaces;
using SafeRoute.Models;

namespace SafeRoute.Services;

public class SafetyService : ISafetyService
{
    public Task<SafetyModel> CheckSafetyAsync(
        LocationModel location)
    {
        return Task.FromResult(new SafetyModel
        {
            Level = "Unknown",
            Message = "No data"
        });
    }
}