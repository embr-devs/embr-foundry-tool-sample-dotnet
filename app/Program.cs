using DotNetEnv;
using EmbrFoundryToolSample;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Embr Foundry Tool Sample",
            Version = "0.1.0",
            Description =
                "Demo tools exposed over both an OpenAPI skill surface (/api/*) " +
                "and an MCP streamable-HTTP server (/mcp). Built for the Embr × Foundry POC.",
        };

        // Foundry custom OpenAPI tools require declaring at least one auth scheme;
        // anonymous tools are not accepted. Mirror the Python sample: declare an
        // x-api-key header. Enforced at runtime only when TOOL_API_KEY is set.
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["ApiKeyAuth"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = "x-api-key",
        };
        document.Security ??= new List<OpenApiSecurityRequirement>();
        var requirement = new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("ApiKeyAuth", document, null)] = new List<string>(),
        };
        document.Security.Add(requirement);
        return Task.CompletedTask;
    });
});

builder.Services
    .AddMcpServer()
    .WithHttpTransport(opts => opts.Stateless = true)
    .WithToolsFromAssembly();

var app = builder.Build();

var toolApiKey = Environment.GetEnvironmentVariable("TOOL_API_KEY")?.Trim() ?? "";

bool RequireApiKey(HttpContext ctx)
{
    if (string.IsNullOrEmpty(toolApiKey)) return true;
    var provided = ctx.Request.Headers["x-api-key"].ToString();
    return provided == toolApiKey;
}

// ----- meta ------------------------------------------------------------------

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/", () => Results.Ok(new
{
    name = "Embr Foundry Tool Sample",
    surfaces = new
    {
        openapi = "/openapi/v1.json",
        mcp = "/mcp",
    },
}));

// ----- OpenAPI / skill surface -----------------------------------------------

app.MapGet("/api/weather", (HttpContext ctx, [FromQuery] string location) =>
    {
        if (!RequireApiKey(ctx)) return Results.Unauthorized();
        return Results.Ok(Tools.GetWeather(location));
    })
    .WithName("getWeather")
    .WithSummary("Get the current weather for a city")
    .WithTags("tools");

app.MapGet("/api/time", (HttpContext ctx, [FromQuery] string timezone = "UTC") =>
    {
        if (!RequireApiKey(ctx)) return Results.Unauthorized();
        try
        {
            return Results.Ok(Tools.GetTime(timezone));
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { detail = ex.Message });
        }
    })
    .WithName("getTime")
    .WithSummary("Get the current time in an IANA timezone")
    .WithTags("tools");

app.MapOpenApi();

// ----- MCP surface -----------------------------------------------------------
// Streamable HTTP at /mcp/. Foundry (or any MCP client) can connect to
// https://<host>/mcp/ as a remote MCP server.
app.MapMcp("/mcp");

app.Run();
