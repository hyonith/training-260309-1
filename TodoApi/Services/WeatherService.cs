using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TodoApi.Models;

namespace TodoApi.Services;

public class WeatherService : IWeatherService
{
    private const string GeocodingBaseUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastBaseUrl = "https://api.open-meteo.com/v1/forecast";

    private static readonly Dictionary<int, string> WeatherCodeMap = new()
    {
        [0] = "Clear sky",
        [1] = "Mainly clear",
        [2] = "Partly cloudy",
        [3] = "Overcast",
        [45] = "Fog",
        [48] = "Depositing rime fog",
        [51] = "Light drizzle",
        [53] = "Moderate drizzle",
        [55] = "Dense drizzle",
        [61] = "Slight rain",
        [63] = "Moderate rain",
        [65] = "Heavy rain",
        [71] = "Slight snow fall",
        [73] = "Moderate snow fall",
        [75] = "Heavy snow fall",
        [80] = "Rain showers",
        [81] = "Moderate rain showers",
        [82] = "Violent rain showers",
        [95] = "Thunderstorm"
    };

    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherResponse> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City is required.", nameof(city));
        }

        GeocodingResponse? geocoding = await _httpClient.GetFromJsonAsync<GeocodingResponse>(
            $"{GeocodingBaseUrl}?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json",
            cancellationToken);

        GeocodingResult? location = geocoding?.Results?.FirstOrDefault();
        if (location is null)
        {
            throw new InvalidOperationException($"Cannot find city '{city}'.");
        }

        ForecastResponse? forecast = await _httpClient.GetFromJsonAsync<ForecastResponse>(
            $"{ForecastBaseUrl}?latitude={location.Latitude}&longitude={location.Longitude}&current=temperature_2m,weather_code&daily=weather_code&timezone=auto",
            cancellationToken);

        if (forecast?.Current is null || forecast.Daily?.WeatherCodes is null || forecast.Daily.WeatherCodes.Count < 2)
        {
            throw new InvalidOperationException("Weather API returned incomplete data.");
        }

        int currentCode = forecast.Current.WeatherCode;
        int todayCode = forecast.Daily.WeatherCodes[0];
        int tomorrowCode = forecast.Daily.WeatherCodes[1];

        return new WeatherResponse
        {
            Location = location.Name,
            WeatherDescription = DescribeCode(currentCode),
            TodayForecast = DescribeCode(todayCode),
            TomorrowForecast = DescribeCode(tomorrowCode)
        };
    }

    private static string DescribeCode(int code)
    {
        return WeatherCodeMap.TryGetValue(code, out string? description)
            ? description
            : $"Unknown weather code ({code})";
    }

    private sealed class GeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodingResult>? Results { get; set; }
    }

    private sealed class GeocodingResult
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }

    private sealed class ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; set; }

        [JsonPropertyName("daily")]
        public DailyWeather? Daily { get; set; }
    }

    private sealed class CurrentWeather
    {
        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }
    }

    private sealed class DailyWeather
    {
        [JsonPropertyName("weather_code")]
        public List<int>? WeatherCodes { get; set; }
    }
}
