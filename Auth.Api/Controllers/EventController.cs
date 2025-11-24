using System.Net;
using Auth.Api.Helpers;
using Auth.Application.Features.Event.Dto;
using Auth.Application.Features.Event.GetEventPaged;
using Auth.Application.Features.Event.Query.GetAllEvents;
using Auth.Application.Features.Event.Query.GetEventById;
using Auth.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[AllowAnonymous]
[Route("api/v1/[controller]")]
[ApiController]
public class EventController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents()
    {
        var query = new GetAllEventsQuery();
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPagedEvents([FromQuery] EventParams model)
    {
        var query = new GetEventPagedQuery(model);
        var result = await _mediator.Send(query);

        Response.AddPagination(result.CurrentPage, result.PageSize,
            result.TotalCount, result.TotalPages);

        return Ok(new
        {
            result.CurrentPage,
            result.PageSize,
            result.TotalCount,
            result.TotalPages,
            Message = "Success",
            StatusCode = HttpStatusCode.OK,
            IsSuccessful = true,
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEvent(Guid id)
    {
        var query = new GetEventByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}