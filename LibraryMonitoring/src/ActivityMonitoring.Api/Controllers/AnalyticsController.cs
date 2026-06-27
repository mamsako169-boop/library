using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActivityMonitoring.Api.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize(Roles = "Analyst,Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analytics;
    public AnalyticsController(IAnalyticsService analytics) => _analytics = analytics;

    /// <summary>Аналитическая сводка по работе библиотеки (кэшируется).</summary>
    [HttpGet("summary")]
    public async Task<ActionResult<AnalyticsSummaryDto>> Summary(CancellationToken ct)
        => Ok(await _analytics.GetSummaryAsync(ct));
}
