using ActivityMonitoring.Domain.Enums;

namespace ActivityMonitoring.Application.DTO;

/// <summary>Данные для создания нового события книговыдачи.</summary>
public record CreateLoanEventDto(
    int UserId,
    string BookTitle,
    LoanEventType EventType,
    string? Source = "manual");
