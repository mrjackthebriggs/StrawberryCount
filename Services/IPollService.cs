using StrawberryCount.Models;

namespace StrawberryCount.Services;

public interface IPollService
{
    Task<List<Poll>> GetAllAsync();
    Task<Poll?> GetByIdAsync(string id);
    Task<Poll> CreateAsync(Poll poll);
    Task<bool> UpdateAsync(string id, Poll poll);
    Task<bool> DeleteAsync(string id);
}