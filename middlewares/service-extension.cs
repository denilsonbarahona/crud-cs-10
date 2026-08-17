namespace Course1.Middlewares;

using Course1.Auth;
using Course1.Encrypt;
using Course1.Services;

public static class ServiceExtension
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services
    )
    {
        services.AddScoped<IWeatherServices, WeatherServices>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEncrypt, BCryptHash>();
        services.AddScoped<IJwtGenerator, JwtGenerator>();
        return services;
    }
}