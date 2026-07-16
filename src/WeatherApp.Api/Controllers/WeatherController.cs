using Microsoft.AspNetCore.Mvc;
using WeatherApp.Api.Services;

namespace WeatherApp.Api.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    /// <summary>
    /// GET /api/weather/city?name=London
    /// Looks up a city by name (geocoded) and returns its current weather.
    /// </summary>
    [HttpGet("city")]
    public async Task<IActionResult> GetByCity([FromQuery] string name, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { error = "Query parameter 'name' is required." });

        var result = await _weatherService.GetByCityNameAsync(name, ct);
        if (result is null)
            return NotFound(new { error = $"Could not find weather for '{name}'." });

        return Ok(result);
    }

    /// <summary>
    /// GET /api/weather/coords?lat=19.07&lon=72.87
    /// Returns current weather for any raw latitude/longitude on Earth.
    /// </summary>
    [HttpGet("coords")]
    public async Task<IActionResult> GetByCoords([FromQuery] double lat, [FromQuery] double lon, CancellationToken ct)
    {
        var result = await _weatherService.GetByCoordsAsync(lat, lon, "Custom Location", "", "", ct);
        if (result is null)
            return NotFound(new { error = "Could not fetch weather for the given coordinates." });

        return Ok(result);
    }

    /// <summary>
    /// GET /api/weather/world
    /// Returns live current weather for a curated grid of major cities
    /// spanning every continent on Earth.
    /// </summary>
    [HttpGet("world")]
    public async Task<IActionResult> GetWorldGrid(CancellationToken ct)
    {
        var result = await _weatherService.GetWorldGridAsync(ct);
        return Ok(result);
    }
}
