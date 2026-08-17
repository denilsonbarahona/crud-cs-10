namespace Course1.Models;

using FluentValidation;

public record CreateForecastDTO(
    DateOnly Date,
    int TemperatureC,
    string? Summary
);

public class CreateForecastValidator : AbstractValidator<CreateForecastDTO>
{
    public CreateForecastValidator()
    {
        RuleFor(x => x.Date)
        .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
        .WithMessage("Date must be today or future");

        RuleFor(x => x.TemperatureC)
        .InclusiveBetween(-90, 120)
        .WithMessage("Temperature must be between -90 to 120 C");

        RuleFor(x => x.Summary)
        .MaximumLength(500)
        .WithMessage("The summary must be a 500 length");
    }
}