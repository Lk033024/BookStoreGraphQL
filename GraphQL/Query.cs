using BookStoreGraphQL.Data;
using BookStoreGraphQL.Models;
using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
namespace BookStoreGraphQL.GraphQL
{
    public class Query
    {
        [UseFiltering]
        [UseSorting]
        public IQueryable<Book> GetBooks([Service] IDbContextFactory<AppDbContext> factory)
        {
            var context = factory.CreateDbContext();
            return context.Books; 
        }

        [UseFiltering]
        [UseSorting]
        public IQueryable<Author> GetAuthors([Service] IDbContextFactory<AppDbContext> factory) 
        {
            var context = factory.CreateDbContext();
            return context.Authors.Include(b=> b.Books);
        }
    }
}
