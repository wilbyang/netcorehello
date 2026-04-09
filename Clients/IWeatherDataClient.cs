using hello3.Models;

namespace hello3.Clients;

public interface IWeatherDataClient
{
    Task<IEnumerable<WeatherForecast>> GetForecastAsync(int count, CancellationToken ct = default);
}
