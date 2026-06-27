namespace ActivityMonitoring.Application.DTO;

public record AuthResultDto(string Token, string UserName, string Role, DateTime ExpiresAt);
