using Auth.Domain.Entities;
using Auth.Domain.Helpers;

namespace Auth.Domain.Interfaces;

public interface IEventRepository
{
    Task<bool> EventExistsAsync(string memberbaseId);
    Task<Event>  AddEventAsync(Event model);
    IQueryable<Event> GetIQueryable();
    Task<IEnumerable<Event>> GetEventsAsync();
    Task<Event> GetEventAsync(Guid id);
}   