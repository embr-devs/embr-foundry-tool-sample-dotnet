using System.ComponentModel;

namespace EmbrFoundryToolSample;

/// <summary>
/// Tool implementations shared by the OpenAPI (skill) routes and the MCP server.
/// Same code path runs regardless of which Foundry surface invokes it.
/// </summary>
public static class Tools
{
    private static readonly string[] Conditions =
        ["sunny", "cloudy", "rainy", "windy", "snowy"];

    public sealed record WeatherResponse(string Location, string Condition, double TemperatureC);

    public sealed record TimeResponse(string Timezone, string Iso, string Pretty);

    [Description("Get the current weather for a city.")]
    public static WeatherResponse GetWeather(
        [Description("City name, e.g. 'Seattle'.")] string location)
    {
        var condition = Conditions[Random.Shared.Next(Conditions.Length)];
        var temp = Random.Shared.Next(-5, 36);
        return new WeatherResponse(location, condition, temp);
    }

    [Description("Get the current time in an IANA timezone (e.g. 'America/New_York').")]
    public static TimeResponse GetTime(
        [Description("IANA timezone name, e.g. 'UTC' or 'America/New_York'.")] string timezone = "UTC")
    {
        TimeZoneInfo tz;
        try
        {
            tz = TimeZoneInfo.FindSystemTimeZoneById(timezone);
        }
        catch (TimeZoneNotFoundException)
        {
            throw new ArgumentException($"Unknown timezone: '{timezone}'.", nameof(timezone));
        }

        var now = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz);
        return new TimeResponse(
            timezone,
            now.ToString("o"),
            now.ToString("dddd, dd MMMM yyyy HH:mm:ss"));
    }
}
