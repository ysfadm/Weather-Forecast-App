# Contributing Guide

Thank you for your interest in contributing to the Weather Forecasting Application!

## How to Contribute

### Reporting Bugs

Before creating a bug report, please check the issue list as you might find out that you don't need to create one. When creating a bug report, please include as many details as possible:

- **Use a clear and descriptive title**
- **Describe the exact steps which reproduce the problem**
- **Provide specific examples to demonstrate the steps**
- **Describe the behavior you observed after following the steps**
- **Explain which behavior you expected to see instead and why**
- **Include screenshots if possible**
- **Include your environment details** (OS, .NET version, API key status, etc.)

### Suggesting Enhancements

Enhancement suggestions are tracked as issues. When creating an enhancement suggestion, please include:

- **Use a clear and descriptive title**
- **Provide a step-by-step description of the suggested enhancement**
- **Provide specific examples to demonstrate the steps**
- **Describe the current behavior and the expected behavior**
- **Explain why this enhancement would be useful**

## Development Setup

### Prerequisites

- .NET 10 SDK or later
- Visual Studio 2022 or Visual Studio Code
- Git
- A free OpenWeather API key

### Getting Started

1. Fork the repository
2. Clone your fork locally:
   ```bash
   git clone https://github.com/your-username/Weather-Forecasting-App.git
   ```
3. Create a new branch for your feature:
   ```bash
   git checkout -b feature/your-feature-name
   ```
4. Set up your API key in `Services/WeatherService.cs`
5. Build the project:
   ```bash
   dotnet build
   ```
6. Run the application:
   ```bash
   dotnet run
   ```

## Making Changes

### Code Style

- Follow the existing code style in the project
- Use meaningful variable and method names
- Add comments for complex logic
- Keep methods focused and small

### Commit Messages

- Use the present tense ("Add feature" not "Added feature")
- Use the imperative mood ("Move cursor to..." not "Moves cursor to...")
- Limit the first line to 72 characters or less
- Reference issues and pull requests liberally after the first line

### Testing

- Test your changes thoroughly before submitting
- Test with different city names
- Test error handling scenarios
- Verify the UI responsiveness

## Pull Request Process

1. Ensure your code builds successfully:
   ```bash
   dotnet build
   ```
2. Ensure you've tested your changes
3. Update the README.md if needed
4. Push your branch to your fork:
   ```bash
   git push origin feature/your-feature-name
   ```
5. Submit a pull request with a clear description of your changes
6. Link any related issues in your pull request description

## Important Notes

- **Never commit your actual API key** - Use placeholder or environment variables
- **Test before submitting** - Ensure the application runs without errors
- **Follow the MIT License** - Any contributions are under the MIT License
- **Be respectful** - This is a community project for learning

## Questions?

Feel free to open an issue with your question or reach out through GitHub discussions.

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Happy coding! 🌤️
