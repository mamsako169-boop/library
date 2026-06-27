using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Entities;
using ActivityMonitoring.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActivityMonitoring.Infrastructure.Repositories;

public class LoanEventRepository : ILoanEventRepository
{
    private readonly AppDbContext _db;
    public LoanEventRepository(AppDbContext db) => _db = db;

    public async Task<(IReadOnlyList<LoanEvent> Items, int Total)> GetAsync(
        LoanEventFilter filter, CancellationToken ct = default)
    {
        IQueryable<LoanEvent> query = _db.LoanEvents.Include(e => e.User).AsNoTracking();

        // ФИЛЬТР ПО НОВОМУ ПОЛЮ: название книги
        if (!string.IsNullOrWhiteSpace(filter.BookTitle))
            query = query.Where(e => e.BookTitle == filter.BookTitle);

        if (filter.EventType.HasValue)
            query = query.Where(e => e.EventType == filter.EventType.Value);

        if (filter.UserId.HasValue)
            query = query.Where(e => e.UserId == filter.UserId.Value);

        if (filter.From.HasValue)
            query = query.Where(e => e.CreatedAt >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(e => e.CreatedAt <= filter.To.Value);

        int total = await query.CountAsync(ct);

        int page = filter.Page < 1 ? 1 : filter.Page;
        int size = filter.PageSize is < 1 or > 200 ? 20 : filter.PageSize;

        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<LoanEvent?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.LoanEvents.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<LoanEvent> AddAsync(LoanEvent entity, CancellationToken ct = default)
    {
        _db.LoanEvents.Add(entity);
        await _db.SaveChangesAsync(ct);
        await _db.Entry(entity).Reference(e => e.User).LoadAsync(ct);
        return entity;
    }

    public async Task AddRangeAsync(IEnumerable<LoanEvent> entities, CancellationToken ct = default)
    {
        await _db.LoanEvents.AddRangeAsync(entities, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.LoanEvents.FindAsync(new object?[] { id }, ct);
        if (entity is null) return false;
        _db.LoanEvents.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<LoanEvent>> GetAllAsync(CancellationToken ct = default) =>
        await _db.LoanEvents.Include(e => e.User).AsNoTracking().ToListAsync(ct);
}
