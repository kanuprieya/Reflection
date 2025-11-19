//To Connect the Database and the Entity "Favorite" in Models and composite key

using Microsoft.EntityFrameworkCore;
using Reflection.Models.Entities;

namespace Reflection.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { 
        }

        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite key on Favorite
            modelBuilder.Entity<Favorite>()
                .HasKey(f => new { f.TrackId, f.Username });

            // Define the relationship: Favorite -> User (many-to-one)
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.Username)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}