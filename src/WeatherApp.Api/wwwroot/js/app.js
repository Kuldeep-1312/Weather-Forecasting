// ---------- Config ----------
const API_BASE = "/api/weather";

// ---------- Sky gradients: signature visual per condition / day-night ----------
function skyGradient(code, isDay) {
  // Clear
  if (code === 0 || code === 1) {
    return isDay
      ? "linear-gradient(160deg, #2c4a7a 0%, #F2A65A 120%)"
      : "linear-gradient(160deg, #0B1220 0%, #1C2740 60%, #3FA7A0 140%)";
  }
  // Partly cloudy / overcast
  if (code === 2 || code === 3) {
    return isDay
      ? "linear-gradient(160deg, #2f3d5c 0%, #6b7fa3 130%)"
      : "linear-gradient(160deg, #0B1220 0%, #253355 130%)";
  }
  // Fog
  if (code === 45 || code === 48) {
    return "linear-gradient(160deg, #2a3244 0%, #5a647a 130%)";
  }
  // Drizzle / rain
  if ([51,53,55,56,57,61,63,65,66,67,80,81,82].includes(code)) {
    return "linear-gradient(160deg, #16283a 0%, #3FA7A0 150%)";
  }
  // Snow
  if ([71,73,75,77,85,86].includes(code)) {
    return "linear-gradient(160deg, #22314f 0%, #9fb4d6 150%)";
  }
  // Thunderstorm
  if ([95,96,99].includes(code)) {
    return "linear-gradient(160deg, #1a1030 0%, #E9573F 160%)";
  }
  return "linear-gradient(160deg, #1C2740, #111A2E)";
}

// ---------- Clock ----------
function tickClock() {
  const el = document.getElementById("utcClock");
  const now = new Date();
  el.textContent = now.toUTCString().split(" ")[4] + " UTC";
}
setInterval(tickClock, 1000);
tickClock();

// ---------- Card rendering ----------
function buildCard(w, index) {
  const card = document.createElement("div");
  card.className = "city-card";
  card.style.animationDelay = `${Math.min(index * 35, 600)}ms`;
  card.style.setProperty("--sky-gradient", skyGradient(w.weatherCode, w.isDay));

  card.innerHTML = `
    <div class="card-top">
      <div>
        <p class="city-name">${w.city}</p>
        <p class="city-meta">${w.country || "&mdash;"}${w.continent ? " &middot; " + w.continent : ""}</p>
      </div>
      <div class="icon">${w.icon}</div>
    </div>
    <div>
      <div class="temp-row">
        <span class="temp">${Math.round(w.temperatureC)}&deg;</span>
        <span class="condition">${w.condition}</span>
      </div>
      <div class="stat-row">
        <span>FEELS ${Math.round(w.feelsLikeC)}&deg;</span>
        <span>WIND ${Math.round(w.windKmh)} KM/H</span>
        <span>HUM ${w.humidity}%</span>
      </div>
    </div>
  `;
  return card;
}

// ---------- State ----------
let allReadings = [];
let activeContinent = "all";

function renderGrid() {
  const grid = document.getElementById("cityGrid");
  grid.innerHTML = "";
  const filtered = activeContinent === "all"
    ? allReadings
    : allReadings.filter(w => w.continent === activeContinent);

  if (filtered.length === 0) {
    grid.innerHTML = `<p class="no-results">No stations found for this region.</p>`;
    return;
  }
  filtered.forEach((w, i) => grid.appendChild(buildCard(w, i)));
}

// ---------- Load world grid ----------
async function loadWorldGrid() {
  const loading = document.getElementById("loadingState");
  loading.style.display = "flex";
  try {
    const res = await fetch(`${API_BASE}/world`);
    if (!res.ok) throw new Error("Failed to load station board.");
    allReadings = await res.json();
    document.getElementById("cityCount").textContent = allReadings.length;
    renderGrid();
  } catch (err) {
    document.getElementById("cityGrid").innerHTML =
      `<p class="no-results">Couldn't reach the weather station right now. Is the API running? (${err.message})</p>`;
  } finally {
    loading.style.display = "none";
  }
}

// ---------- Continent filters ----------
document.getElementById("continentFilters").addEventListener("click", (e) => {
  const btn = e.target.closest(".filter-chip");
  if (!btn) return;
  document.querySelectorAll(".filter-chip").forEach(c => c.classList.remove("active"));
  btn.classList.add("active");
  activeContinent = btn.dataset.continent;
  renderGrid();
});

// ---------- Search ----------
document.getElementById("searchForm").addEventListener("submit", async (e) => {
  e.preventDefault();
  const input = document.getElementById("searchInput");
  const resultBox = document.getElementById("searchResult");
  const query = input.value.trim();
  if (!query) return;

  resultBox.innerHTML = `<p class="no-results">Searching&hellip;</p>`;
  try {
    const res = await fetch(`${API_BASE}/city?name=${encodeURIComponent(query)}`);
    if (!res.ok) {
      resultBox.innerHTML = `<p class="no-results">No station found for "${query}".</p>`;
      return;
    }
    const w = await res.json();
    resultBox.innerHTML = "";
    resultBox.appendChild(buildCard(w, 0));
  } catch (err) {
    resultBox.innerHTML = `<p class="no-results">Search failed: ${err.message}</p>`;
  }
});

// ---------- Init ----------
loadWorldGrid();
