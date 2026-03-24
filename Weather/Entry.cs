using Microsoft.Extensions.DependencyInjection;
using Weather.Abstractions;
using Weather.Services;

namespace Weather
{
    public static class Entry
    {
        /// <summary>
        /// Регистрация зависимостей уровня бизнес-логики
        /// </summary>
        /// <param name="serviceCollection">serviceCollection</param>
        /// <returns>IServiceCollection</returns>
        public static IServiceCollection AddDomain(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddAutoMapper(
                opt => opt.AddProfile(new WeatherMappingProfile()));

            serviceCollection.AddSingleton<IWeatherForecastService, WeatherForecastService>();
            serviceCollection.AddSingleton<IKeyProvider, KeyProvider>();
            serviceCollection.AddSingleton<IGeoProvider, GeoProvider>();
            return serviceCollection;
        }

    }
}