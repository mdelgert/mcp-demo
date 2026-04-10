using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace WeatherMcpServer.Services;

/// <summary>
/// Local DTO matching the WeatherApi response shape.
/// </summary>
public class WeatherData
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

/// <summary>
/// Client that calls the WeatherApi over HTTP and returns the weather response.
/// </summary>
public class WeatherApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherApiService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public WeatherApiService(HttpClient httpClient, ILogger<WeatherApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// Fetches current weather for the given coordinates from the Weather API.
    /// Returns both the raw JSON string and a parsed WeatherData, or null on failure.
    /// </summary>
    public async Task<(WeatherData? Data, string? RawJson)> GetWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var url = $"weather/current?latitude={latitude}&longitude={longitude}";
        _logger.LogInformation("Calling WeatherApi: {Url}", url);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(url, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to reach WeatherApi");
            return (null, null);
        }

        var raw = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("WeatherApi returned {Status}: {Body}", response.StatusCode, raw);
            return (null, raw);
        }

        WeatherData? data = null;
        try
        {
            data = JsonSerializer.Deserialize<WeatherData>(raw, JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse WeatherApi response");
        }

        return (data, raw);
    }
}
