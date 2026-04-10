using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WeatherMcpServer;
using WeatherMcpServer.Services;

// MCP stdio servers must write all diagnostic output to stderr so that
// the MCP client can read JSON messages cleanly from stdout.
var builder = Host.CreateApplicationBuilder(args);

// Send all log output to stderr so it does not interfere with the MCP stdio stream.
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = Microsoft.Extensions.Logging.LogLevel.Trace;
});

// ── HTTP client for WeatherApi ───────────────────────────────────────────────
// The base address can be overridden via WEATHERAPI_BASEURL environment variable.
var weatherApiBase = Environment.GetEnvironmentVariable("WEATHERAPI_BASEURL")
                     ?? "http://localhost:8080/";

builder.Services.AddHttpClient<WeatherApiService>(client =>
{
    client.BaseAddress = new Uri(weatherApiBase);
});

// ── MCP server over stdio ────────────────────────────────────────────────────
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<WeatherTools>();

var app = builder.Build();
await app.RunAsync();
