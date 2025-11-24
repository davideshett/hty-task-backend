using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Auth.Contracts.Events;
using Auth.Domain.Entities;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Auth.Application.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IPublishEndpoint _publishEndpoint;

    public RegisterUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IPublishEndpoint publishEndpoint)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<AuthResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // Check if user already exists
        var existingUser = await _userManager.FindByEmailAsync(request.RegisterData.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException("User with this email already exists");
        }

        var user = new ApplicationUser
        {
            UserName = request.RegisterData.Email,
            Email = request.RegisterData.Email,
            FirstName = request.RegisterData.FirstName,
            LastName = request.RegisterData.LastName,
            EmailConfirmed = true // For demo purposes - in production, implement email confirmation
        };

        var result = await _userManager.CreateAsync(user, request.RegisterData.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        var token = await _jwtService.GenerateTokenAsync(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Publish user registered event
        await _publishEndpoint.Publish(new UserRegisteredEvent(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName
        ), cancellationToken);

        return new AuthResponseDto(
            user.Id,
            user.Email!,
            token,
            refreshToken,
            DateTime.UtcNow.AddHours(24)
        );
    }
}