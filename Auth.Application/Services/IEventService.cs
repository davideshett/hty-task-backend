using Auth.Application.Features.Event.Dto;
using Auth.Domain.Entities;
using Auth.Domain.Helpers;

namespace Auth.Application.Services;

public interface IEventService
{
    Task<bool> EventExistsAsync(string memberbaseId);
    Task<Event> CreateEventAsync(Event model);
    Task<PagedList<Event>> GetEventsPaged(EventParams model);
    Task<Event> GetEventById(Guid id);
    Task<IEnumerable<Event>> GetEvents();
}