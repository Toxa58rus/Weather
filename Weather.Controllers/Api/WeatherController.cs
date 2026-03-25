using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Weather.Abstractions;
using Weather.Dto.Response;

namespace Weather.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherForecastService _weatherForecastService;
    private readonly IMapper _mapper;

    public WeatherController(IWeatherForecastService weatherForecastService, IMapper mapper)
    {
        _weatherForecastService = weatherForecastService;
        _mapper = mapper;
    }

    /// <summary>
    /// Проставить статус заявки в БД
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(typeof(WeatherResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApplicationStatusPost([FromQuery] int? days)
    {
        var weatherForecastInfo = await _weatherForecastService.GetWeatherForecastForSeveralDays(days ?? 1);

        if (weatherForecastInfo == null)
        {
            return BadRequest();
        }

        var data = _mapper.Map<WeatherResponse>(weatherForecastInfo);
        return Ok(data);
    }

}

