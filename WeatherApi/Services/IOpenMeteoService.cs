using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Contract for fetching current weather data from Open-Meteo.
/// </summary>
public interface IOpenMeteoService
{
    Task<WeatherResponse?> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);
}
