using Auth.Application.Services;
using MediatR;

namespace Auth.Application.Features.Event.Query.GetAllEvents;

public class GetAllEventsHandler: IRequestHandler<GetAllEventsQuery, IEnumerable<Domain.Entities.Event>>
{
    private readonly IEventService _eventService;

    public GetAllEventsHandler(IEventService eventService)
    {
        _eventService = eventService;
    }
    public async Task<IEnumerable<Domain.Entities.Event>> Handle(GetAllEventsQuery request, CancellationToken cancellationToken)
    {
        return await _eventService.GetEvents();
    }
}