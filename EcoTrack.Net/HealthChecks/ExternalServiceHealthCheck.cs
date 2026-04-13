using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EcoTrack.Net.HealthChecks;

/// <summary>
/// Health check that verifies connectivity to an external HTTP service.
/// </summary>
public class ExternalServiceHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ExternalServiceHealthCheck> _logger;
    private readonly string _serviceUrl;

    public ExternalServiceHealthCheck(
        IHttpClientFactory httpClientFactory,
        ILogger<ExternalServiceHealthCheck> logger,
        string serviceUrl = "https://viacep.com.br/ws/01001000/json/")
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _serviceUrl = serviceUrl;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("HealthCheck");
            client.Timeout = TimeSpan.FromSeconds(5);

            var response = await client.GetAsync(_serviceUrl, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("External service health check passed: {Url}", _serviceUrl);
                return HealthCheckResult.Healthy(
                    $"External service is reachable ({_serviceUrl})",
                    new Dictionary<string, object>
                    {
                        { "url", _serviceUrl },
                        { "statusCode", (int)response.StatusCode },
                        { "responseTime", DateTime.UtcNow.ToString("O") }
                    });
            }

            _logger.LogWarning("External service returned non-success status: {StatusCode}", response.StatusCode);
            return HealthCheckResult.Degraded(
                $"External service returned status code {response.StatusCode}",
                data: new Dictionary<string, object>
                {
                    { "url", _serviceUrl },
                    { "statusCode", (int)response.StatusCode }
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "External service health check failed for {Url}", _serviceUrl);
            return HealthCheckResult.Unhealthy(
                $"External service is unreachable ({_serviceUrl})",
                ex,
                new Dictionary<string, object>
                {
                    { "url", _serviceUrl },
                    { "error", ex.Message }
                });
        }
    }
}
