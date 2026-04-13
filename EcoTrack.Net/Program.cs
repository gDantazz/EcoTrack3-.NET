using EcoTrack.Application.Services;
using EcoTrack.Domain.Repositories;
using EcoTrack.Infrastructure.Data;
using EcoTrack.Infrastructure.Repositories;
using EcoTrack.Net.HealthChecks;
using EcoTrack.Net.Middleware;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

// ────────────────────────────────────────
// 1. Configure Serilog (early init)
// ────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting EcoTrack API...");

var builder = WebApplication.CreateBuilder(args);

// Serilog from appsettings
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithCorrelationId());

// ────────────────────────────────────────
// 2. Services
// ────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// InMemory DB (Sprint 2 deliverable)
builder.Services.AddDbContext<EcoTrackDbContext>(opt =>
    opt.UseInMemoryDatabase("EcoTrackDb"));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

// HttpClient for health checks
builder.Services.AddHttpClient("HealthCheck");

// ────────────────────────────────────────
// 3. Health Checks
// ────────────────────────────────────────
var externalUrl = builder.Configuration.GetValue<string>("HealthChecks:ExternalServiceUrl")
                 ?? "https://viacep.com.br/ws/01001000/json/";

builder.Services.AddHealthChecks()
    .AddDbContextCheck<EcoTrackDbContext>(
        name: "database",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "sql", "core" })
    .AddCheck(
        name: "external-service",
        instance: new ExternalServiceHealthCheck(
            new HttpClientFactory_Wrapper(),
            LoggerFactory.Create(b => b.AddConsole()).CreateLogger<ExternalServiceHealthCheck>(),
            externalUrl),
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "external", "network" });

// ────────────────────────────────────────
// 4. OpenTelemetry — Tracing
// ────────────────────────────────────────
var serviceName = builder.Configuration.GetValue<string>("OpenTelemetry:ServiceName") ?? "EcoTrack.API";

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(serviceName))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter());

// ────────────────────────────────────────
// 5. Build & Configure pipeline
// ────────────────────────────────────────
var app = builder.Build();

// Global Exception Handler
app.UseGlobalExceptionHandler();

// Serilog request logging
app.UseSerilogRequestLogging(opts =>
{
    opts.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
});

// Metrics middleware (before routing so it captures every request)
app.UseMiddleware<MetricsMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.MapControllers();

// Health-check endpoints
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/health/details", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

Log.Information("EcoTrack API started successfully.");
app.Run();

// ────────────────────────────────────────
// Helper: IHttpClientFactory wrapper for health-check registration
// (needed because the actual IHttpClientFactory isn't available at registration time)
// ────────────────────────────────────────
internal class HttpClientFactory_Wrapper : IHttpClientFactory
{
    public HttpClient CreateClient(string name) => new HttpClient();
}

// Make Program accessible for WebApplicationFactory in integration tests
public partial class Program { }
