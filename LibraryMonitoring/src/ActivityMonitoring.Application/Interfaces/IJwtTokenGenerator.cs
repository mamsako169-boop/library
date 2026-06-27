using ActivityMonitoring.Domain.Entities;

namespace ActivityMonitoring.Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) Generate(User user);
}
