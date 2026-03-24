using System.Text.Json.Serialization;

namespace Weather.Dto;

public class HourlyWeather
{
    [JsonPropertyName("time")]
    public DateTimeOffset Time { get; set; }

    [JsonPropertyName("tempC")]
    public double TempC { get; set; }

    [JsonPropertyName("conditionText")]
    public string ConditionText { get; set; } = string.Empty;

    [JsonPropertyName("conditionIcon")]
    public string ConditionIcon { get; set; } = string.Empty;

    [JsonPropertyName("windKph")]
    public double WindKph { get; set; }

    [JsonPropertyName("chanceOfRain")]
    public int ChanceOfRain { get; set; }
}