using System.ComponentModel.DataAnnotations;

namespace CAPA.Api;

/// <summary>
/// Represents a weather forecast for a specific date
/// </summary>
public class WeatherForecast
{
    /// <summary>
    /// The date of the forecast
    /// </summary>
    /// <example>2024-01-15</example>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Temperature in Celsius
    /// </summary>
    /// <example>22</example>
    [Range(-50, 60)]
    public int TemperatureC { get; set; }

    /// <summary>
    /// Temperature in Fahrenheit (calculated from Celsius)
    /// </summary>
    /// <example>72</example>
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

    /// <summary>
    /// Weather condition summary
    /// </summary>
    /// <example>Sunny</example>
    public string? Summary { get; set; }
}
