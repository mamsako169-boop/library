using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.DTO;

/// <summary>Событие книговыдачи в виде, отдаваемом наружу через API.</summary>
public record LoanEventDto(
    int Id,
    int UserId,
    string UserName,
    string BookTitle,
    LoanEventType EventType,
    EventSeverity Severity,
    DateTime CreatedAt,
    string Source);
