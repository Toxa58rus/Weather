using System.Text.Json.Serialization;

namespace Weather.Dto;

public class ForecastDay
{
    [JsonPropertyName("date")]
    public DateOnly Date { get; set; }

    [JsonPropertyName("maxTempC")]
    public double MaxTempC { get; set; }

    [JsonPropertyName("minTempC")]
    public double MinTempC { get; set; }

    [JsonPropertyName("conditionText")]
    public string ConditionText { get; set; } = string.Empty;

    [JsonPropertyName("conditionIcon")]
    public string ConditionIcon { get; set; } = string.Empty;

    [JsonPropertyName("dailyChanceOfRain")]
    public int DailyChanceOfRain { get; set; }
}