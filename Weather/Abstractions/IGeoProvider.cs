using Weather.Models;

namespace Weather.Abstractions;

public interface IGeoProvider
{
    /// <summary>
    /// Получить текущие координаты
    /// </summary>
    /// <returns></returns>
    Coordinates GetCurrentLocationCoordinate();
}