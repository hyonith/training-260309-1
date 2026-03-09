namespace TodoApi.Models
{
    public class WeatherForecast
    {
        public int Id { get; set; }

        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }

        public string? City { get; set; }

        // 行政區域
        public string? District { get; set; }

        public WeatherForecast(DateOnly date, int temperatureC, string? summary)
        {    
            Date = date;
            TemperatureC = temperatureC;
            Summary = summary;
        }

        public override string ToString()
        {
            return $"城市: {City}, 行政區: {District}, 溫度: {TemperatureC}°C";
        }
    }
}