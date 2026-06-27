using ActivityMonitoring.Application.Common;
using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Enums;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Application.Services;

/// <summary>
/// Аналитика библиотеки. Результат кэшируется в памяти и сбрасывается
/// при создании/удалении событий (через InvalidateCache).
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private const string CacheKey = "analytics_summary";
    private readonly ILoanEventRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(
        ILoanEventRepository repository,
        IMemoryCache cache,
        ILogger<AnalyticsService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<AnalyticsSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out AnalyticsSummaryDto? cached) && cached is not null)
        {
            _logger.LogInformation("Аналитика отдана из кэша.");
            return cached;
        }

        _logger.LogInformation("Аналитика пересчитывается из базы.");
        var all = await _repository.GetAllAsync(ct);

        var topTypes = all
            .GroupBy(e => e.EventType)
            .Select(g => new EventTypeCountDto(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        // Популярные книги: статистика по выдачам/возвратам/продлениям/просрочкам, топ по выдачам
        var popularBooks = all
            .GroupBy(e => e.BookTitle)
            .Select(g => new BookStatsDto(
                g.Key,
                g.Count(x => x.EventType == LoanEventType.BookIssued),
                g.Count(x => x.EventType == LoanEventType.BookReturned),
                g.Count(x => x.EventType == LoanEventType.LoanExtended),
                g.Count(x => x.EventType == LoanEventType.LoanOverdue)))
            .OrderByDescending(x => x.Issued)
            .Take(10)
            .ToList();

        // Активные читатели
        var topReaders = all
            .GroupBy(e => new { e.UserId, UserName = e.User?.UserName ?? string.Empty })
            .Select(g => new UserActivityDto(g.Key.UserId, g.Key.UserName, g.Count()))
            .OrderByDescending(x => x.EventCount)
            .Take(5)
            .ToList();

        // Должники: последние просрочки (критические события)
        var lastOverdue = all
            .Where(e => e.Severity == EventSeverity.Critical)
            .OrderByDescending(e => e.CreatedAt)
            .Take(10)
            .Select(e => e.ToDto())
            .ToList();

        var summary = new AnalyticsSummaryDto(all.Count, topTypes, popularBooks, topReaders, lastOverdue);

        _cache.Set(CacheKey, summary, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });

        return summary;
    }

    public void InvalidateCache()
    {
        _cache.Remove(CacheKey);
        _logger.LogInformation("Кэш аналитики сброшен.");
    }
}
