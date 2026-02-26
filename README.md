# Weather Forecasting Application

A comprehensive weather forecasting application built with C# and .NET 10. This application displays real-time weather data and 5-day forecasts for any city worldwide using the OpenWeather API.

![.NET Version](https://img.shields.io/badge/.NET-10.0-blue)
![C# Version](https://img.shields.io/badge/C%23-14.0-blue)
![License](https://img.shields.io/badge/License-MIT-green)

## 📋 Features

### 1. **City Search** 🔍
- Search weather information by city name
- Press Enter or click Search button to fetch data
- Input validation with user-friendly error messages
- Support for international city names

### 2. **Current Weather Display** 🌡️
- Real-time weather condition with emoji icons
- Temperature in Celsius (current and "feels like")
- Humidity percentage
- Wind speed in meters per second
- Sunrise and sunset times ☀️🌙
- Weather description
- Atmospheric pressure

### 3. **5-Day Forecast** 📅
- Displays weather forecast for the next 5 days
- For each day shows:
  - Date (with calendar emoji)
  - Weather condition with icon
  - Current temperature
  - Humidity
  - Wind speed
  - Min/Max temperatures
  - Atmospheric pressure
  - Precipitation probability

### 4. **User-Friendly Interface** 💻
- Clean and intuitive Windows Forms UI
- Real-time loading status updates
- Color-coded messages (Blue: Loading, Green: Success, Red: Error)
- Scrollable forecast panel for easy viewing
- Responsive search functionality
- Professional Segoe UI typography

## 🛠️ Technologies Used

- **Framework**: .NET 10
- **Language**: C# 14.0
- **API**: OpenWeather API (5 Day Forecast)
- **UI Framework**: Windows Forms
- **Data Format**: JSON serialization with System.Text.Json
- **Architecture**: Service-based architecture with MVVM principles

## 📁 Project Structure

```
Weather-Forecasting-App/
├── Models/
│   └── WeatherData.cs              # Data models for API responses
├── Services/
│   └── WeatherService.cs           # API service and utility methods
├── Form1.cs                        # Main UI logic and event handlers
├── Form1.Designer.cs               # UI component definitions
├── Program.cs                      # Application entry point
├── README.md                       # Project documentation
├── LICENSE                         # MIT License
├── .gitignore                      # Git ignore rules
└── .github/
    ├── CONTRIBUTING.md             # Contributing guidelines
    ├── ISSUE_TEMPLATE/
    │   ├── bug_report.md
    │   └── feature_request.md
    └── pull_request_template.md    # PR template
```

## 📚 Class Descriptions

### Models (WeatherData.cs)

- **WeatherResponse**: Main forecast response object
- **CityInfo**: City location information
- **WeatherItem**: Individual forecast item
- **MainWeatherInfo**: Temperature and humidity data
- **Weather**: Weather condition details
- **Wind**: Wind speed and direction
- **Clouds**: Cloud coverage
- **SysInfo**: Sunrise/sunset information
- **CurrentWeatherResponse**: Current weather data
- **CurrentSysInfo**: Current sun times

### Services (WeatherService.cs)

- **WeatherService**: Handles API calls and data processing
  - `GetFiveDayForecastAsync()`: Fetches 5-day forecast
  - `GetCurrentWeatherAsync()`: Fetches current weather
  - `ConvertUnixTimestamp()`: Converts Unix timestamps to readable format
  - `GetWeatherIcon()`: Maps weather codes to emoji icons
  - `HandleApiError()`: Provides detailed error messages
  - `ValidateApiKey()`: Validates API key configuration

### Form1.cs

Main application form with methods:
- `SearchWeather()`: Initiates weather data retrieval
- `DisplayCurrentWeather()`: Renders current weather information
- `DisplayFiveDayForecast()`: Renders forecast data dynamically
- `TextBoxCity_KeyDown()`: Handles Enter key for search

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK or later
- Windows, macOS, or Linux
- Internet connection
- Free OpenWeather API key

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/Weather-Forecasting-App.git
   cd Weather-Forecasting-App
   ```

2. **Get a free API key**
   - Visit https://openweathermap.org/api
   - Create a free account
   - Navigate to API keys section
   - Copy your API key
   - **Note:** New keys take 5-10 seconds to activate

3. **Configure the API key**
   - Open `Services/WeatherService.cs`
   - Find: `private const string ApiKey = "YOUR-API-KEY-HERE";`
   - Replace `YOUR-API-KEY-HERE` with your actual API key

4. **Build the project**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

## 💻 How to Use

1. **Launch the Application**
   - Build and run the project

2. **Search for a City**
   - Enter a city name (e.g., "London", "New York", "Tokyo")
   - Click Search or press Enter

3. **View Weather Information**
   - Current weather details display at the top
   - Scroll down to view the 5-day forecast
   - Each day shows comprehensive weather details

4. **Search Another City**
   - Simply enter a new city name and search again

## 🔒 Security Considerations

### API Key Management
1. **Never commit your actual API key to version control**
2. **For production use:**
   ```csharp
   // Example: Use environment variables
   string apiKey = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY");
   ```
3. **Alternative: Use configuration files** (git-ignored)
   - Create `appsettings.local.json`
   - Store API key there
   - Add to `.gitignore`

### Best Practices
- All API calls use HTTPS for secure communication
- API responses are validated before processing
- Proper error handling for network issues
- No sensitive data logged to console

## 🐛 Error Handling

The application includes comprehensive error handling:

| Error | Solution |
|-------|----------|
| **401 Unauthorized** | Invalid or unconfigured API key |
| **404 Not Found** | City name not found or misspelled |
| **429 Too Many Requests** | Rate limit exceeded - wait before searching again |
| **500 Server Error** | OpenWeather API temporarily unavailable |
| **Network Error** | Check internet connection |

## 📡 API Integration

### Current Weather Endpoint
```
https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={ApiKey}&units=metric
```

### 5-Day Forecast Endpoint
```
https://api.openweathermap.org/data/2.5/forecast?q={cityName}&appid={ApiKey}&units=metric&cnt=40
```

### Example Response Structure
```json
{
  "city": {
    "name": "London",
    "country": "GB",
    "lat": 51.5085,
    "lon": -0.1257
  },
  "list": [{
    "dt": 1614556800,
    "main": {
      "temp": 20.5,
      "feels_like": 19.8,
      "humidity": 65
    },
    "weather": [{
      "main": "Cloudy",
      "description": "Scattered clouds",
      "icon": "03d"
    }],
    "wind": {
      "speed": 5.2,
      "deg": 230
    }
  }]
}
```

## 🚦 Building and Running

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

### Run in Release Mode
```bash
dotnet run --configuration Release
```

## 🎯 Future Enhancements

- [ ] Multiple language support
- [ ] Weather alerts and notifications
- [ ] Saved favorite cities
- [ ] Temperature unit toggle (Celsius/Fahrenheit)
- [ ] Weather trends and historical data
- [ ] Desktop widget implementation
- [ ] Export weather data to CSV/PDF
- [ ] Integration with additional weather parameters (UV index, air quality)
- [ ] Dark mode support
- [ ] Auto-location detection

## 🤝 Contributing

We welcome contributions! Please see [CONTRIBUTING.md](.github/CONTRIBUTING.md) for details on:
- How to report bugs
- How to suggest enhancements
- Development setup
- Code style guidelines
- Pull request process

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

### Third-Party Licenses

- **OpenWeather API**: See [terms of service](https://openweathermap.org/terms)
- **.NET Runtime**: Licensed under MIT License
- **System.Text.Json**: Part of .NET Runtime (MIT License)

## ⚠️ Important Disclaimers

1. **API Rate Limiting**
   - Free tier has rate limits
   - For production use, consider upgrading to a paid plan

2. **Weather Data Accuracy**
   - Weather data is provided by OpenWeather API
   - We are not responsible for data accuracy

3. **API Service**
   - Subject to OpenWeather terms of service
   - May experience service interruptions

4. **Liability**
   - The developers are not responsible for any damages caused by use of this application

## 📞 Support

- **Issue Tracker**: Use GitHub Issues for bug reports and feature requests
- **Documentation**: See README.md and inline code comments
- **API Help**: https://openweathermap.org/forecast5

## 📊 API Response Format

All responses are in JSON format and deserialized into strongly-typed C# models for type safety and compile-time checking.

## 🎓 Learning Outcomes

By studying and using this project, you'll learn:

✅ **API Integration**
- RESTful API consumption
- HTTP requests and responses
- Authentication and API keys

✅ **JSON Parsing**
- System.Text.Json usage
- Model binding
- Deserialization

✅ **UI Development**
- Windows Forms controls
- Event handling
- Dynamic UI generation
- Layout management

✅ **Asynchronous Programming**
- Async/await patterns
- Task-based asynchronous programming
- Responsive UI

✅ **Error Handling**
- Exception handling
- User-friendly error messages
- Network error recovery

## 🔗 Useful Resources

- [OpenWeather API Docs](https://openweathermap.org/api)
- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [System.Text.Json Guide](https://docs.microsoft.com/en-us/dotnet/standard/serialization/system-text-json-how-to)

## 👨‍💻 Author

Weather Forecasting Application - A learning project for API integration and UI development.

## 📈 Project Status

✅ **Active Development** - Features and improvements are welcome!

---

**Version**: 1.0  
**Last Updated**: 2024  
**Language**: 100% English  
**Status**: Ready for Production
