using System.ComponentModel.DataAnnotations;

namespace Booksd.Entities
{
    // Database table "Books". One row = one book.
    public class Book
    {
        [Key]
        public int Id { get; set; }                       // auto-increment primary key

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Author { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Genre { get; set; } = string.Empty;

        public bool IsBorrowed { get; set; } = false;

        [MaxLength(100)]
        public string? BorrowerName { get; set; }         // null when available
    }
}