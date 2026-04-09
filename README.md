# netcorehello

A .NET 10 Web API demonstrating a production-style architecture with ASP.NET Core MVC, Entity Framework Core, Polly resilience, and FluentValidation.

## Features

- **MVC Controller** — `WeatherForecastController` with a clean service layer
- **External API integration** — fetches real forecast data from [Open-Meteo](https://open-meteo.com/) (no API key required), falls back to random generation if unavailable
- **EF Core + SQLite** — persists forecasts by date (upsert); exposes a history endpoint
- **Polly resilience** on the HTTP client:
  - Timeout: 5s per attempt
  - Retry: 3x with exponential backoff + jitter
  - Circuit Breaker: opens at 50% failure ratio, breaks for 30s
  - Bulkhead: max 10 concurrent outbound requests
- **FluentValidation** — validates query parameters on all endpoints
- **Rate limiting** — fixed window, 10 requests per 10 seconds
- **Docker** — multi-stage build with `mcr.microsoft.com/dotnet/aspnet:10.0`

## Endpoints

| Method | Path | Description |
|---|---|---|
| `GET` | `/weatherforecast?count=N` | Get N forecasts (1–3). Fetches from Open-Meteo, persists to DB. |
| `GET` | `/weatherforecast/history?from=&to=` | Query persisted forecasts by date range. |

## Getting Started

### Run locally

```bash
dotnet run
```

Then visit `http://localhost:5114/weatherforecast?count=2`.

### Run with Docker

```bash
docker build -t netcorehello .
docker run -p 8080:8080 netcorehello
```

Then visit `http://localhost:8080/weatherforecast?count=2`.

## Project Structure

```
├── Clients/          # IWeatherDataClient + OpenMeteoClient (HttpClient)
├── Controllers/      # WeatherForecastController
├── Data/             # AppDbContext + WeatherForecastEntity (EF Core)
├── Models/           # WeatherForecast record, request models
├── Services/         # WeatherForecastService (orchestration + fallback)
└── Validators/       # FluentValidation validators
```

## Configuration

The SQLite connection string can be overridden in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Data Source=weather.db"
  }
}
```
