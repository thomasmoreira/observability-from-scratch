namespace Api;

/// <summary>
/// Controls the injected latency and errors that make the demo worth observing. The defaults
/// give a realistic-looking RED signal under load; query params override for deterministic demos.
/// </summary>
public sealed class DemoOptions
{
    /// <summary>Fraction of POST /orders that fail with 500 (e.g. 0.05 = 5%).</summary>
    public double ErrorRate { get; set; } = 0.05;

    /// <summary>Fraction of requests that hit the slow latency tail.</summary>
    public double SlowRate { get; set; } = 0.1;

    /// <summary>Upper bound (ms) of the slow latency tail.</summary>
    public int MaxDelayMs { get; set; } = 800;
}
