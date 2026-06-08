var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Demo endpoints (/products, /orders) and OpenTelemetry wiring land in phase 1+.

app.Run();

// Exposed so an integration test host can reference this assembly.
public partial class Program;
