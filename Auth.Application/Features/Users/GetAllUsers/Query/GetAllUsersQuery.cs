using Auth.Application.DTOs;
using MediatR;

namespace Auth.Application.Features.Users.GetAllUsers.Query;

public record GetAllUsersQuery(): IRequest<IEnumerable<UserProfileDto>>;
