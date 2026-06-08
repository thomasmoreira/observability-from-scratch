namespace Api;

/// <summary>High-performance structured logging via the LoggerMessage source generator.</summary>
internal static partial class Log
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Simulated failure creating order for sku {Sku}")]
    public static partial void SimulatedFailure(ILogger logger, string sku);
}
