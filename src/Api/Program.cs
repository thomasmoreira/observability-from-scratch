using Api;
using Microsoft.Extensions.Options;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? "Host=localhost;Database=obs;Username=obs;Password=obs";

builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.Configure<DemoOptions>(builder.Configuration.GetSection("Demo"));
builder.Services.AddObservability();

var app = builder.Build();

// Create tables + seed on startup (lab convenience).
await Database.InitializeAsync(app.Services.GetRequiredService<NpgsqlDataSource>());

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Reads from Postgres — a DB span nested inside the HTTP span (visible once tracing lands).
app.MapGet("/products", async (NpgsqlDataSource db, CancellationToken ct) =>
    Results.Ok(await Database.GetProductsAsync(db, ct)));

// The interesting endpoint: injected latency + errors so the RED metrics and SLO have a
// signal. Override deterministically with ?delayMs=N and ?fail=1.
app.MapPost("/orders", async (
    CreateOrder body,
    NpgsqlDataSource db,
    IOptions<DemoOptions> options,
    HttpRequest request,
    ILogger<Program> logger,
    CancellationToken ct) =>
{
    var demo = options.Value;

    // A manual business span, nested inside the auto-instrumented HTTP span.
    using var activity = DemoTelemetry.ActivitySource.StartActivity("create-order");
    activity?.SetTag("order.sku", body.Sku);
    activity?.SetTag("order.quantity", body.Quantity);

    var delay = int.TryParse(request.Query["delayMs"], out var forced) ? forced : DemoChaos.NextDelayMs(demo);
    await Task.Delay(delay, ct);

    if (request.Query["fail"] == "1" || DemoChaos.ShouldFail(demo))
    {
        Log.SimulatedFailure(logger, body.Sku);
        return Results.Problem("simulated downstream failure", statusCode: StatusCodes.Status500InternalServerError);
    }

    var orderId = await Database.CreateOrderAsync(db, body.Sku, body.Quantity, ct);
    DemoTelemetry.OrdersCreated.Add(1);
    return Results.Created($"/orders/{orderId}", new { orderId });
});

app.Run();

// Exposed so an integration test host can reference this assembly.
public partial class Program;

internal sealed record CreateOrder(string Sku, int Quantity);
