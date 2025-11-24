using Auth.Domain.Entities;

namespace Auth.Domain.Interfaces;

public interface IBookingRepository
{
    Task<Booking> AddBooking(Booking booking);
    Task<IEnumerable<Booking>> GetBookingsAsync();
}