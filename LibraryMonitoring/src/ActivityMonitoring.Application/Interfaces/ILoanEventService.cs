using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;

namespace ActivityMonitoring.Application.Interfaces;

public interface ILoanEventService
{
    Task<(IReadOnlyList<LoanEventDto> Items, int Total)> GetAsync(LoanEventFilter filter, CancellationToken ct = default);
    Task<LoanEventDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LoanEventDto> CreateAsync(CreateLoanEventDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
