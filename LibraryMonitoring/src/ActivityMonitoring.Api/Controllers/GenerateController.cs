using ActivityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActivityMonitoring.Api.Controllers;

[ApiController]
[Route("api/generate")]
[Authorize(Roles = "Admin")]
public class GenerateController : ControllerBase
{
    private readonly IEventGeneratorService _generator;
    public GenerateController(IEventGeneratorService generator) => _generator = generator;

    /// <summary>Генерация тестовой нагрузки: count случайных событий книговыдачи.</summary>
    [HttpPost("events")]
    public async Task<IActionResult> Generate([FromQuery] int count = 500, CancellationToken ct = default)
    {
        var created = await _generator.GenerateAsync(count, ct);
        return Ok(new { created });
    }
}
