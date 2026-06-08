using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Api;

/// <summary>Holds the app's own instrumentation primitives: manual spans and custom metrics.</summary>
internal static class DemoTelemetry
{
    public const string ServiceName = "obs-api";
    public const string ServiceVersion = "1.0.0";

    /// <summary>Source for business spans (e.g. "create-order"), alongside the auto-instrumentation.</summary>
    public static readonly ActivitySource ActivitySource = new(ServiceName);

    /// <summary>Meter for business metrics, alongside the RED metrics from the ASP.NET instrumentation.</summary>
    public static readonly Meter Meter = new(ServiceName);

    /// <summary>Counter of orders successfully created (a business KPI, not RED).</summary>
    public static readonly Counter<long> OrdersCreated =
        Meter.CreateCounter<long>("orders.created", unit: "{order}", description: "Orders successfully created");
}
