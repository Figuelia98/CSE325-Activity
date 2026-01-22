using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Data
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movie { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "The Shawshank Redemption",
                    ReleaseDate = new DateTime(1994, 10, 14),
                    Genre = "Drama",
                    Price = 9.99m,
                    Rating = "R"
                },
                new Movie
                {
                    Id = 2,
                    Title = "The Dark Knight",
                    ReleaseDate = new DateTime(2008, 7, 18),
                    Genre = "Action",
                    Price = 12.99m,
                    Rating = "PG13"
                },
                new Movie
                {
                    Id = 3,
                    Title = "Inception",
                    ReleaseDate = new DateTime(2010, 7, 16),
                    Genre = "Sci Fi",
                    Price = 11.99m,
                    Rating = "PG13"
                },
                new Movie
                {
                    Id = 4,
                    Title = "Forrest Gump",
                    ReleaseDate = new DateTime(1994, 7, 6),
                    Genre = "Drama",
                    Price = 9.99m,
                    Rating = "PG13"
                }
            );
        }
    }
}
