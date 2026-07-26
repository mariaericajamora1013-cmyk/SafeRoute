namespace SafeRoute.Models;

public class LocationModel
{
    // Internal data
    public double Latitude { get; set; }

    public double Longitude { get; set; }


    // User-facing data
    public string Address { get; set; } = string.Empty;
}