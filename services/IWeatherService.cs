using Course1.Models;

namespace Course1.Services;

interface IWeatherServices
{
    Task<IEnumerable<WeatherForecast>> GetForecastsAsync();
    Task<WeatherForecast?> GetForecastByIdAsync(Guid id);
    Task<Guid> CreateForecastAsync(CreateForecastDTO data);
}