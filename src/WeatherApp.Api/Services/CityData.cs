using WeatherApp.Api.Models;

namespace WeatherApp.Api.Services;

/// <summary>
/// A curated set of major cities spanning every continent, used to power the
/// "Global Grid" view so the app can show live weather from around the world
/// without needing to enumerate every point on Earth (which no weather API supports).
/// </summary>
public static class CityData
{
    public static readonly List<CityPoint> World = new()
    {
        // North America
        new("New York", "United States", "North America", 40.7128, -74.0060),
        new("Los Angeles", "United States", "North America", 34.0522, -118.2437),
        new("Chicago", "United States", "North America", 41.8781, -87.6298),
        new("Toronto", "Canada", "North America", 43.6511, -79.3470),
        new("Mexico City", "Mexico", "North America", 19.4326, -99.1332),
        new("Vancouver", "Canada", "North America", 49.2827, -123.1207),

        // South America
        new("Sao Paulo", "Brazil", "South America", -23.5505, -46.6333),
        new("Buenos Aires", "Argentina", "South America", -34.6037, -58.3816),
        new("Bogota", "Colombia", "South America", 4.7110, -74.0721),
        new("Lima", "Peru", "South America", -12.0464, -77.0428),
        new("Santiago", "Chile", "South America", -33.4489, -70.6693),

        // Europe
        new("London", "United Kingdom", "Europe", 51.5074, -0.1278),
        new("Paris", "France", "Europe", 48.8566, 2.3522),
        new("Berlin", "Germany", "Europe", 52.5200, 13.4050),
        new("Madrid", "Spain", "Europe", 40.4168, -3.7038),
        new("Rome", "Italy", "Europe", 41.9028, 12.4964),
        new("Moscow", "Russia", "Europe", 55.7558, 37.6173),
        new("Amsterdam", "Netherlands", "Europe", 52.3676, 4.9041),
        new("Istanbul", "Turkey", "Europe", 41.0082, 28.9784),

        // Africa
        new("Cairo", "Egypt", "Africa", 30.0444, 31.2357),
        new("Lagos", "Nigeria", "Africa", 6.5244, 3.3792),
        new("Nairobi", "Kenya", "Africa", -1.2921, 36.8219),
        new("Johannesburg", "South Africa", "Africa", -26.2041, 28.0473),
        new("Casablanca", "Morocco", "Africa", 33.5731, -7.5898),
        new("Addis Ababa", "Ethiopia", "Africa", 9.0300, 38.7400),

        // Asia
        new("Mumbai", "India", "Asia", 19.0760, 72.8777),
        new("New Delhi", "India", "Asia", 28.6139, 77.2090),
        new("Tokyo", "Japan", "Asia", 35.6762, 139.6503),
        new("Beijing", "China", "Asia", 39.9042, 116.4074),
        new("Shanghai", "China", "Asia", 31.2304, 121.4737),
        new("Seoul", "South Korea", "Asia", 37.5665, 126.9780),
        new("Singapore", "Singapore", "Asia", 1.3521, 103.8198),
        new("Dubai", "United Arab Emirates", "Asia", 25.2048, 55.2708),
        new("Bangkok", "Thailand", "Asia", 13.7563, 100.5018),
        new("Jakarta", "Indonesia", "Asia", -6.2088, 106.8456),

        // Oceania
        new("Sydney", "Australia", "Oceania", -33.8688, 151.2093),
        new("Melbourne", "Australia", "Oceania", -37.8136, 144.9631),
        new("Auckland", "New Zealand", "Oceania", -36.8485, 174.7633),
        new("Perth", "Australia", "Oceania", -31.9505, 115.8605),

        // Antarctica (representative research station)
        new("McMurdo Station", "Antarctica", "Antarctica", -77.8419, 166.6863),
    };
}
