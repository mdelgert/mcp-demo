using System.Text.Json;
using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Fetches current weather data from the Open-Meteo forecast API.
/// Uses a typed HttpClient registered in DI.
/// </summary>
public class OpenMeteoService : IOpenMeteoService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenMeteoService> _logger;

    // JSON options: property names are case-insensitive to match Open-Meteo's snake_case response.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public OpenMeteoService(HttpClient httpClient, ILogger<OpenMeteoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<WeatherResponse?> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        // Build the request URL with the required current-weather fields.
        var url = $"v1/forecast" +
                  $"?latitude={latitude}" +
                  $"&longitude={longitude}" +
                  $"&current=temperature_2m,wind_speed_10m,wind_direction_10m,weather_code";

        _logger.LogInformation("Calling Open-Meteo: {Url}", url);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(url, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while calling Open-Meteo");
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Open-Meteo returned non-success status {Status}", response.StatusCode);
            return null;
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        OpenMeteoResponse? raw;
        try
        {
            raw = JsonSerializer.Deserialize<OpenMeteoResponse>(content, JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize Open-Meteo response");
            return null;
        }

        if (raw?.Current is null)
        {
            _logger.LogWarning("Open-Meteo response missing current weather data");
            return null;
        }

        // Map the raw Open-Meteo response to our simplified WeatherResponse DTO.
        return new WeatherResponse
        {
            Latitude = raw.Latitude,
            Longitude = raw.Longitude,
            Time = raw.Current.Time,
            Temperature = raw.Current.Temperature_2m,
            WindSpeed = raw.Current.Wind_Speed_10m,
            WindDirection = raw.Current.Wind_Direction_10m,
            WeatherCode = raw.Current.Weather_Code,
            Source = "Open-Meteo"
        };
    }
}
