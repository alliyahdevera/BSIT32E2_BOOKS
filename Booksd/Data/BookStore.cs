using Booksd.DTO;

namespace Booksd.Data
{
    public static class BookStore
    {
        public static readonly List<GETBookDTO> Books = new()
        {
            new() { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Genre = "Tech" },
            new() { Id = 2, Title = "Dune", Author = "Frank Herbert", Genre = "Sci-Fi" },
            new() { Id = 3, Title = "Sapiens", Author = "Yuval Noah Harari", Genre = "History" },
            new() { Id = 4, Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = "Fiction" },
            new() { Id = 5, Title = "Atomic Habits", Author = "James Clear", Genre = "Non-Fiction" },
            new() { Id = 6, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Genre = "Tech" },
        };
    }
}
