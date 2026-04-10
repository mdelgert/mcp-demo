using System.ComponentModel;
using ModelContextProtocol.Server;
using WeatherMcpServer.Services;

namespace WeatherMcpServer;

/// <summary>
/// MCP tool definitions for weather lookups.
/// Each public static method decorated with [McpServerTool] becomes a callable tool.
/// </summary>
[McpServerToolType]
public class WeatherTools
{
    private readonly WeatherApiService _weatherApiService;

    public WeatherTools(WeatherApiService weatherApiService)
    {
        _weatherApiService = weatherApiService;
    }

    /// <summary>
    /// Returns current weather conditions for the given latitude and longitude.
    /// </summary>
    [McpServerTool(Name = "get_current_weather")]
    [Description("Get current weather conditions for a given latitude and longitude.")]
    public async Task<string> GetCurrentWeatherAsync(
        [Description("Latitude of the location (between -90 and 90).")] double latitude,
        [Description("Longitude of the location (between -180 and 180).")] double longitude,
        CancellationToken cancellationToken = default)
    {
        var (data, rawJson) = await _weatherApiService.GetWeatherAsync(latitude, longitude, cancellationToken);

        if (data is null)
        {
            return $"Could not retrieve weather data for ({latitude}, {longitude}). " +
                   $"Raw response: {rawJson ?? "none"}";
        }

        // Build a human-readable summary alongside the raw JSON payload.
        var summary = $"""
            Current weather at ({data.Latitude}, {data.Longitude}):
              Time        : {data.Time}
              Temperature : {data.Temperature} °C
              Wind Speed  : {data.WindSpeed} km/h
              Wind Dir    : {data.WindDirection}°
              Weather Code: {data.WeatherCode}
              Source      : {data.Source}

            Raw JSON:
            {rawJson}
            """;

        return summary;
    }
}
