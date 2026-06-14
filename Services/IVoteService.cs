using StrawberryCount.Models;

namespace StrawberryCount.Services;

public interface IVoteService
{
    Task<List<Vote>> GetAllAsync();
    Task<Vote?> GetByIdAsync(int id);
    Task<Vote> CreateAsync(Vote vote);
    Task<bool> UpdateAsync(int id, Vote vote);
    Task<bool> DeleteAsync(int id);
}