using Auth.Application.Services;
using MediatR;

namespace Auth.Application.Features.Event.Query.GetEventById;

public class GetEventByIdHandler:  IRequestHandler<GetEventByIdQuery, Domain.Entities.Event>
{
    private readonly IEventService _eventService;

    public GetEventByIdHandler(IEventService eventService)
    {
        _eventService = eventService;
    }
    public async Task<Domain.Entities.Event> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var data = await _eventService.GetEventById(request.Id);
        if (data == null)
        {
            return null;
        }
        
        return data;
    }
}