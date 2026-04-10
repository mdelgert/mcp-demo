# mcp-demo — Weather MCP + API demo

A small, beginner-friendly **C# .NET 10** solution that demonstrates:

- A local **MCP server** (stdio) exposing a `get_current_weather` tool
- A simple **ASP.NET Core Web API** (Minimal API style) that fetches live weather from **Open-Meteo**

```
VS Code Chat → MCP tool → WeatherApi → Open-Meteo → response
```

---

## Projects

| Project | Description |
|---|---|
| `WeatherApi` | ASP.NET Core Minimal API — exposes `GET /weather/current` |
| `WeatherMcpServer` | Console MCP server over stdio — calls WeatherApi |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Docker (optional, for container support)

---

## Running locally

### 1. Start the Weather API

```bash
dotnet run --project WeatherApi
```

The API listens on **http://localhost:8080** by default.  
Swagger UI is available at **http://localhost:8080**.

### 2. Test the API with curl

```bash
curl "http://localhost:8080/weather/current?latitude=33.3528&longitude=-111.7890"
```

### 3. Test Open-Meteo directly

```bash
curl "https://api.open-meteo.com/v1/forecast?latitude=33.3528&longitude=-111.7890&current=temperature_2m,wind_speed_10m,wind_direction_10m,weather_code"
```

### 4. MCP call flow

```
VS Code Chat → MCP tool (get_current_weather) → WeatherApi → Open-Meteo → response
```

---

## VS Code MCP configuration

Already included in `.vscode/mcp.json`. Two variants are provided:

**Run with dotnet:**
```json
{
  "servers": {
    "weather-mcp": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "${workspaceFolder}/WeatherMcpServer/WeatherMcpServer.csproj"
      ]
    }
  }
}
```

**Run with Docker** (build image first — see below):
```json
{
  "servers": {
    "weather-mcp-docker": {
      "type": "stdio",
      "command": "docker",
      "args": [
        "run",
        "--rm",
        "-i",
        "--network",
        "host",
        "weather-mcp:latest"
      ]
    }
  }
}
```

---

## Docker

### docker-compose (API only)

```bash
docker-compose up --build
```

API will be available at `http://localhost:8080`.

### Build MCP server image manually

```bash
docker build -f WeatherMcpServer/Dockerfile -t weather-mcp:latest .
```

The MCP server container uses the `WEATHERAPI_BASEURL` environment variable to find the API.  
When using `--network host` the default `http://localhost:8080/` works.

---

## Example Copilot Chat prompts

Once the MCP server is running and VS Code is configured:

- `Get current weather using MCP tool for latitude 33.3528 longitude -111.7890`
- `Use #get_current_weather with those coordinates`
- `Call weather MCP tool and summarize results`

---

## Project structure

```
mcp-demo/
├── WeatherApi/
│   ├── Models/
│   │   ├── OpenMeteoResponse.cs    # DTO for Open-Meteo API response
│   │   └── WeatherResponse.cs      # DTO returned to API callers
│   ├── Services/
│   │   ├── IOpenMeteoService.cs
│   │   └── OpenMeteoService.cs     # Typed HttpClient for Open-Meteo
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Properties/launchSettings.json
│   └── Dockerfile
├── WeatherMcpServer/
│   ├── Services/
│   │   └── WeatherApiService.cs    # HTTP client for WeatherApi
│   ├── WeatherTools.cs             # MCP tool definition
│   ├── Program.cs
│   └── Dockerfile
├── docker-compose.yml
├── .vscode/mcp.json
└── mcp-demo.slnx
```

---

## License

MIT
