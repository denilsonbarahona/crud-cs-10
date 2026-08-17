
namespace Course1.Endpoints;

using Course1.Filter;
using Course1.Models;
using Course1.Services;

public static class WeatherEndpoints
{
    public static void MapWeatherEndpoints(this WebApplication app)
    {
        app.MapGet("/weatherforecast", async (IWeatherServices services) =>
        {
            var forecasts = await services.GetForecastsAsync();
            return Results.Ok(forecasts);
        }).RequireAuthorization().WithName("GetWeatherForecast");

        app.MapPost("/weatherforecast", async (IWeatherServices services, CreateForecastDTO data) =>
        {
            var forecastId = await services.CreateForecastAsync(data);
            return Results.Created($"/weatherforecast/{forecastId}", new { id = forecastId });
        }).RequireAuthorization().AddEndpointFilter<ValidationFilter<CreateForecastDTO>>().WithName("CreateWeather");

        app.MapGet("/weatherforecast/{id}", async (IWeatherServices services, Guid id) =>
        {
            var forecast = await services.GetForecastByIdAsync(id);
            if (forecast == null)
            {
                return Results.NotFound(new { message = "id not found" });
            }
            return Results.Ok(forecast);
        }).RequireAuthorization().WithName("GetWeatherForecastById");

    }
}