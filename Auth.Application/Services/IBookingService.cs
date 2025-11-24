using Auth.Application.DTOs;
using Auth.Domain.Entities;

namespace Auth.Application.Services;

public interface IBookingService
{
    Task<Booking> AddAsync(AddBookingDto data);
    Task<IEnumerable<Booking>> GetAllAsync();
}