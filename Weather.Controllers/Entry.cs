using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Weather.Controllers.Api;

namespace Weather.Controllers
{
    public static class Entry
    {
        /// <summary>
        /// Добавление API приложения
        /// </summary>
        /// <param name="builder">IMvcBuilder</param>
        /// <returns>IMvcBuilder</returns>
        public static IMvcBuilder AddApi(this IMvcBuilder builder)
        {
            return builder
                .AddApplicationPart(Assembly.GetAssembly(typeof(WeatherController)));
        }
    }
}
