using MediatR;

namespace Auth.Application.Features.Event.Query.GetAllEvents;

public record GetAllEventsQuery():  IRequest<IEnumerable<Domain.Entities.Event>>;