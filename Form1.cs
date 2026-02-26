using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Weather_Forecasting_App.Models;
using Weather_Forecasting_App.Services;

namespace Weather_Forecasting_App
{
    public partial class Form1 : Form
    {
        private WeatherService _weatherService;

        public Form1()
        {
            InitializeComponent();
            _weatherService = new WeatherService();
        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            SearchWeather();
        }

        private void TextBoxCity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchWeather();
            }
        }

        private async void SearchWeather()
        {
            string cityName = textBoxCity.Text.Trim();
            if (string.IsNullOrEmpty(cityName))
            {
                MessageBox.Show("Please enter a city name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                labelLoading.Text = "Loading weather data...";
                labelLoading.ForeColor = System.Drawing.Color.Blue;
                buttonSearch.Enabled = false;

                var currentWeather = await _weatherService.GetCurrentWeatherAsync(cityName);
                var forecastData = await _weatherService.GetFiveDayForecastAsync(cityName);

                DisplayCurrentWeather(currentWeather);
                DisplayFiveDayForecast(forecastData);

                labelLoading.Text = "Data loaded successfully!";
                labelLoading.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelLoading.Text = "Error loading data";
                labelLoading.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                buttonSearch.Enabled = true;
            }
        }

        private void DisplayCurrentWeather(CurrentWeatherResponse weather)
        {
            labelCityInfo.Text = $"Current Weather in {weather.CityName}";
            
            string condition = weather.Weather.Count > 0 ? 
                $"{weather.Weather[0].Main} - {weather.Weather[0].Description}" : "Unknown";
            string icon = weather.Weather.Count > 0 ? 
                WeatherService.GetWeatherIcon(weather.Weather[0].Icon) : "";
            labelCurrentWeather.Text = $"Condition: {icon} {condition}";

            labelTemperature.Text = $"Temperature: {weather.Main.Temperature}°C (Feels like {weather.Main.FeelsLike}°C)";
            labelHumidity.Text = $"Humidity: {weather.Main.Humidity}%";
            labelWindSpeed.Text = $"Wind Speed: {weather.Wind.Speed} m/s";

            string sunrise = WeatherService.ConvertUnixTimestamp(weather.Sys.Sunrise);
            string sunset = WeatherService.ConvertUnixTimestamp(weather.Sys.Sunset);
            
            labelSunrise.Text = $"Sunrise: {sunrise}";
            labelSunset.Text = $"Sunset: {sunset}";
        }

        private void DisplayFiveDayForecast(WeatherResponse forecastData)
        {
            panelForecast.Controls.Clear();

            var groupedForecast = forecastData.List
                .GroupBy(item => WeatherService.UnixTimeStampToDateTime(item.DateTime).Date)
                .Take(5);

            int yPosition = 5;

            foreach (var dayGroup in groupedForecast)
            {
                var dayData = dayGroup.First();
                var weather = dayData.Weather.FirstOrDefault();

                Label dayLabel = new Label
                {
                    Text = $"📅 {dayGroup.Key:dddd, MMMM d}",
                    Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                    AutoSize = true,
                    Location = new System.Drawing.Point(5, yPosition),
                    MaximumSize = new System.Drawing.Size(380, 0)
                };
                panelForecast.Controls.Add(dayLabel);
                yPosition += 25;

                string weatherIcon = weather != null ? WeatherService.GetWeatherIcon(weather.Icon) : "🌍";
                string weatherCondition = weather != null ? weather.Main : "Unknown";
                
                Label weatherLabel = new Label
                {
                    Text = $"{weatherIcon} {weatherCondition}: {dayData.Main.Temperature}°C | Humidity: {dayData.Main.Humidity}% | Wind: {dayData.Wind.Speed} m/s",
                    Font = new System.Drawing.Font("Segoe UI", 10F),
                    AutoSize = true,
                    Location = new System.Drawing.Point(15, yPosition),
                    MaximumSize = new System.Drawing.Size(370, 0)
                };
                panelForecast.Controls.Add(weatherLabel);
                yPosition += weatherLabel.Height + 25;

                Label detailsLabel = new Label
                {
                    Text = $"Min: {dayData.Main.TempMin}°C | Max: {dayData.Main.TempMax}°C | Pressure: {dayData.Main.Pressure} hPa | Precipitation: {(dayData.PrecipitationProbability * 100):F0}%",
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic),
                    ForeColor = System.Drawing.Color.DarkGray,
                    AutoSize = true,
                    Location = new System.Drawing.Point(15, yPosition),
                    MaximumSize = new System.Drawing.Size(370, 0)
                };
                panelForecast.Controls.Add(detailsLabel);
                yPosition += detailsLabel.Height + 15;

                Label separatorLabel = new Label
                {
                    Text = new string('─', 50),
                    Font = new System.Drawing.Font("Segoe UI", 8F),
                    ForeColor = System.Drawing.Color.LightGray,
                    AutoSize = true,
                    Location = new System.Drawing.Point(5, yPosition)
                };
                panelForecast.Controls.Add(separatorLabel);
                yPosition += 20;
            }
        }
    }
}
