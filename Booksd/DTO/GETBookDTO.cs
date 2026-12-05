namespace Booksd.DTO
{
    public class GETBookDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public bool IsBorrowed { get; set; }
        public string? BorrowerName { get; set; }
    }
}
