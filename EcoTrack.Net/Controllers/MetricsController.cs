using EcoTrack.Net.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Net.Controllers;

/// <summary>
/// Exposes application performance metrics (response time, error rate, request count).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MetricsController : ControllerBase
{
    /// <summary>
    /// Returns a snapshot of current application metrics including total requests,
    /// error rate, average response time, and per-endpoint breakdowns.
    /// </summary>
    [HttpGet]
    public ActionResult<MetricsSnapshot> GetMetrics()
    {
        var snapshot = MetricsMiddleware.GetSnapshot();
        return Ok(snapshot);
    }
}
