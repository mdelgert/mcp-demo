namespace WeatherApi.Models;

/// <summary>
/// Simplified weather response returned to API callers.
/// </summary>
public class WeatherResponse
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Time { get; set; }
    public double Temperature { get; set; }
    public double WindSpeed { get; set; }
    public double WindDirection { get; set; }
    public int WeatherCode { get; set; }
    public string Source { get; set; } = "Open-Meteo";
}
