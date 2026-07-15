using DuettUsers.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DuettUsers.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
