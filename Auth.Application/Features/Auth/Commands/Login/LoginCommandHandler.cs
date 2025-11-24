using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Auth.Contracts.Events;
using Auth.Domain.Entities;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Auth.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly IPublishEndpoint _publishEndpoint;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        IPublishEndpoint publishEndpoint)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find user by email
        var user = await _userManager.FindByEmailAsync(request.LoginData.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Check if user is deleted
        if (user.IsDeleted)
        {
            throw new UnauthorizedAccessException("User account is inactive");
        }

        // Verify password
        var result = await _signInManager.CheckPasswordSignInAsync(user, request.LoginData.Password, false);
        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Generate tokens
        var token = await _jwtService.GenerateTokenAsync(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Publish user logged in event
        await _publishEndpoint.Publish(new UserLoggedInEvent(
            user.Id,
            user.Email!,
            DateTime.UtcNow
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