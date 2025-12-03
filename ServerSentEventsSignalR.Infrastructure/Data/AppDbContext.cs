using Microsoft.EntityFrameworkCore;
using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
}
