using System.Net;
using System.Text.Json;
using EcoTrack.Tests.Integration.Fixtures;
using FluentAssertions;
using Xunit;

namespace EcoTrack.Tests.Integration;

/// <summary>
/// Integration tests for the Health Check endpoints.
/// Validates that health monitoring infrastructure is working correctly.
/// All tests follow the AAA (Arrange, Act, Assert) pattern.
/// </summary>
[Collection("EcoTrack API Collection")]
public class HealthCheckTests
{
    private readonly HttpClient _client;

    public HealthCheckTests(EcoTrackWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthEndpoint_ShouldReturnValidResponse()
    {
        // Arrange — no special setup needed

        // Act
        var response = await _client.GetAsync("/health");

        // Assert — the endpoint should return 200 (Healthy) or 503 (Degraded/Unhealthy)
        // depending on whether the external service is reachable from the test environment
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.OK,
            HttpStatusCode.ServiceUnavailable);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task HealthDetailsEndpoint_ShouldReturnDetailedReport()
    {
        // Arrange — no special setup needed

        // Act
        var response = await _client.GetAsync("/health/details");

        // Assert — the endpoint returns a valid JSON health report regardless of status
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.OK,
            HttpStatusCode.ServiceUnavailable);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();

        // The response should be valid JSON with health check entries
        var json = JsonDocument.Parse(content);
        json.RootElement.TryGetProperty("status", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("entries", out _).Should().BeTrue();
    }

    [Fact]
    public async Task HealthDetailsEndpoint_ShouldContainDatabaseCheck()
    {
        // Arrange — no special setup needed

        // Act
        var response = await _client.GetAsync("/health/details");

        // Assert — response contains database check entry regardless of overall status
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.OK,
            HttpStatusCode.ServiceUnavailable);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("database");
    }
}
