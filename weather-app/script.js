document.getElementById('searchButton').addEventListener('click', fetchWeather);

document.getElementById('cityInput').addEventListener('keypress', function(e) {
    if (e.key === 'Enter') {
        fetchWeather();
    }
});

function fetchWeather() {
    const city = document.getElementById('cityInput').value.trim();
    const loadingDiv = document.getElementById('loading');
    const weatherDiv = document.getElementById('weatherDisplay');

    if (!city) {        //dont run API if input is empty
        alert("Please enter a city name!");
        return;
    }

    //visible loading indicator
    loadingDiv.classList.remove("hidden");
    weatherDiv.classList.add("hidden");

    //API
    getWeather(city)
        .then(data => {
            loadingDiv.classList.add("hidden");
            if (data.cod !== 200) {
                weatherDiv.innerHTML = `<p> City not found</p>`;
                weatherDiv.classList.remove("hidden");
                return;
            }

            //Dynamic background
            const weatherMain = data.weather[0].main;

            if (weatherMain === "Clear") {
                document.body.style.background = "linear-gradient(135deg, #fceabb, #f8b500";
            }

            else if (weatherMain === "Clouds") {
                document.body.style.background = "linear-gradient(135deg, #bdc3c7, #2c3e50";
            }

            else if (weatherMain === "Rain") {
                document.body.style.background = "linear-gradient(135deg, #4e54c8, #8f94fb";
            }

            else if (weatherMain === "Snow") {
                document.body.style.background = "linear-gradient(135deg, #e6dada, #274046";
            }

            else if (weatherMain === "Thunderstorm") {
                document.body.style.background = "linear-gradient(135deg, #141e30, #243b55";
            }

            else {
                document.body.style.background = "linear-gradient(135deg, #5f9cff, #6dd5ed";
            }

            const icon = data.weather[0].icon;

            weatherDiv.innerHTML = `
                <h2>${data.name}</h2>
                <img src="https://openweathermap.org/img/wn/${icon}@2x.png" />
                <p><strong>${data.main.temp}°C</strong></p>
                <p>Condition: ${weatherMain}</p>
                <p>${data.weather[0].description}</p>
                <p> Humidity: ${data.main.humidity}%</p>
                <p> Wind: ${data.wind.speed} m/s</p>
            `;

            weatherDiv.classList.remove("hidden");
        })
        .catch(() => {
            loadingDiv.classList.add("hidden");
            weatherDiv.innerHTML = `<p> Something went wrong</p>`;
            weatherDiv.classList.remove("hidden");
        });
}

//Open-Meteo needs no API key, so nothing secret is published
//Step 1: turn the city name into coordinates. Step 2: get its current weather
async function getWeather(city) {
    const place = await getJson(`https://geocoding-api.open-meteo.com/v1/search?name=${encodeURIComponent(city)}&count=1`);
    if (!place.results) return { cod: 404 };

    const { name, latitude, longitude } = place.results[0];
    const { current } = await getJson(`https://api.open-meteo.com/v1/forecast?latitude=${latitude}&longitude=${longitude}&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m,is_day&wind_speed_unit=ms`);
    const [main, description, icon] = describeWeather(current.weather_code);

    return {
        cod: 200,
        name: name,
        main: { temp: current.temperature_2m, humidity: current.relative_humidity_2m },
        wind: { speed: current.wind_speed_10m },
        weather: [{ main, description, icon: icon + (current.is_day ? "d" : "n") }]
    };
}

async function getJson(url) {
    const res = await fetch(url);
    if (!res.ok) throw new Error("Weather service error");
    return res.json();
}

//Open-Meteo sends a number for the conditions, so turn it into words and an icon
function describeWeather(code) {
    if (code <= 1) return ["Clear", code === 0 ? "clear sky" : "mainly clear", "01"];
    if (code === 2) return ["Clouds", "partly cloudy", "03"];
    if (code === 3) return ["Clouds", "overcast", "04"];
    if (code <= 48) return ["Fog", "fog", "50"];
    if (code <= 57) return ["Drizzle", "drizzle", "09"];
    if (code <= 67) return ["Rain", "rain", "10"];
    if (code <= 77) return ["Snow", "snow", "13"];
    if (code <= 82) return ["Rain", "rain showers", "09"];
    if (code <= 86) return ["Snow", "snow showers", "13"];
    return ["Thunderstorm", "thunderstorm", "11"];
}
