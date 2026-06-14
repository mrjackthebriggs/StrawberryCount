using Microsoft.EntityFrameworkCore;
using StrawberryCount.Data;
using StrawberryCount.Models;

namespace StrawberryCount.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<User>> GetAllAsync() =>
        await _db.Users.ToListAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await _db.Users.FindAsync(id);

    public async Task<User> CreateAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> UpdateAsync(string id, User user)
    {
        var existing = await _db.Users.FindAsync(id);
        if (existing is null) return false;

        existing.FirstName = user.FirstName;
        existing.LastName = user.LastName;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var existing = await _db.Users.FindAsync(id);
        if (existing is null) return false;

        _db.Users.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}