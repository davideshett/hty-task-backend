using MediatR;

namespace Auth.Application.Features.Event.Query.GetEventById;

public record GetEventByIdQuery(Guid Id): IRequest<Domain.Entities.Event>;