namespace SafeRoute.Models;

public class RouteModel
{
    public string StartLocation { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;


    public double DistanceKm { get; set; }


    public int TravelHours { get; set; }


    public int TravelMinutes { get; set; }


    public string TrafficStatus { get; set; } = string.Empty;
}