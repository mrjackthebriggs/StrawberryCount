using Microsoft.EntityFrameworkCore;
using StrawberryCount.Data;
using StrawberryCount.Models;

namespace StrawberryCount.Services;

public class PollService : IPollService
{
    private readonly AppDbContext _db;

    public PollService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Poll>> GetAllAsync() =>
        await _db.Polls.ToListAsync();

    public async Task<Poll?> GetByIdAsync(string id) =>
        await _db.Polls.FindAsync(id);

    public async Task<Poll> CreateAsync(Poll poll)
    {
        if(poll.User is not null && (poll.User.Id != poll.UserId)){
            poll.UserId = poll.User.Id;
        }
        _db.Polls.Add(poll);
        await _db.SaveChangesAsync();
        return poll;
    }

    public async Task<bool> UpdateAsync(string id, Poll poll)
    {
        var existing = await _db.Polls.FindAsync(id);

        // Can only be modified by the same guy who made it
        if (existing is not null && existing.UserId == poll.UserId){
            existing.Options = [.. poll.Options];
            await _db.SaveChangesAsync();
            return true;
        }
        
        return false;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var existing = await _db.Polls.FindAsync(id);
        if (existing is null) return false;

        _db.Polls.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}