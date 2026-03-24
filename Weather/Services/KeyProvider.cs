
using Weather.Abstractions;

namespace Weather.Services
{
    /// <summary>
    /// Mock до дальнейшего развития
    /// </summary>
    public class KeyProvider : IKeyProvider
    {
        public string GetWeatherApiAuthorizationKey()
        {
            return "fa8b3df74d4042b9aa7135114252304";
        }
    }
}
