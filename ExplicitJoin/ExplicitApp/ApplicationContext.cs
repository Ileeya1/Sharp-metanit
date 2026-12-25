using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
public class ApplicationContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
        .UseLazyLoadingProxies()
        .UseSqlite("Data Source=explicitjoin.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}