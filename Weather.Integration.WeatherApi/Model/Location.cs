using System.Text.Json.Serialization;
using Weather.Integration.WeatherApi.Utils;

namespace Weather.Integration.WeatherApi.Model;

public class Location
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("lat")]
    public double Lat { get; set; }

    [JsonPropertyName("lon")]
    public double Lon { get; set; }

    [JsonPropertyName("tz_id")]
    public string TimeZoneId { get; set; } = string.Empty;

    [JsonPropertyName("localtime_epoch")]
    public long LocalTimeEpoch { get; set; }

    [JsonPropertyName("localtime")]
    [JsonConverter(typeof(CustomDateTimeConverter))]
    public DateTime LocalTime { get; set; }
}