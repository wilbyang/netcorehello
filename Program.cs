using FluentValidation;
using hello3.Clients;
using hello3.Data;
using hello3.Validators;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=weather.db"));
builder.Services.AddScoped<hello3.Services.WeatherForecastService>();
builder.Services.AddScoped<IValidator<hello3.Models.WeatherForecastRequest>, WeatherForecastRequestValidator>();
builder.Services.AddScoped<IValidator<hello3.Models.HistoryRequest>, HistoryRequestValidator>();

builder.Services.AddHttpClient<IWeatherDataClient, OpenMeteoClient>(client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/v1/");
})
.AddResilienceHandler("weather-api", pipeline =>
{
    // Timeout: 5s per attempt
    pipeline.AddTimeout(TimeSpan.FromSeconds(5));

    // Retry: 3 retries with exponential backoff on transient errors
    pipeline.AddRetry(new HttpRetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        Delay = TimeSpan.FromMilliseconds(300)
    });

    // Circuit Breaker: open after 5 failures, break for 30s
    pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
    {
        FailureRatio = 0.5,
        MinimumThroughput = 5,
        SamplingDuration = TimeSpan.FromSeconds(30),
        BreakDuration = TimeSpan.FromSeconds(30)
    });

    // Bulkhead: max 10 concurrent requests
    pipeline.AddConcurrencyLimiter(10);
});

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromSeconds(10);
        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiter.QueueLimit = 2;
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.MapControllers();

app.Run();
