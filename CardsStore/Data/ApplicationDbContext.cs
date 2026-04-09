using CardsStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CardsStore.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Magic", Description = "Magical cards", IconPath = "", GradientClass = "magic-gradient", CardCount = 0 },
                new Category { Id = 2, Name = "Monster", Description = "Monster cards", IconPath = "", GradientClass = "monster-gradient", CardCount = 0 },
                new Category { Id = 3, Name = "Trap", Description = "Trap cards", IconPath = "", GradientClass = "trap-gradient", CardCount = 0 }
            );

            // Seed cards
            modelBuilder.Entity<Card>().HasData(
                new Card { Id = 1, Title = "Blue-Eyes White Dragon", ShortDescription = "Powerful dragon", Price = 50.00m, ImageUrl = "https://example.com/blue-eyes.jpg", RarityBadge = "Ultra Rare", IsHot = true, IsFavorite = false, CategoryId = 2 },
                new Card { Id = 2, Title = "Dark Magician", ShortDescription = "Classic magician", Price = 30.00m, ImageUrl = "https://example.com/dark-magician.jpg", RarityBadge = "Rare", IsHot = false, IsFavorite = true, CategoryId = 1 },
                new Card { Id = 3, Title = "Mirror Force", ShortDescription = "Trap card", Price = 20.00m, ImageUrl = "https://example.com/mirror-force.jpg", RarityBadge = "Common", IsHot = false, IsFavorite = false, CategoryId = 3 }
            );
        }
    }
}
