using Auth.Application.DTOs;
using MediatR;

namespace Auth.Application.Features.Auth.Commands.RegisterUser;

public record RegisterUserCommand(RegisterUserDto RegisterData) : IRequest<AuthResponseDto>;