using ActivityMonitoring.Application.DTO;

namespace ActivityMonitoring.Application.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsSummaryDto> GetSummaryAsync(CancellationToken ct = default);
    void InvalidateCache();
}
