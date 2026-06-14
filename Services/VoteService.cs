using Microsoft.EntityFrameworkCore;
using StrawberryCount.Data;
using StrawberryCount.Models;

namespace StrawberryCount.Services;

public class VoteService : IVoteService
{
    private readonly AppDbContext _db;

    public VoteService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Vote>> GetAllAsync() =>
        await _db.Votes.ToListAsync();

    public async Task<Vote?> GetByIdAsync(int id) =>
        await _db.Votes.FindAsync(id);

    // Need to check if several things exist before adding, poll and user needs to exist. 
    // or at least poll and create user on vote
    public async Task<Vote> CreateAsync(Vote vote)
    {
        if(vote.User is not null && (vote.User.Id != vote.UserId)){
            vote.UserId = vote.User.Id;
        }
        if(vote.Poll is not null && (vote.Poll.Id != vote.PollId) ){
            vote.PollId = vote.Poll.Id;
        }
        _db.Votes.Add(vote);
        await _db.SaveChangesAsync();
        return vote;
    }

    public async Task<bool> UpdateAsync(int id, Vote vote)
    {
        var existing = await _db.Votes.FindAsync(id);

        // Can only be modified by the same guy who made it
        if (existing is not null && existing.UserId == vote.UserId){
            existing.Option = vote.Option;
            await _db.SaveChangesAsync();
            return true;
        }
        
        return false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Votes.FindAsync(id);
        if (existing is null) return false;

        _db.Votes.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}