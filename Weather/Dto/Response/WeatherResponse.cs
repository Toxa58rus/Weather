using System.Text.Json.Serialization;

namespace Weather.Dto.Response;

public class WeatherResponse
{
    [JsonPropertyName("locationName")]
    public string LocationName { get; set; } = string.Empty;

    [JsonPropertyName("localTime")]
    public DateTimeOffset LocalTime { get; set; }

    [JsonPropertyName("current")]
    public CurrentWeather Current { get; set; } = new();

    [JsonPropertyName("hourly")]
    public List<HourlyWeather> Hourly { get; set; } = new();

    [JsonPropertyName("forecastDays")]
    public List<ForecastDay> ForecastDays { get; set; } = new();
}