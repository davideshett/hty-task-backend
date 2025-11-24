namespace Auth.Contracts.Events;

public record UserLoggedInEvent(
    Guid UserId,
    string Email,
    DateTime LoginTime);