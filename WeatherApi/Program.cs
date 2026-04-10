using WeatherApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ────────────────────────────────────────────────────────────────

// Register OpenAPI + Swagger UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Weather API", Version = "v1" });
});

// Register typed HttpClient for Open-Meteo.
// The base address is read from appsettings.json → OpenMeteo:BaseUrl
builder.Services.AddHttpClient<OpenMeteoService>(client =>
{
    var baseUrl = builder.Configuration["OpenMeteo:BaseUrl"]
                  ?? "https://api.open-meteo.com/";
    client.BaseAddress = new Uri(baseUrl);
});

// Expose the service via its interface
builder.Services.AddScoped<IOpenMeteoService, OpenMeteoService>();

// ── Build ────────────────────────────────────────────────────────────────────

var app = builder.Build();

// Enable Swagger in all environments for this demo
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Weather API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger UI at "/"
});

// ── Endpoints ────────────────────────────────────────────────────────────────

app.MapGet("/weather/current", async (
    double? latitude,
    double? longitude,
    IOpenMeteoService weatherService,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    // Validate required query parameters
    if (latitude is null || longitude is null)
    {
        return Results.BadRequest(new { error = "latitude and longitude query parameters are required." });
    }

    if (latitude < -90 || latitude > 90)
    {
        return Results.BadRequest(new { error = "latitude must be between -90 and 90." });
    }

    if (longitude < -180 || longitude > 180)
    {
        return Results.BadRequest(new { error = "longitude must be between -180 and 180." });
    }

    logger.LogInformation("Fetching weather for lat={Latitude}, lon={Longitude}", latitude, longitude);

    var weather = await weatherService.GetCurrentWeatherAsync(latitude.Value, longitude.Value, cancellationToken);

    if (weather is null)
    {
        return Results.Problem("Unable to retrieve weather data from Open-Meteo. Please try again later.");
    }

    return Results.Ok(weather);
})
.WithName("GetCurrentWeather");

app.Run();
