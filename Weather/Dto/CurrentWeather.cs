using System.Text.Json.Serialization;

namespace Weather.Dto;

public class CurrentWeather
{
    [JsonPropertyName("tempC")]
    public double TempC { get; set; }

    [JsonPropertyName("feelsLikeC")]
    public double FeelsLikeC { get; set; }

    [JsonPropertyName("conditionText")]
    public string ConditionText { get; set; } = string.Empty;

    [JsonPropertyName("conditionIcon")]
    public string ConditionIcon { get; set; } = string.Empty;

    [JsonPropertyName("windKph")]
    public double WindKph { get; set; }

    [JsonPropertyName("humidity")]
    public int Humidity { get; set; }

    [JsonPropertyName("pressureMb")]
    public int PressureMb { get; set; }

    [JsonPropertyName("visibilityKm")]
    public double VisibilityKm { get; set; }

    [JsonPropertyName("uv")]
    public double Uv { get; set; }
}