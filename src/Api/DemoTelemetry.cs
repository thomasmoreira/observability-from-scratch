using System.Diagnostics;

namespace Api;

/// <summary>Holds the app's own instrumentation primitives (manual spans, later: metrics).</summary>
internal static class DemoTelemetry
{
    public const string ServiceName = "obs-api";
    public const string ServiceVersion = "1.0.0";

    /// <summary>Source for business spans (e.g. "create-order"), alongside the auto-instrumentation.</summary>
    public static readonly ActivitySource ActivitySource = new(ServiceName);
}
