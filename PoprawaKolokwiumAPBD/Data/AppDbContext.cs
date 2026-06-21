using Microsoft.EntityFrameworkCore;
using PoprawaKolokwiumAPBD.Entities;

namespace PoprawaKolokwiumAPBD.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Backpack> Backpacks { get; set; } = null!;
    public DbSet<Item> Items { get; set; } = null!;
    public DbSet<Character> Characters { get; set; } = null!;
    public DbSet<Title> Titles { get; set; } = null!;
    public DbSet<Item> CharacterTitle { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>().HasData(new List<Item>()
        {
            new Item() { ItemId = 1, Name = "Sword", Weight = 10 },
            new Item() { ItemId = 2, Name = "Shield", Weight = 15 }
        });
        modelBuilder.Entity<Title>().HasData(new List<Title>()
        {
            new Title() { TitleId = 1, Name = "Warrior" },
            new Title() { TitleId = 2, Name = "Mage" }
        });
        modelBuilder.Entity<Character>().HasData(new List<Character>()
        {
            new Character { CharacterId = 1, FirstName = "John", LastName = "Kowalski", CurrentWeight = 100, MaxWeight = 120},
            new Character { CharacterId = 2, FirstName = "Jane", LastName = "Doe", CurrentWeight = 80, MaxWeight = 100}
        });
        modelBuilder.Entity<Backpack>().HasData(new List<Backpack>()
        {
            new Backpack {  CharacterId = 1, ItemId = 1, Amount = 10 },
            new Backpack { CharacterId = 2, ItemId = 2, Amount = 5 }
        });
        modelBuilder.Entity<CharacterTitle>().HasData(new List<CharacterTitle>()
        {
            new CharacterTitle { CharacterId = 1, TitleId = 1, AcquiredAt = new DateTime(2024, 10, 5)},
            new CharacterTitle { CharacterId = 2, TitleId = 2, AcquiredAt = new DateTime(2026, 2, 10) }
        });

        base.OnModelCreating(modelBuilder);
    }

}
