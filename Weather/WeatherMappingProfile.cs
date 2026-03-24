using AutoMapper;
using Weather.Dto;
using Weather.Dto.Response;
using Weather.Integration.WeatherApi.Model;

namespace Weather
{

    public class WeatherMappingProfile : Profile
    {
        public WeatherMappingProfile()
        {
            // WeatherApiResponse -> WeatherResponse
            CreateMap<WeatherApiResponse, WeatherResponse>()
                .ForMember(dest => dest.LocationName,
                    opt => opt.MapFrom(src => src.Location.Name))
                .ForMember(dest => dest.LocalTime,
                    opt => opt.MapFrom(src => src.Location.LocalTime))
                .ForMember(dest => dest.Current,
                    opt => opt.MapFrom(src => src.Current))
                .ForMember(dest => dest.Hourly,
                    opt => opt.MapFrom(src => src.Forecast.ForecastDays.SelectMany(fd => fd.Hour)))
                .ForMember(dest => dest.ForecastDays,
                    opt => opt.MapFrom(src => src.Forecast.ForecastDays));

            // Current
            CreateMap<Current, CurrentWeather>()
                .ForMember(dest => dest.TempC, opt => opt.MapFrom(src => src.TempC))
                .ForMember(dest => dest.FeelsLikeC, opt => opt.MapFrom(src => src.FeelsLikeC))
                .ForMember(dest => dest.ConditionText, opt => opt.MapFrom(src => src.Condition.Text))
                .ForMember(dest => dest.ConditionIcon, opt => opt.MapFrom(src => src.Condition.Icon))
                .ForMember(dest => dest.WindKph, opt => opt.MapFrom(src => src.WindKph))
                .ForMember(dest => dest.Humidity, opt => opt.MapFrom(src => src.Humidity))
                .ForMember(dest => dest.PressureMb, opt => opt.MapFrom(src => src.PressureMb))
                .ForMember(dest => dest.VisibilityKm, opt => opt.MapFrom(src => src.VisibilityKm))
                .ForMember(dest => dest.Uv, opt => opt.MapFrom(src => src.Uv));

            // Hourly
            CreateMap<Hour, HourlyWeather>()
                .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.Time))
                .ForMember(dest => dest.TempC, opt => opt.MapFrom(src => src.TempC))
                .ForMember(dest => dest.ConditionText, opt => opt.MapFrom(src => src.Condition.Text))
                .ForMember(dest => dest.ConditionIcon, opt => opt.MapFrom(src => src.Condition.Icon))
                .ForMember(dest => dest.WindKph, opt => opt.MapFrom(src => src.WindKph))
                .ForMember(dest => dest.ChanceOfRain, opt => opt.MapFrom(src => src.ChanceOfRain));

            // ForecastDay
            CreateMap<Integration.WeatherApi.Model.ForecastDay, Dto.ForecastDay>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date))
                .ForMember(dest => dest.MaxTempC, opt => opt.MapFrom(src => src.Day.MaxTempC))
                .ForMember(dest => dest.MinTempC, opt => opt.MapFrom(src => src.Day.MinTempC))
                .ForMember(dest => dest.ConditionText, opt => opt.MapFrom(src => src.Day.Condition.Text))
                .ForMember(dest => dest.ConditionIcon, opt => opt.MapFrom(src => src.Day.Condition.Icon))
                .ForMember(dest => dest.DailyChanceOfRain, opt => opt.MapFrom(src => src.Day.DailyChanceOfRain));
        }
    }
}
