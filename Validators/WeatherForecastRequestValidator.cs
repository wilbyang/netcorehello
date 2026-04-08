using FluentValidation;
using hello3.Models;

namespace hello3.Validators;

public class WeatherForecastRequestValidator : AbstractValidator<WeatherForecastRequest>
{
    public WeatherForecastRequestValidator()
    {
        RuleFor(x => x.Count)
            .InclusiveBetween(1, 3)
            .WithMessage("Count must be between 1 and 3.");
    }
}
