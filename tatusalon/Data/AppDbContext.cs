using Microsoft.EntityFrameworkCore;
using tatusalon.Models;

namespace tatusalon.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Artist> Artists { get; set; }
    public DbSet<Work> Works { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<User> Users { get; set; }
}
