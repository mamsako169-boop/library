using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Domain.Entities;

namespace ActivityMonitoring.Application.Interfaces;

public interface ILoanEventRepository
{
    Task<(IReadOnlyList<LoanEvent> Items, int Total)> GetAsync(LoanEventFilter filter, CancellationToken ct = default);
    Task<LoanEvent?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LoanEvent> AddAsync(LoanEvent entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<LoanEvent> entities, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<LoanEvent>> GetAllAsync(CancellationToken ct = default);
}
