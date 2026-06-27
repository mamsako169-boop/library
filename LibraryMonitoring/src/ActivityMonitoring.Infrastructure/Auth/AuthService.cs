using ActivityMonitoring.Application.DTO;
using ActivityMonitoring.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ActivityMonitoring.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository users,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt,
        ILogger<AuthService> logger)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
        _logger = logger;
    }

    public async Task<AuthResultDto?> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _users.GetByUserNameAsync(dto.UserName, ct);
        if (user is null || !_hasher.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Неудачная попытка входа: {UserName}", dto.UserName);
            return null;
        }

        var (token, expires) = _jwt.Generate(user);
        _logger.LogInformation("Успешный вход: {UserName} ({Role})", user.UserName, user.Role?.Name);
        return new AuthResultDto(token, user.UserName, user.Role?.Name ?? "Operator", expires);
    }
}
