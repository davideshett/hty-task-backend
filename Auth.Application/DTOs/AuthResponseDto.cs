namespace Auth.Application.DTOs;

public record AuthResponseDto(
    Guid UserId,
    string Email,
    string Token,
    string RefreshToken,
    DateTime ExpiresAt);