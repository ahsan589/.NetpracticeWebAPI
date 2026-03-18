using Microsoft.EntityFrameworkCore;
using practiceapi.Models;

namespace practiceapi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hotel> Hotels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hotel>().HasData(
                new Hotel
                {
                    Id = 1,
                    Name = "Hotel California",
                    Description = "Such a lovely place",
                    Address = "42 Sunset Blvd",
                    City = "Los Angeles"
                },
                new Hotel
                {
                    Id = 2,
                    Name = "The Grand Budapest Hotel",
                    Description = "A luxurious stay in the mountains",
                    Address = "1 Alpine Way",
                    City = "Zubrowka"
                }
            );
        }
    }
}
