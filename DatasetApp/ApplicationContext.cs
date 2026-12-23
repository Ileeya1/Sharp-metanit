using Microsoft.EntityFrameworkCore;
public class ApplicationContext : DbContext
{

    public DbSet<User> Users => Set<User>();
    public DbSet<Company> Companies => Set<Company>();
    public ApplicationContext()
    {
        Database.EnsureDeleted();
        Database.EnsureCreated();
    }
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=app.db");
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<Company>().HasKey(c => c.Id);

        Company company1 = new Company { Id = 1, Name = "Company A" };
        Company company2 = new Company { Id = 2, Name = "Company B" };

        modelBuilder.Entity<Company>().HasData(company1, company2);
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Alice", CompanyId = 1 },
            new User { Id = 2, Name = "Bob", CompanyId = 2 }
        );


    }
}