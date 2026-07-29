using LMSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(LibraryContext context)
        {
            context.Database.EnsureCreated();

            if (context.Books13.Any())
            {
                return;
            }

            var books = new Book[]
            {
                new Book
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    ISBN = "978-0743273565",
                    PublishedDate = new DateTime(1925, 4, 10),
                    IsAvailable = true
                },
                new Book
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    ISBN = "978-0061120084",
                    PublishedDate = new DateTime(1960, 7, 11),
                    IsAvailable = true
                },
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    ISBN = "978-0451524935",
                    PublishedDate = new DateTime(1949, 6, 8),
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Pride and Prejudice",
                    Author = "Jane Austen",
                    ISBN = "978-0141439518",
                    PublishedDate = new DateTime(1813, 1, 28),
                    IsAvailable = true
                },
                new Book
                {
                    Title = "The Catcher in the Rye",
                    Author = "J.D. Salinger",
                    ISBN = "978-0316769488",
                    PublishedDate = new DateTime(1951, 7, 16),
                    IsAvailable = true
                }
            };

            context.Books13.AddRange(books);
            context.SaveChanges();
        }
    }
}
