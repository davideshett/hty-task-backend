using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auth.Domain.Interfaces;

public interface IApplicationDbContext
{
    DbSet<ApplicationUser> Users { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}