# ── Build stage ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WeatherMcpServer/WeatherMcpServer.csproj WeatherMcpServer/
RUN dotnet restore WeatherMcpServer/WeatherMcpServer.csproj

COPY WeatherMcpServer/ WeatherMcpServer/
RUN dotnet publish WeatherMcpServer/WeatherMcpServer.csproj -c Release -o /app/publish --no-restore

# ── Runtime stage ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app

# Point the MCP server at the Weather API container (override at runtime if needed)
ENV WEATHERAPI_BASEURL=http://weather-api:8080/

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WeatherMcpServer.dll"]
