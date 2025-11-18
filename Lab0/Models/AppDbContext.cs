using Microsoft.EntityFrameworkCore;
using Lab0.Models;

namespace Lab0.Models;

public class AppDbContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(@"Data Source=d:\data\Conacts-gr1.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>()
            .HasData(
                new Contact()
                {
                    Id = 1,
                    Email = "bro@example.com",
                    Name = "Bro"
                },
                new Contact()
                {
                    Id = 2,
                    Email = "mum@example.com",
                    Name = "Mum"
                },
                new Contact()
                {
                    Id = 3,
                    Email = "gum@example.com",
                    Name = "Gum"
                }
                
            );
        modelBuilder.Entity<Organization>()
            .HasData(
                new Organization()
                {
                    Id = 1,
                    Name = "Wsei",
                    Address = "kraków"
                },
                new Organization()
                {
                    Id = 2,
                    Name = "PKP",
                    Address = "Polska"
                }
            );
    }

public DbSet<Lab0.Models.Organization> Organization { get; set; } = default!;
}