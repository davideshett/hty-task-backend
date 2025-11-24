using Auth.Application.DTOs;
using Auth.Domain.Entities;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Features.Users.GetAllUsers.Query;

public class GetAllUsersHandler:  IRequestHandler<GetAllUsersQuery, IEnumerable<UserProfileDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public GetAllUsersHandler(UserManager<ApplicationUser> userManager, IMapper mapper)
    {
        _userManager = userManager;
        _mapper = mapper;
    }
    public async Task<IEnumerable<UserProfileDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userManager.Users.ToListAsync(cancellationToken);
        var result = _mapper.Map<IEnumerable<UserProfileDto>>(users);
        return result;
    }
}