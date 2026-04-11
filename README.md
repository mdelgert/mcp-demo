# mcp-demo — Weather API

A small, beginner-friendly **C# .NET 10** Web API that fetches live weather from [Open-Meteo](https://open-meteo.com/). No database, no authentication — just a clean Minimal API you can read and learn from.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Docker + Docker Compose (optional)

---

## Run locally

```bash
dotnet run --project WeatherApi
```

Swagger UI opens at **http://localhost:8080**.

### Test with curl

```bash
curl "http://localhost:8080/weather/current?latitude=33.3528&longitude=-111.7890"
```

Sample response:

```json
{
  "latitude": 33.3528,
  "longitude": -111.789,
  "time": "2025-01-01T12:00",
  "temperature": 22.5,
  "windSpeed": 14.2,
  "windDirection": 270,
  "weatherCode": 1,
  "source": "Open-Meteo"
}
```

### Test Open-Meteo directly

```bash
curl "https://api.open-meteo.com/v1/forecast?latitude=33.3528&longitude=-111.7890&current=temperature_2m,wind_speed_10m,wind_direction_10m,weather_code"
```

---

## Run with Docker

Build and start the API:

```bash
docker compose up --build
```

API will be available at **http://localhost:8080**.

To stop:

```bash
docker compose down
```

---

## Project structure

```
WeatherApi/
├── Models/
│   ├── OpenMeteoResponse.cs   # DTO for Open-Meteo API response
│   └── WeatherResponse.cs     # DTO returned to callers
├── Services/
│   ├── IOpenMeteoService.cs
│   └── OpenMeteoService.cs    # Typed HttpClient for Open-Meteo
├── Program.cs                 # Minimal API endpoints + DI setup
├── appsettings.json           # OpenMeteo:BaseUrl config
└── Dockerfile
```

---

## Configuration

`appsettings.json` → `OpenMeteo:BaseUrl` (default: `https://api.open-meteo.com/`)

Override via environment variable:

```bash
OpenMeteo__BaseUrl=https://api.open-meteo.com/ dotnet run --project WeatherApi
```

---

## License

MIT
