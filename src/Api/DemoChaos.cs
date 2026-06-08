namespace Api;

/// <summary>Injected latency/errors for the demo. Not security-sensitive — just jitter (CA5394).</summary>
internal static class DemoChaos
{
#pragma warning disable CA5394 // System.Random is fine for demo jitter
    public static int NextDelayMs(DemoOptions o) =>
        Random.Shared.NextDouble() < o.SlowRate
            ? Random.Shared.Next(o.MaxDelayMs / 2, o.MaxDelayMs)
            : Random.Shared.Next(10, 40);

    public static bool ShouldFail(DemoOptions o) => Random.Shared.NextDouble() < o.ErrorRate;
#pragma warning restore CA5394
}
