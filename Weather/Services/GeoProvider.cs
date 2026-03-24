using Weather.Abstractions;
using Weather.Models;

namespace Weather.Services;

/// <summary>
/// Mock до дальнейшего развития
/// </summary>
public class GeoProvider : IGeoProvider
{
    public Coordinates GetCurrentLocationCoordinate()
    {
        return new Coordinates(55.753960d, 37.620393d);
    }
}