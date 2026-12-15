using Microsoft.EntityFrameworkCore;

namespace MiniJira.Api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
}