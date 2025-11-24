using Auth.Application.Features.Event.Dto;
using Auth.Domain.Entities;
using Auth.Domain.Helpers;
using Auth.Domain.Interfaces;

namespace Auth.Application.Services;

public class EventService:  IEventService
{
    private readonly IEventRepository _eventRepository;

    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<bool> EventExistsAsync(string memberbaseId)
    {
        return await _eventRepository.EventExistsAsync(memberbaseId);
    }

    public async Task<Event> CreateEventAsync(Event model)
    {
        var data = new Event
        {
            MemberbaseId = model.MemberbaseId,
            Title = model.Title,
            Location = model.Location,
            Summary = model.Summary,
            EventDate = model.EventDate,
            Capacity = model.Capacity,
        };
        return await _eventRepository.AddEventAsync(data);
    }

    public async Task<PagedList<Event>> GetEventsPaged(EventParams model)
    {
        var data = _eventRepository.GetIQueryable();

        if (!string.IsNullOrEmpty(model.Title))
        {
            data = data.Where(e => e.Title.Contains(model.Title));
        }

        if (!string.IsNullOrEmpty(model.Summary))
        {
            data = data.Where(e => e.Summary.Contains(model.Summary));
        }

        if (!string.IsNullOrEmpty(model.Location))
        {
            data = data.Where(e => e.Location.Contains(model.Location));
        }

        if (model.Capacity > 0)
        {
            data = data.Where(e => e.Capacity == model.Capacity);
        }

        if (model.EventDate.HasValue)
        {
            data = data.Where(e => e.EventDate.Date == model.EventDate.Value.Date);
        }
        
        return await PagedList<Event>.CreateAsync(data, model.PageNumber, model.PageSize); 
    }

    public async Task<Event> GetEventById(Guid id)
    {
        return await _eventRepository.GetEventAsync(id);
    }

    public async Task<IEnumerable<Event>> GetEvents()
    {
        return await _eventRepository.GetEventsAsync();
    }
}