using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Weather_Forecasting_App.Models;

namespace Weather_Forecasting_App.Services
{
    public class WeatherService
    {
        // ⚠️ IMPORTANT: Replace with your own free API key from https://openweathermap.org/api
        // Steps:
        // 1. Go to https://openweathermap.org/api
        // 2. Sign up for a free account
        // 3. Generate a free API key from your dashboard
        // 4. Replace the value below with your key
        private const string ApiKey = "YOUR-API-KEY-HERE";
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5";
        private readonly HttpClient _httpClient;

        public WeatherService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public async Task<WeatherResponse> GetFiveDayForecastAsync(string cityName)
        {
            try
            {
                ValidateApiKey();

                string url = $"{BaseUrl}/forecast?q={cityName}&appid={ApiKey}&units=metric&cnt=40";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw HandleApiError(response);
                }

                string content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                WeatherResponse weatherData = JsonSerializer.Deserialize<WeatherResponse>(content, options);

                return weatherData;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Network error: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching weather data: {ex.Message}");
            }
        }

        public async Task<CurrentWeatherResponse> GetCurrentWeatherAsync(string cityName)
        {
            try
            {
                ValidateApiKey();

                string url = $"{BaseUrl}/weather?q={cityName}&appid={ApiKey}&units=metric";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw HandleApiError(response);
                }

                string content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                CurrentWeatherResponse weatherData = JsonSerializer.Deserialize<CurrentWeatherResponse>(content, options);

                return weatherData;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Network error: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching current weather: {ex.Message}");
            }
        }

        private void ValidateApiKey()
        {
            if (ApiKey == "YOUR_API_KEY_HERE" || string.IsNullOrWhiteSpace(ApiKey))
            {
                throw new Exception(
                    "API key is not configured.\n\n" +
                    "SETUP INSTRUCTIONS:\n" +
                    "1. Visit https://openweathermap.org/api\n" +
                    "2. Create a free account\n" +
                    "3. Go to API keys section in your account\n" +
                    "4. Copy your API key\n" +
                    "5. Open Services/WeatherService.cs\n" +
                    "6. Replace 'YOUR_API_KEY_HERE' with your actual API key\n" +
                    "7. Save the file and rebuild the application\n\n" +
                    "Note: API keys are free and take a few seconds to activate after creation."
                );
            }
        }

        private Exception HandleApiError(HttpResponseMessage response)
        {
            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => new Exception(
                    "Error 401 - Unauthorized:\n\n" +
                    "Your API key is invalid or not configured.\n\n" +
                    "SOLUTION:\n" +
                    "1. Check that your API key is correct\n" +
                    "2. Visit https://openweathermap.org/api to verify your key\n" +
                    "3. Make sure your key has been activated (takes a few seconds)\n" +
                    "4. Update the API key in Services/WeatherService.cs"),

                System.Net.HttpStatusCode.NotFound => new Exception(
                    "Error 404 - City Not Found:\n\n" +
                    "The city you searched for was not found.\n\n" +
                    "SOLUTION:\n" +
                    "- Check the spelling of the city name\n" +
                    "- Try using the country code (e.g., 'London,UK' or 'New York,US')\n" +
                    "- Some smaller cities may not be available"),

                System.Net.HttpStatusCode.BadRequest => new Exception(
                    "Error 400 - Bad Request:\n\n" +
                    "The request parameters are invalid.\n\n" +
                    "Please try again with a valid city name."),

                System.Net.HttpStatusCode.TooManyRequests => new Exception(
                    "Error 429 - Too Many Requests:\n\n" +
                    "You've exceeded the API rate limit.\n\n" +
                    "SOLUTION:\n" +
                    "- Wait a few minutes before searching again\n" +
                    "- Upgrade to a paid plan for higher limits"),

                System.Net.HttpStatusCode.InternalServerError => new Exception(
                    "Error 500 - Server Error:\n\n" +
                    "OpenWeather API server is temporarily unavailable.\n\n" +
                    "SOLUTION:\n" +
                    "- Try again in a few moments\n" +
                    "- Check https://status.openweathermap.org for service status"),

                _ => new Exception(
                    $"API Error {(int)response.StatusCode}:\n\n" +
                    $"An unexpected error occurred while fetching weather data.\n\n" +
                    "Please check:\n" +
                    "- Your internet connection\n" +
                    "- Your API key is valid\n" +
                    "- The OpenWeather service is available")
            };
        }

        public static string ConvertUnixTimestamp(long unixTime)
        {
            DateTime dateTime = UnixTimeStampToDateTime(unixTime);
            return dateTime.ToString("MM/dd/yyyy HH:mm");
        }

        public static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static string GetWeatherIcon(string iconCode)
        {
            return iconCode switch
            {
                "01d" => "☀️",
                "01n" => "🌙",
                "02d" => "⛅",
                "02n" => "🌤️",
                "03d" => "☁️",
                "03n" => "☁️",
                "04d" => "☁️",
                "04n" => "☁️",
                "09d" => "🌧️",
                "09n" => "🌧️",
                "10d" => "🌧️",
                "10n" => "🌧️",
                "11d" => "⛈️",
                "11n" => "⛈️",
                "13d" => "❄️",
                "13n" => "❄️",
                "50d" => "🌫️",
                "50n" => "🌫️",
                _ => "🌍"
            };
        }
    }
}
