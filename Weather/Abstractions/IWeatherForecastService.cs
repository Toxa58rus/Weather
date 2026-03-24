using Weather.Dto.Response;
using Weather.Integration.WeatherApi.Model;

namespace Weather.Abstractions;

public interface IWeatherForecastService
{
    /// <summary>
    /// Получить данные о погоде на несколько дней 
    /// </summary>
    /// <param name="days">Количество дней</param>
    /// <returns></returns>
    Task<WeatherApiResponse?> GetWeatherForecastForSeveralDays(int days);
}