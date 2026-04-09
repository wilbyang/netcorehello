using hello3.Clients;
using hello3.Data;
using hello3.Models;
using Microsoft.EntityFrameworkCore;

namespace hello3.Services;

public class WeatherForecastService(AppDbContext db, IWeatherDataClient weatherClient, ILogger<WeatherForecastService> logger)
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    public async Task<IEnumerable<WeatherForecast>> GetForecastAsync(int count)
    {
        try
        {
            return await weatherClient.GetForecastAsync(count);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "External weather API unavailable, falling back to generated data.");
            return await GetGeneratedForecastAsync(count);
        }
    }

    public async Task<IEnumerable<WeatherForecast>> GetHistoryAsync(DateOnly? from, DateOnly? to)
    {
        var query = db.WeatherForecasts.AsQueryable();

        if (from.HasValue)
            query = query.Where(e => e.Date >= from.Value);
        if (to.HasValue)
            query = query.Where(e => e.Date <= to.Value);

        return await query
            .OrderBy(e => e.Date)
            .Select(e => new WeatherForecast(e.Date, e.TemperatureC, e.Summary))
            .ToListAsync();
    }

    private async Task<IEnumerable<WeatherForecast>> GetGeneratedForecastAsync(int count)
    {
        var results = new List<WeatherForecast>();

        for (int i = 1; i <= count; i++)
        {
            var date = DateOnly.FromDateTime(DateTime.Now.AddDays(i));
            var entity = await db.WeatherForecasts.FirstOrDefaultAsync(e => e.Date == date);

            if (entity is null)
            {
                entity = new WeatherForecastEntity
                {
                    Date = date,
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                };
                db.WeatherForecasts.Add(entity);
            }

            results.Add(new WeatherForecast(entity.Date, entity.TemperatureC, entity.Summary));
        }

        await db.SaveChangesAsync();
        return results;
    }
}
