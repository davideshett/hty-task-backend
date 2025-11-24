using Auth.Domain.Contract;
using AutoMapper.Execution;

namespace Auth.Application.Services;

public interface IMemberBaseService
{
    Task<string> CreateMemberAsync(AddContactDto model);
}