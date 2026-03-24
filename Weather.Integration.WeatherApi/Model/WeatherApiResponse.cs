using System.Text.Json.Serialization;

namespace Weather.Integration.WeatherApi.Model;

public class WeatherApiResponse
{
    [JsonPropertyName("location")]
    public Location Location { get; set; } = new();

    [JsonPropertyName("current")]
    public Current Current { get; set; } = new();

    [JsonPropertyName("forecast")]
    public Forecast Forecast { get; set; } = new();
}