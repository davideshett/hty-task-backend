using Auth.Application.DTOs;
using Auth.Domain.Entities;
using AutoMapper;

namespace Auth.Application.Features.Users.GetAllUsers.Mapping;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<ApplicationUser, UserProfileDto>().ReverseMap();
    }
}