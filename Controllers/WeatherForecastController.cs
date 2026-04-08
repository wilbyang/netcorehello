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
    IValidator<WeatherForecastRequest> validator) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("fixed")]
    public async Task<IActionResult> Get([FromQuery] WeatherForecastRequest request)
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
            return BadRequest(result.Errors.Select(e => e.ErrorMessage));

        return Ok(forecastService.GetForecast(request.Count));
    }
}

