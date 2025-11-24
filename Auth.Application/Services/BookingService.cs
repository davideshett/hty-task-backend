using Auth.Application.DTOs;
using Auth.Domain.Contract;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Auth.Application.Services;

public class BookingService: IBookingService
{
    private readonly IBookingRepository _repository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMemberBaseService _memberBaseService;

    public BookingService(IBookingRepository repository, UserManager<ApplicationUser> userManager, IMemberBaseService memberBaseService)
    {
        _repository = repository;
        _userManager = userManager;
        _memberBaseService = memberBaseService;
    }
    public async Task<Booking> AddAsync(AddBookingDto data)
    {
        var user = await _userManager.FindByEmailAsync(data.Email);
        var booking = new Booking
        {
            EventId = data.EventId,
            Booker = user.Id.ToString(),
            DateBooked = DateTime.Now,
            Status = "successful",
            Name = user.FirstName + " " + user.LastName,
            Email = data.Email,
            Note = data.Note,
        };
        var bookingData = await _repository.AddBooking(booking); 
        await _memberBaseService.CreateMemberAsync(new AddContactDto
        {
            EmailAddress = bookingData.Email,
            FirstName = user.FirstName,
            Surname = user.LastName,
            FullName = bookingData.Name
        });
        
        return bookingData;
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _repository.GetBookingsAsync();
    }
}