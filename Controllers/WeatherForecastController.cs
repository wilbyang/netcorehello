using FluentValidation;
using hello3.Models;
using hello3.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace hello3.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController(
    WeatherForecastService forecastService,
    IValidator<WeatherForecastRequest> forecastValidator,
    IValidator<HistoryRequest> historyValidator) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("fixed")]
    public async Task<IActionResult> Get([FromQuery] WeatherForecastRequest request)
    {
        var result = await forecastValidator.ValidateAsync(request);
        if (!result.IsValid)
            return BadRequest(result.Errors.Select(e => e.ErrorMessage));

        return Ok(await forecastService.GetForecastAsync(request.Count));
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] HistoryRequest request)
    {
        var result = await historyValidator.ValidateAsync(request);
        if (!result.IsValid)
            return BadRequest(result.Errors.Select(e => e.ErrorMessage));

        return Ok(await forecastService.GetHistoryAsync(request.From, request.To));
    }
}
