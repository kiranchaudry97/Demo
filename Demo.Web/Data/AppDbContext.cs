using System;
using Microsoft.EntityFrameworkCore;
using Demo.Models;

namespace Demo.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Boek> Boeken { get; set; }
    public DbSet<Klant> Klanten { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure database schema en seed data
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Boek>(b => {
            b.HasKey(x => x.Id);
            b.Property(x => x.Titel).IsRequired();
            b.Property(x => x.Prijs).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Klant>(k => {
            k.HasKey(x => x.Id);
            k.Property(x => x.Naam).IsRequired();
            k.Property(x => x.Email).IsRequired();
        });

        modelBuilder.Entity<Order>(o => {
            o.HasKey(x => x.Id);
            o.HasOne(x => x.Klant).WithMany().HasForeignKey("KlantId");
            o.HasOne(x => x.Boek).WithMany().HasForeignKey("BoekId");
            o.Property(x => x.TotaalPrijs).HasColumnType("decimal(18,2)");
        });

        // Seed sample books (prices in EUR)
        modelBuilder.Entity<Boek>().HasData(
            new Boek { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Titel = "C# in Depth", Prijs = 49.99m },
            new Boek { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Titel = "ASP.NET Core Unleashed", Prijs = 59.50m },
            new Boek { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Titel = "Entity Framework Core Cookbook", Prijs = 39.00m },
            new Boek { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Titel = "Pro LINQ", Prijs = 34.95m },
            new Boek { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Titel = "Design Patterns in C#", Prijs = 45.00m },
            new Boek { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Titel = "Clean Code C# Edition", Prijs = 42.50m },
            new Boek { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Titel = "Concurrency in .NET", Prijs = 54.00m },
            new Boek { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Titel = "Microservices with .NET", Prijs = 61.25m },
            new Boek { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Titel = "Practical Azure", Prijs = 57.75m },
            new Boek { Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"), Titel = "Refactoring .NET", Prijs = 48.00m },
            new Boek { Id = Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffffffffff"), Titel = "Docker for .NET Developers", Prijs = 36.50m },
            new Boek { Id = Guid.Parse("cccccccc-dddd-eeee-ffff-000000000000"), Titel = "Advanced ASP.NET Core", Prijs = 64.00m }
        );

        // Seed a sample klant
        modelBuilder.Entity<Klant>().HasData(
            new Klant { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Naam = "Demo Klant", Email = "demo@example.com", Adres = "Demo Straat 1" }
        );
    }
}
