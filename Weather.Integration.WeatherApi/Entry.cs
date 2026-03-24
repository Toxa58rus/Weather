using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Refit;

namespace Weather.Integration.WeatherApi
{
    public static class Entry
    {
        /// <summary>
        /// Регистрация зависимостей для интеграции с WeatherApi
        /// </summary>
        /// <param name="serviceCollection">serviceCollection</param>
        /// <returns>IServiceCollection</returns>
        public static IServiceCollection AddIntegrationWeatherApi(this IServiceCollection serviceCollection, IConfiguration config)
        {
            var refitSettings = new RefitSettings
            {
                ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                })
            };

            var weatherApiBaseUrl = new Uri(config["WeatherApiBaseUrl"]);
            serviceCollection
                .AddRefitClient<IWeatherApiClient>(refitSettings)
                .ConfigureHttpClient(c => c.BaseAddress = weatherApiBaseUrl);

            return serviceCollection;
        }

    }
}