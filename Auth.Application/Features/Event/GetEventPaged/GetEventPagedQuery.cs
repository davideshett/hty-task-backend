using Auth.Application.Features.Event.Dto;
using Auth.Domain.Helpers;
using MediatR;

namespace Auth.Application.Features.Event.GetEventPaged;

public record GetEventPagedQuery(EventParams Model): IRequest<PagedList<Domain.Entities.Event>>;