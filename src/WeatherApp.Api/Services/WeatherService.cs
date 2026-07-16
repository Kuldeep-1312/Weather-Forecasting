using System.Net.Http.Json;
using WeatherApp.Api.Models;

namespace WeatherApp.Api.Services;

public interface IWeatherService
{
    Task<WeatherSnapshot?> GetByCoordsAsync(double lat, double lon, string city, string country, string continent, CancellationToken ct = default);
    Task<WeatherSnapshot?> GetByCityNameAsync(string cityName, CancellationToken ct = default);
    Task<List<WeatherSnapshot>> GetWorldGridAsync(CancellationToken ct = default);
}

public class WeatherService : IWeatherService
{
    private readonly HttpClient _http;
    private readonly ILogger<WeatherService> _logger;

    private const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";
    private const string GeocodeUrl = "https://geocoding-api.open-meteo.com/v1/search";

    public WeatherService(HttpClient http, ILogger<WeatherService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<WeatherSnapshot?> GetByCoordsAsync(double lat, double lon, string city, string country, string continent, CancellationToken ct = default)
    {
        var url = $"{ForecastUrl}?latitude={lat}&longitude={lon}" +
                   "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code,is_day" +
                   "&timezone=auto";

        try
        {
            var data = await _http.GetFromJsonAsync<OpenMeteoResponse>(url, ct);
            if (data?.Current is null) return null;

            var (condition, icon) = WeatherCodeMap.Describe(data.Current.WeatherCode, data.Current.IsDay == 1);

            return new WeatherSnapshot
            {
                City = city,
                Country = country,
                Continent = continent,
                Lat = lat,
                Lon = lon,
                TemperatureC = Math.Round(data.Current.Temperature2m, 1),
                FeelsLikeC = Math.Round(data.Current.ApparentTemperature, 1),
                WindKmh = Math.Round(data.Current.WindSpeed10m, 1),
                WeatherCode = data.Current.WeatherCode,
                Condition = condition,
                Icon = icon,
                IsDay = data.Current.IsDay == 1,
                Humidity = data.Current.RelativeHumidity2m,
                ObservedAtUtc = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch weather for {City}", city);
            return null;
        }
    }

    public async Task<WeatherSnapshot?> GetByCityNameAsync(string cityName, CancellationToken ct = default)
    {
        var geoUrl = $"{GeocodeUrl}?name={Uri.EscapeDataString(cityName)}&count=1&language=en&format=json";
        var geo = await _http.GetFromJsonAsync<GeocodeResponse>(geoUrl, ct);
        var match = geo?.Results?.FirstOrDefault();
        if (match is null) return null;

        return await GetByCoordsAsync(match.Latitude, match.Longitude, match.Name, match.Country, "", ct);
    }

    public async Task<List<WeatherSnapshot>> GetWorldGridAsync(CancellationToken ct = default)
    {
        var tasks = CityData.World.Select(c =>
            GetByCoordsAsync(c.Lat, c.Lon, c.Name, c.Country, c.Continent, ct));

        var results = await Task.WhenAll(tasks);
        return results.Where(r => r is not null).Select(r => r!).ToList();
    }
}

/// <summary>
/// Maps Open-Meteo's WMO weather codes to human-readable conditions and emoji icons.
/// </summary>
public static class WeatherCodeMap
{
    public static (string Condition, string Icon) Describe(int code, bool isDay)
    {
        return code switch
        {
            0 => ("Clear Sky", isDay ? "☀️" : "🌙"),
            1 => ("Mainly Clear", isDay ? "🌤️" : "🌙"),
            2 => ("Partly Cloudy", "⛅"),
            3 => ("Overcast", "☁️"),
            45 or 48 => ("Fog", "🌫️"),
            51 or 53 or 55 => ("Drizzle", "🌦️"),
            56 or 57 => ("Freezing Drizzle", "🌧️"),
            61 or 63 or 65 => ("Rain", "🌧️"),
            66 or 67 => ("Freezing Rain", "🌧️"),
            71 or 73 or 75 => ("Snow", "❄️"),
            77 => ("Snow Grains", "❄️"),
            80 or 81 or 82 => ("Rain Showers", "🌦️"),
            85 or 86 => ("Snow Showers", "🌨️"),
            95 => ("Thunderstorm", "⛈️"),
            96 or 99 => ("Thunderstorm w/ Hail", "⛈️"),
            _ => ("Unknown", "🌡️")
        };
    }
}
