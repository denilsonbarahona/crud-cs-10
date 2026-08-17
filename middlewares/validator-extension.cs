namespace Course1.Middlewares;

using Course1.Models;
using FluentValidation;

public static class ValidatorExtension
{
    public static IServiceCollection AddValidator(
        this IServiceCollection services
    )
    {
        services.AddValidatorsFromAssemblyContaining<CreateForecastValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
        services.AddValidatorsFromAssemblyContaining<LoginUserValidator>();
        return services;
    }
}