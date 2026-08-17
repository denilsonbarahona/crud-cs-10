using Course1.Data;
using Course1.Models;
using Microsoft.EntityFrameworkCore;

namespace Course1.Services;

public class WeatherServices(AppDbContextSQL _db) : IWeatherServices
{
    public async Task<WeatherForecast?> GetForecastByIdAsync(Guid id)
    {
        return await _db.WeatherForecasts.FindAsync(id);
    }

    public async Task<IEnumerable<WeatherForecast>> GetForecastsAsync()
    {
        return await _db.WeatherForecasts.ToListAsync();
    }

    public async Task<Guid> CreateForecastAsync(CreateForecastDTO data)
    {
        var forecast = new WeatherForecast { Date = data.Date, Summary = data.Summary, TemperatureC = data.TemperatureC };
        _db.WeatherForecasts.Add(forecast);
        await _db.SaveChangesAsync();
        return forecast.Id;
    }
}