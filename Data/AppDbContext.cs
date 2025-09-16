using BookStoreGraphQL.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreGraphQL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //// Traditional
        //public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books => Set<Book>();

        // Modern (expression-bodied)
        public DbSet<Author> Authors => Set<Author>();
    }
}
