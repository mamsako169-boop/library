using ActivityMonitoring.Application.DTO;

namespace ActivityMonitoring.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto?> LoginAsync(LoginDto dto, CancellationToken ct = default);
}
