using System.ComponentModel;
using ModelContextProtocol.Server;

namespace EmbrFoundryToolSample;

/// <summary>
/// MCP-server-facing wrappers for the same tools exposed via OpenAPI.
/// Discovered automatically by <c>WithToolsFromAssembly()</c>.
/// </summary>
[McpServerToolType]
public static class McpTools
{
    [McpServerTool(Name = "get_weather"), Description("Get the current weather for a city.")]
    public static Tools.WeatherResponse GetWeather(string location) => Tools.GetWeather(location);

    [McpServerTool(Name = "get_time"), Description("Get the current time in an IANA timezone (e.g. 'America/New_York').")]
    public static Tools.TimeResponse GetTime(string timezone = "UTC") => Tools.GetTime(timezone);
}
