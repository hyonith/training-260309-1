using TodoApi.Models;

namespace TodoApi.Services;

public interface IWeatherService
{
    Task<WeatherResponse> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);
}
