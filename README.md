# 🌍 Skyline — Global Weather Station

A full-stack **.NET 8 (ASP.NET Core Web API)** weather forecasting app with a live,
custom-built dashboard UI. It fetches **real, current weather for any city on Earth**
via the free [Open-Meteo](https://open-meteo.com) API (no API key required), and ships
with a "Station Board" that shows live conditions for **40+ cities across all seven
continents** at once — the closest practical way to show "weather for the whole world"
in one screen (no API on Earth streams weather for literally every coordinate at once).

---

## ✨ Features

- **Search any city** on Earth (geocoded via Open-Meteo's geocoding API) and get live
  temperature, feels-like, humidity, wind speed, and condition.
- **Global Station Board** — one API call fans out to 40+ major cities spanning North
  America, South America, Europe, Africa, Asia, Oceania, and Antarctica, all fetched
  concurrently.
- **Continent filters** to slice the board down to one region.
- **Custom coordinate lookup** endpoint — pass any raw latitude/longitude on the planet.
- Dashboard UI with a **dynamic "sky gradient"** per card that shifts based on the
  actual weather condition and day/night state at that location.
- Zero paid API keys — Open-Meteo is free and unauthenticated.

---

## 🧱 Tech Stack

| Layer      | Technology                                   |
|------------|-----------------------------------------------|
| Backend    | ASP.NET Core 8 Web API (C#)                    |
| Weather data | [Open-Meteo](https://open-meteo.com) REST API |
| Frontend   | HTML5 + CSS3 + vanilla JavaScript (served as static files by ASP.NET Core) |
| Fonts      | Space Grotesk, Inter, IBM Plex Mono            |

No database, no frontend build step, no npm required — just the .NET SDK.

---

## 📁 Project Structure

```
WeatherForecastApp/
├── WeatherForecastApp.sln
├── README.md
└── src/
    └── WeatherApp.Api/
        ├── WeatherApp.Api.csproj
        ├── Program.cs                     # App bootstrap, CORS, static files, routing
        ├── appsettings.json
        ├── Controllers/
        │   └── WeatherController.cs       # /api/weather endpoints
        ├── Models/
        │   └── WeatherModels.cs           # DTOs + Open-Meteo response models
        ├── Services/
        │   ├── WeatherService.cs          # Calls Open-Meteo, maps weather codes
        │   └── CityData.cs                # Curated list of 40+ global cities
        ├── Properties/
        │   └── launchSettings.json
        └── wwwroot/                       # Frontend (served automatically)
            ├── index.html
            ├── css/style.css
            └── js/app.js
```

---

## ▶️ How to Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- Internet connection (the app fetches live data from Open-Meteo at runtime)

### Steps

```bash
# 1. Unzip and go into the project
cd WeatherForecastApp

# 2. Restore & run the API (this also serves the frontend UI)
cd src/WeatherApp.Api
dotnet restore
dotnet run
```

The console will print a URL, typically:

```
Now listening on: http://localhost:5080
```

Open that URL in your browser — the dashboard loads automatically and fetches
live weather for every station on the board, plus lets you search any city.

> Swagger/OpenAPI docs are available at `http://localhost:5080/swagger` in the
> Development environment, if you want to test the API endpoints directly.

---

## 🔌 API Endpoints

| Method | Endpoint                              | Description                                      |
|--------|----------------------------------------|---------------------------------------------------|
| GET    | `/api/weather/city?name={city}`        | Look up current weather by city name (geocoded)   |
| GET    | `/api/weather/coords?lat={lat}&lon={lon}` | Current weather for any raw lat/lon on Earth   |
| GET    | `/api/weather/world`                   | Live weather for the full curated global grid     |

**Example:**
```
GET /api/weather/city?name=Nerul
GET /api/weather/coords?lat=19.0330&lon=73.0297
GET /api/weather/world
```

---

## 🌐 About "fetching weather for all of Earth"

No weather provider (free or paid) exposes a single endpoint that returns live
readings for *every point* on the planet — the data volume would be infinite.
Instead, this app takes the practical, industry-standard approach used by real
weather dashboards: a representative global network of **stations** (major
cities on every continent, including a research-station stand-in for
Antarctica), fetched **live and concurrently** on every page load, plus an
open search box and a raw lat/lon endpoint so you can query *any* coordinate
on Earth on demand.

---

## 🛠️ Customize

- **Add more cities:** edit `Services/CityData.cs` and add entries to the
  `World` list — no other code changes needed.
- **Change refresh behavior:** the board fetches once on page load; add a
  `setInterval` in `js/app.js` around `loadWorldGrid()` for auto-refresh.
- **Deploy:** this is a standard ASP.NET Core app — publish with
  `dotnet publish -c Release` and host on Azure App Service, IIS, a Linux VM,
  or inside a container.

---

## 📄 License

Free to use, modify, and extend for personal or commercial projects.
