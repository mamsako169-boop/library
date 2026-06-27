namespace ActivityMonitoring.Application.Interfaces;

public interface IEventGeneratorService
{
    Task<int> GenerateAsync(int count, CancellationToken ct = default);
}
