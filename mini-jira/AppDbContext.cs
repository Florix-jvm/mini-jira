using Microsoft.EntityFrameworkCore;

namespace mini_jira;

public class AppDbContext : DbContext
{
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=mini-jira.db");
    }
}