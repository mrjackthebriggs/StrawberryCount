using Microsoft.EntityFrameworkCore;
using StrawberryCount.Models;

namespace StrawberryCount.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Adds table to database
    public DbSet<User> Users {get; set;}
    public DbSet<Vote> Votes {get; set;}
    public DbSet<Poll> Polls {get; set;}
}