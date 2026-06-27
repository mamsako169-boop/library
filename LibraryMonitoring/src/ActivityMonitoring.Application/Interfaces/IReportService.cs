namespace ActivityMonitoring.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> BuildEventsCsvAsync(CancellationToken ct = default);
}
