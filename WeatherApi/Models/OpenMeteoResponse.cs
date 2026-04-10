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
/// </summary>
public class OpenMeteoCurrent
{
    public string? Time { get; set; }
    public double Temperature_2m { get; set; }
    public double Wind_Speed_10m { get; set; }
    public double Wind_Direction_10m { get; set; }
    public int Weather_Code { get; set; }
}
