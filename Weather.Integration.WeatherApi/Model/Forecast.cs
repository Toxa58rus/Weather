using System.Text.Json.Serialization;

namespace Weather.Integration.WeatherApi.Model;

public class Forecast
{
    [JsonPropertyName("forecastday")]
    public List<ForecastDay> ForecastDays { get; set; } = new();
}

public class ForecastDay
{
    [JsonPropertyName("date")]
    public DateOnly Date { get; set; }

    [JsonPropertyName("date_epoch")]
    public long DateEpoch { get; set; }

    [JsonPropertyName("day")]
    public Day Day { get; set; } = new();

    [JsonPropertyName("astro")]
    public Astro Astro { get; set; } = new();

    [JsonPropertyName("hour")]
    public List<Hour> Hour { get; set; } = new();
}