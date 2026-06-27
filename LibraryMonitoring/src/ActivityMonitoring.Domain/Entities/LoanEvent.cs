using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Domain.Entities;

/// <summary>
/// Событие книговыдачи — доменная сущность, заменяющая учебный ActivityEvent.
/// Фиксирует: кто (читатель), какая книга, какой тип операции, когда и насколько критично.
/// </summary>
public class LoanEvent
{
    public int Id { get; set; }

    /// <summary>Пользователь (читатель), к которому относится событие.</summary>
    public int UserId { get; set; }
    public User? User { get; set; }

    /// <summary>НОВОЕ ПОЛЕ адаптации: название книги, по которой ведётся учёт.</summary>
    public string BookTitle { get; set; } = string.Empty;

    /// <summary>Тип операции: выдача / возврат / продление / просрочка.</summary>
    public LoanEventType EventType { get; set; }

    /// <summary>Важность (для просрочки — Critical).</summary>
    public EventSeverity Severity { get; set; } = EventSeverity.Normal;

    /// <summary>Момент фиксации события.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Источник операции (например, "desk", "self-service", "manual").</summary>
    public string Source { get; set; } = "manual";
}
