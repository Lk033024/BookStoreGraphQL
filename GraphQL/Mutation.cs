using BookStoreGraphQL.Data;
using BookStoreGraphQL.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreGraphQL.GraphQL
{
    public class Mutation
    {
        public async Task<Author> AddAuthAsync(string name, [Service] IDbContextFactory<AppDbContext> factory)
        {
            await using var context = factory.CreateDbContext();
            var author = new Author { Name = name };
            context.Authors.Add(author);
            await context.SaveChangesAsync();
            return author;
        }

        public async Task<Book> AddBookAysnc(string title, string genre, int authorId, [Service] IDbContextFactory<AppDbContext> factory)
        {
            await using var context = factory.CreateDbContext();

            var author = await context.Authors.FindAsync(authorId);
            if(author is null) 
            {
                throw new GraphQLException(
                    ErrorBuilder.New()
                    .SetMessage($"Author with ID {authorId} not found")
                    .Build());
            }

            var book = new Book { Title = title, Genre = genre, AuthorId = authorId };
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return await context.Books.Include(b => b.Author).FirstAsync(b => b.Id == book.Id);
        }
    }
}
