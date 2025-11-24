using Auth.Application.DTOs;
using Auth.Application.Features.Users.GetAllUsers.Query;
using Auth.Application.Services;
using Auth.Domain.Contract;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController: ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMemberBaseService _memberBaseService;

    public UserController(IMediator mediator,IMemberBaseService memberBaseService)
    {
        _mediator = mediator;
        _memberBaseService = memberBaseService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetUsers()
    {
        var result = await _mediator.Send(new GetAllUsersQuery());
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> CreateUser(AddContactDto model)
    {
        var data = await _memberBaseService.CreateMemberAsync(model);
        return Ok(data);
    }
}