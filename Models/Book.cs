namespace BookStoreGraphQL.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = default;
        public string Genre { get; set; }
        public int AuthorId { get; set;}
        public Author Author { get; set; }
    }
}
