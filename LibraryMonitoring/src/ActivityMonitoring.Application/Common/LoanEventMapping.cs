using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Domain.Entities;

namespace ActivityMonitoring.Application.Common;

/// <summary>Преобразование доменной сущности в DTO.</summary>
public static class LoanEventMapping
{
    public static LoanEventDto ToDto(this LoanEvent e) => new(
        e.Id,
        e.UserId,
        e.User?.UserName ?? string.Empty,
        e.BookTitle,
        e.EventType,
        e.Severity,
        e.CreatedAt,
        e.Source);
}
