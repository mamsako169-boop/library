using ActivityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActivityMonitoring.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Analyst,Admin")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;
    public ReportsController(IReportService reports) => _reports = reports;

    /// <summary>Выгрузка CSV-отчёта по событиям книговыдачи.</summary>
    [HttpGet("events.csv")]
    public async Task<IActionResult> EventsCsv(CancellationToken ct)
    {
        var bytes = await _reports.BuildEventsCsvAsync(ct);
        return File(bytes, "text/csv; charset=utf-8", "attendance-events.csv");
    }
}
