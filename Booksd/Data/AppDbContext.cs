using System.Collections.Generic;
using System.Reflection.Emit;
using Booksd.Entities;
using Microsoft.EntityFrameworkCore;

namespace Booksd.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Book> Books => Set<Book>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Same 6 seed books as BookStore, inserted by the first migration.
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Genre = "Tech" },
                new Book { Id = 2, Title = "Dune", Author = "Frank Herbert", Genre = "Sci-Fi" },
                new Book { Id = 3, Title = "Sapiens", Author = "Yuval Noah Harari", Genre = "History" },
                new Book { Id = 4, Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = "Fiction" },
                new Book { Id = 5, Title = "Atomic Habits", Author = "James Clear", Genre = "Non-Fiction" },
                new Book { Id = 6, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Genre = "Tech" }
            );
        }
    }
}