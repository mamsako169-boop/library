using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Entities;
using ActivityMonitoring.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Application.Services;

/// <summary>
/// Бизнес-логика работы с событиями книговыдачи.
/// Проверяет правила, расставляет важность и сбрасывает кэш аналитики при изменениях.
/// </summary>
public class LoanEventService : ILoanEventService
{
    private readonly ILoanEventRepository _repository;
    private readonly IAnalyticsService _analytics;
    private readonly ILogger<LoanEventService> _logger;

    public LoanEventService(
        ILoanEventRepository repository,
        IAnalyticsService analytics,
        ILogger<LoanEventService> logger)
    {
        _repository = repository;
        _analytics = analytics;
        _logger = logger;
    }

    public async Task<(IReadOnlyList<LoanEventDto> Items, int Total)> GetAsync(
        LoanEventFilter filter, CancellationToken ct = default)
    {
        var (items, total) = await _repository.GetAsync(filter, ct);
        return (items.Select(x => x.ToDto()).ToList(), total);
    }

    public async Task<LoanEventDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdAsync(id, ct);
        return entity?.ToDto();
    }

    public async Task<LoanEventDto> CreateAsync(CreateLoanEventDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.BookTitle))
            throw new ArgumentException("Название книги (BookTitle) обязательно для события выдачи.");

        var entity = new LoanEvent
        {
            UserId = dto.UserId,
            BookTitle = dto.BookTitle.Trim(),
            EventType = dto.EventType,
            Severity = MapSeverity(dto.EventType),
            Source = string.IsNullOrWhiteSpace(dto.Source) ? "manual" : dto.Source!,
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _repository.AddAsync(entity, ct);
        _analytics.InvalidateCache();
        _logger.LogInformation(
            "Создано событие книговыдачи: User={UserId}, Book={BookTitle}, Type={Type}",
            saved.UserId, saved.BookTitle, saved.EventType);

        return saved.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var deleted = await _repository.DeleteAsync(id, ct);
        if (deleted)
        {
            _analytics.InvalidateCache();
            _logger.LogInformation("Удалено событие книговыдачи Id={Id}", id);
        }
        return deleted;
    }

    /// <summary>Правило важности: просрочка — критично, продление — предупреждение.</summary>
    private static EventSeverity MapSeverity(LoanEventType type) => type switch
    {
        LoanEventType.LoanOverdue => EventSeverity.Critical,
        LoanEventType.LoanExtended => EventSeverity.Warning,
        _ => EventSeverity.Normal
    };
}
