using System.Collections.Concurrent;
using System.Diagnostics;

namespace EcoTrack.Net.Middleware;

/// <summary>
/// Middleware that collects request metrics: total count, error count, and response times.
/// </summary>
public class MetricsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MetricsMiddleware> _logger;

    // Thread-safe counters
    private static long _totalRequests;
    private static long _totalErrors;
    private static long _totalResponseTimeMs;
    private static readonly ConcurrentDictionary<string, EndpointMetrics> _endpointMetrics = new();

    public MetricsMiddleware(RequestDelegate next, ILogger<MetricsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            sw.Stop();
            var elapsedMs = sw.ElapsedMilliseconds;

            Interlocked.Increment(ref _totalRequests);
            Interlocked.Add(ref _totalResponseTimeMs, elapsedMs);

            if (context.Response.StatusCode >= 400)
            {
                Interlocked.Increment(ref _totalErrors);
            }

            // Track per-endpoint metrics
            var endpoint = $"{context.Request.Method} {context.Request.Path}";
            _endpointMetrics.AddOrUpdate(
                endpoint,
                _ => new EndpointMetrics { Count = 1, TotalMs = elapsedMs, Errors = context.Response.StatusCode >= 400 ? 1 : 0 },
                (_, existing) =>
                {
                    existing.Count++;
                    existing.TotalMs += elapsedMs;
                    if (context.Response.StatusCode >= 400) existing.Errors++;
                    return existing;
                });

            _logger.LogDebug(
                "Request {Method} {Path} completed in {ElapsedMs}ms with status {StatusCode}",
                context.Request.Method,
                context.Request.Path,
                elapsedMs,
                context.Response.StatusCode);
        }
    }

    public static MetricsSnapshot GetSnapshot()
    {
        var total = Interlocked.Read(ref _totalRequests);
        var errors = Interlocked.Read(ref _totalErrors);
        var totalMs = Interlocked.Read(ref _totalResponseTimeMs);

        return new MetricsSnapshot
        {
            TotalRequests = total,
            TotalErrors = errors,
            ErrorRate = total > 0 ? Math.Round((double)errors / total * 100, 2) : 0,
            AverageResponseTimeMs = total > 0 ? Math.Round((double)totalMs / total, 2) : 0,
            Endpoints = _endpointMetrics.ToDictionary(
                kvp => kvp.Key,
                kvp => new EndpointSnapshot
                {
                    Count = kvp.Value.Count,
                    Errors = kvp.Value.Errors,
                    AverageResponseTimeMs = kvp.Value.Count > 0
                        ? Math.Round((double)kvp.Value.TotalMs / kvp.Value.Count, 2) : 0
                })
        };
    }
}

public class EndpointMetrics
{
    public long Count { get; set; }
    public long TotalMs { get; set; }
    public long Errors { get; set; }
}

public class MetricsSnapshot
{
    public long TotalRequests { get; set; }
    public long TotalErrors { get; set; }
    public double ErrorRate { get; set; }
    public double AverageResponseTimeMs { get; set; }
    public Dictionary<string, EndpointSnapshot> Endpoints { get; set; } = new();
}

public class EndpointSnapshot
{
    public long Count { get; set; }
    public long Errors { get; set; }
    public double AverageResponseTimeMs { get; set; }
}
