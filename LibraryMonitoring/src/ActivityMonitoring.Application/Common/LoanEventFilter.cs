using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.Common;

/// <summary>
/// Параметры фильтрации списка событий книговыдачи.
/// ВАЖНО для адаптации: добавлен фильтр по новому полю BookTitle.
/// </summary>
public class LoanEventFilter
{
    /// <summary>Фильтр по названию книги (новое поле адаптации).</summary>
    public string? BookTitle { get; set; }

    public LoanEventType? EventType { get; set; }
    public int? UserId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
