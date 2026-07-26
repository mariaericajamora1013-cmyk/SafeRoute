namespace SafeRoute.Models;

public class WeatherModel
{
    public string Condition { get; set; } = string.Empty;

    public double Temperature { get; set; }

    public int Humidity { get; set; }

    public double WindSpeed { get; set; }
}