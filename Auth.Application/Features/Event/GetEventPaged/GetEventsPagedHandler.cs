using Auth.Application.Services;
using Auth.Domain.Helpers;
using MediatR;

namespace Auth.Application.Features.Event.GetEventPaged;

public class GetEventsPagedHandler: IRequestHandler<GetEventPagedQuery, PagedList<Domain.Entities.Event>>
{
    private readonly IEventService _eventService;

    public GetEventsPagedHandler(IEventService eventService)
    {
        _eventService = eventService;
    }
    public async Task<PagedList<Domain.Entities.Event>> Handle(GetEventPagedQuery request, CancellationToken cancellationToken)
    {
        return await _eventService.GetEventsPaged(request.Model);
    }
}