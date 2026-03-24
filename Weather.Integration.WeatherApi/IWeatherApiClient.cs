using Refit;
using System.Globalization;
using Weather.Integration.WeatherApi.Model;

namespace Weather.Integration.WeatherApi;

public interface IWeatherApiClient
{
    [Get("/v1/forecast.json")]
    Task<ApiResponse<WeatherApiResponse?>> GetWeatherForecast([Query] ForecastRequest request);
}

public class ForecastRequest
{
    [AliasAs("key")]
    public string Key { get; set; }

    public double Latitude {private get; set; }
    public double Longitude { private get; set; }

    [AliasAs("q")]
    public string Query => $"{Latitude.ToString(CultureInfo.InvariantCulture)},{Longitude.ToString(CultureInfo.InvariantCulture)}";

    [AliasAs("days")]
    public int Days { get; set; }
}