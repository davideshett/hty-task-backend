namespace Auth.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; }
    public string EventId { get; set; } 
    public string Booker { get; set; } = string.Empty;
    public DateTime DateBooked { get; set; } = DateTime.Now;
    public string Status { get; set; } = string.Empty;
    public string Name { get; set; }
    public string Email { get; set; }
    public string Note { get; set; }
}