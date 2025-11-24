using Auth.Application.DTOs;
using Auth.Application.Services;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[Route("api/v1/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _bookingService.GetAllAsync();
        return Ok(data);
    }


    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] AddBookingDto booking)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        if (booking.Email is null)
        {
            return BadRequest(new
            {
                Message = "Email is required."
            });
        }

        var data = await _bookingService.AddAsync(booking);
        return Ok(data);
    }
}