using FluentValidation;
using hello3.Models;

namespace hello3.Validators;

public class HistoryRequestValidator : AbstractValidator<HistoryRequest>
{
    public HistoryRequestValidator()
    {
        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("'To' must be greater than or equal to 'From'.");
    }
}
