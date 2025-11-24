using Auth.Application.DTOs;
using MediatR;

namespace Auth.Application.Features.Auth.Commands.Login;

public record LoginCommand(LoginDto LoginData) : IRequest<AuthResponseDto>;