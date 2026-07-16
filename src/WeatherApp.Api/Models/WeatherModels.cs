using System.Text.Json.Serialization;

namespace WeatherApp.Api.Models;

/// <summary>
/// A single city / point on Earth that we track in the "Global Grid".
/// </summary>
public record CityPoint(string Name, string Country, string Continent, double Lat, double Lon);

/// <summary>
/// Normalized weather snapshot returned to the frontend for one location.
/// </summary>
public class WeatherSnapshot
{
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Continent { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
    public double TemperatureC { get; set; }
    public double FeelsLikeC { get; set; }
    public double WindKmh { get; set; }
    public int WeatherCode { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public bool IsDay { get; set; }
    public int Humidity { get; set; }
    public DateTime ObservedAtUtc { get; set; }
}

// ---- Open-Meteo raw response DTOs (only fields we need) ----

public class OpenMeteoResponse
{
    [JsonPropertyName("current")]
    public OpenMeteoCurrent? Current { get; set; }
}

public class OpenMeteoCurrent
{
    [JsonPropertyName("time")]
    public string Time { get; set; } = string.Empty;

    [JsonPropertyName("temperature_2m")]
    public double Temperature2m { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double ApparentTemperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public int RelativeHumidity2m { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed10m { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("is_day")]
    public int IsDay { get; set; }
}

public class GeocodeResponse
{
    [JsonPropertyName("results")]
    public List<GeocodeResult>? Results { get; set; }
}

public class GeocodeResult
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }
}
