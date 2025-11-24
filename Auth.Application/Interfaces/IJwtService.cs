using Auth.Domain.Entities;

namespace Auth.Application.Interfaces;

public interface IJwtService
{
    Task<string> GenerateTokenAsync(ApplicationUser user);
    string GenerateRefreshToken();
    Task<bool> ValidateTokenAsync(string token);
}