using hello3.Models;
using System.Text.Json;

namespace hello3.Clients;

public class OpenMeteoClient(HttpClient httpClient) : IWeatherDataClient
{
    public async Task<IEnumerable<WeatherForecast>> GetForecastAsync(int count, CancellationToken ct = default)
    {
        var url = $"forecast?latitude=40.71&longitude=-74.01&daily=temperature_2m_max,weathercode&timezone=America/New_York&forecast_days={count}";
        var response = await httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var daily = doc.RootElement.GetProperty("daily");
        var dates = daily.GetProperty("time").EnumerateArray().ToArray();
        var temps = daily.GetProperty("temperature_2m_max").EnumerateArray().ToArray();
        var codes = daily.GetProperty("weathercode").EnumerateArray().ToArray();

        return dates.Select((d, i) => new WeatherForecast(
            DateOnly.Parse(d.GetString()!),
            (int)temps[i].GetDouble(),
            WeatherCodeToSummary(codes[i].GetInt32())
        )).ToList();
    }

    private static string WeatherCodeToSummary(int code) => code switch
    {
        0 => "Scorching",
        1 or 2 => "Balmy",
        3 => "Mild",
        45 or 48 => "Chilly",
        51 or 53 or 55 => "Cool",
        61 or 63 or 65 => "Bracing",
        71 or 73 or 75 => "Freezing",
        _ => "Sweltering"
    };
}
