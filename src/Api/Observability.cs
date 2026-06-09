using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Api;

internal static class Observability
{
    /// <summary>
    /// Wires OpenTelemetry by hand (ADR-003): auto-instrumentation for ASP.NET Core, HttpClient
    /// and Npgsql, plus the app's own <see cref="DemoTelemetry.ActivitySource"/>, all exported
    /// over OTLP to the Collector. The endpoint comes from the standard
    /// <c>OTEL_EXPORTER_OTLP_ENDPOINT</c> env var (default http://localhost:4317).
    /// </summary>
    public static IServiceCollection AddObservability(this IServiceCollection services)
    {
        services.Configure<OpenTelemetryLoggerOptions>(o =>
        {
            o.IncludeFormattedMessage = true;
            o.IncludeScopes = true;
        });

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(
                serviceName: DemoTelemetry.ServiceName,
                serviceVersion: DemoTelemetry.ServiceVersion))
            .WithTracing(tracing => tracing
                .AddSource(DemoTelemetry.ActivitySource.Name)
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddSource("Npgsql") // Npgsql emits DB spans under this ActivitySource natively
                .AddOtlpExporter())
            .WithMetrics(metrics => metrics
                // RED comes from the ASP.NET `http.server.request.duration` histogram.
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation()
                .AddMeter(DemoTelemetry.Meter.Name)
                // Custom buckets so the latency SLO threshold (300ms) is a real bucket boundary.
                .AddView("http.server.request.duration", new ExplicitBucketHistogramConfiguration
                {
                    Boundaries = [0.05, 0.1, 0.2, 0.3, 0.5, 0.75, 1, 2, 5],
                })
                .AddOtlpExporter())
            .WithLogging(logging => logging
                // ILogger logs become OTLP, carrying the current trace_id/span_id automatically.
                .AddOtlpExporter());

        return services;
    }
}
