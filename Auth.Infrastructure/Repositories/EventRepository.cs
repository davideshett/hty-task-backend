using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Repositories;

public class EventRepository: IEventRepository
{
    private readonly ApplicationDbContext _dbContext;

    public EventRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> EventExistsAsync(string memberbaseId)
    {
        return await _dbContext.Events.AnyAsync(x => x.MemberbaseId.Equals(memberbaseId));
    }

    public async Task<Event> AddEventAsync(Event model)
    {
        await _dbContext.Events.AddAsync(model);
        await _dbContext.SaveChangesAsync();
        return model;
    }

    public IQueryable<Event> GetIQueryable()
    {
        return _dbContext.Events.AsQueryable();
    }

    public async Task<IEnumerable<Event>> GetEventsAsync()
    {
        return await _dbContext.Events.ToListAsync();
    }

    public async Task<Event> GetEventAsync(Guid id)
    {
        return await _dbContext.Events.FindAsync(id);
    }
}