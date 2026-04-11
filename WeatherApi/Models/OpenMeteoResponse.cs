using System.Text.Json.Serialization;

namespace WeatherApi.Models;

/// <summary>
/// Represents the response from the Open-Meteo forecast API.
/// </summary>
public class OpenMeteoResponse
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public OpenMeteoCurrent? Current { get; set; }
}

/// <summary>
/// Current weather values returned by Open-Meteo.
/// Property names follow C# conventions; JsonPropertyName maps to Open-Meteo's snake_case fields.
/// </summary>
public class OpenMeteoCurrent
{
    public string? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public double Temperature2m { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed10m { get; set; }

    [JsonPropertyName("wind_direction_10m")]
    public double WindDirection10m { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }
}
