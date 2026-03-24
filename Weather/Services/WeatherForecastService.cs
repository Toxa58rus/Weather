using Weather.Abstractions;
using Weather.Integration.WeatherApi;
using Weather.Integration.WeatherApi.Model;

namespace Weather.Services;

public class WeatherForecastService : IWeatherForecastService
{
    private readonly IWeatherApiClient _weatherApiClient;
    private readonly IKeyProvider _keyProvider;
    private readonly IGeoProvider _geoProvider;

    public WeatherForecastService(IWeatherApiClient weatherApiClient, IKeyProvider keyProvider, IGeoProvider geoProvider)
    {
        _weatherApiClient = weatherApiClient;
        _keyProvider = keyProvider;
        _geoProvider = geoProvider;
    }
    public async Task<WeatherApiResponse?> GetWeatherForecastForSeveralDays(int days)
    {
        var geoData = _geoProvider.GetCurrentLocationCoordinate();

        var responseWeatherForecast = await _weatherApiClient.GetWeatherForecast(
            new ForecastRequest()
            {
                Key = _keyProvider.GetWeatherApiAuthorizationKey(),
                Days = days,
                Longitude = geoData.Longitude,
                Latitude = geoData.Latitude
            });

        if (responseWeatherForecast.IsSuccessful)
        {
            return FilterFutureHours(responseWeatherForecast.Content);
        }
        
        return null;
    }

    private static  WeatherApiResponse? FilterFutureHours(WeatherApiResponse? data)
    {
        if (data?.Forecast?.ForecastDays == null)
            return null;
        
        var localTime = data.Location.LocalTime;

        foreach (var item in data.Forecast.ForecastDays)
        {
            item.Hour = item.Hour.Where(x => x.Time >= localTime).ToList();
        }

        return data;
    }
}