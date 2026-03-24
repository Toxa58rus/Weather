namespace Weather.Abstractions;

public interface IKeyProvider
{
    /// <summary>
    /// Получить ключ авторизации для WeatherApi
    /// </summary>
    /// <returns></returns>
    string GetWeatherApiAuthorizationKey();
}