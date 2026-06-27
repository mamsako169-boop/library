using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActivityMonitoring.Api.Controllers;

[ApiController]
[Route("api/events")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly ILoanEventService _service;
    public EventsController(ILoanEventService service) => _service = service;

    /// <summary>
    /// Список событий книговыдачи с фильтрацией.
    /// Доступен фильтр по новому полю book (название книги).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Operator,Analyst,Admin")]
    public async Task<ActionResult<object>> Get(
        [FromQuery] string? book,
        [FromQuery] LoanEventType? type,
        [FromQuery] int? userId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var filter = new LoanEventFilter
        {
            BookTitle = book,
            EventType = type,
            UserId = userId,
            From = from,
            To = to,
            Page = page,
            PageSize = pageSize
        };
        var (items, total) = await _service.GetAsync(filter, ct);
        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Operator,Analyst,Admin")]
    public async Task<ActionResult<LoanEventDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Создание события книговыдачи (библиотекарь-оператор или администратор).</summary>
    [HttpPost]
    [Authorize(Roles = "Operator,Admin")]
    public async Task<ActionResult<LoanEventDto>> Create([FromBody] CreateLoanEventDto dto, CancellationToken ct)
    {
        try
        {
            var created = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Удаление события (только администратор).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}
