using Microsoft.AspNetCore.Mvc;
using Prelim_A1_BSIT31A1_johnemmenuel_jayson_activity2.Models;

namespace Prelim_A1_BSIT31A1_johnemmenuel_jayson_activity2.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {

            // Create an instance of the Library class
            var lib = new Library();  // Ensure it's initialized

            // Create authors
            var author1 = new Author { Name = "J.K. Rowling" };
            var author2 = new Author { Name = "George Orwell" };
            var author3 = new Author { Name = "J.R.R. Tolkien" };
            var author4 = new Author { Name = "Agatha Christie" };
            var author5 = new Author { Name = "Isaac Asimov" };
            var author6 = new Author { Name = "Mark Twain" };
            var author7 = new Author { Name = "H.G. Wells" };
            var author8 = new Author { Name = "F. Scott Fitzgerald" };
            var author9 = new Author { Name = "Jane Austen" };
            var author10 = new Author { Name = "Harper Lee" };

            // Create books with genres
            var book1 = new Book
            {
                Title = "Harry Potter and the Sorcerer's Stone",
                Author = author1,
                BookGenre = Genre.Fantasy,
                LastBorrowed = DateTime.Now.AddDays(-10),
                LastReturned = DateTime.Now.AddDays(-5)
            };

            var book2 = new Book
            {
                Title = "1984",
                Author = author2,
                BookGenre = Genre.ScienceFiction,
                LastBorrowed = DateTime.Now.AddDays(-15),
                LastReturned = DateTime.Now.AddDays(-7)
            };

            var book3 = new Book
            {
                Title = "The Hobbit",
                Author = author3,
                BookGenre = Genre.Fantasy,
                LastBorrowed = DateTime.Now.AddDays(-20),
                LastReturned = DateTime.Now.AddDays(-10)
            };

            var book4 = new Book
            {
                Title = "Murder on the Orient Express",
                Author = author4,
                BookGenre = Genre.Mystery,
                LastBorrowed = DateTime.Now.AddDays(-25),
                LastReturned = DateTime.Now.AddDays(-12)
            };

            var book5 = new Book
            {
                Title = "Foundation",
                Author = author5,
                BookGenre = Genre.ScienceFiction,
                LastBorrowed = DateTime.Now.AddDays(-30),
                LastReturned = DateTime.Now.AddDays(-20)
            };

            var book6 = new Book
            {
                Title = "Adventures of Huckleberry Finn",
                Author = author6,
                BookGenre = Genre.Classic,
                LastBorrowed = DateTime.Now.AddDays(-35),
                LastReturned = DateTime.Now.AddDays(-25)
            };

            var book7 = new Book
            {
                Title = "The War of the Worlds",
                Author = author7,
                BookGenre = Genre.ScienceFiction,
                LastBorrowed = DateTime.Now.AddDays(-40),
                LastReturned = DateTime.Now.AddDays(-30)
            };

            var book8 = new Book
            {
                Title = "The Great Gatsby",
                Author = author8,
                BookGenre = Genre.Historical,
                LastBorrowed = DateTime.Now.AddDays(-45),
                LastReturned = DateTime.Now.AddDays(-35)
            };

            var book9 = new Book
            {
                Title = "Pride and Prejudice",
                Author = author9,
                BookGenre = Genre.Romance,
                LastBorrowed = DateTime.Now.AddDays(-50),
                LastReturned = DateTime.Now.AddDays(-40)
            };

            var book10 = new Book
            {
                Title = "To Kill a Mockingbird",
                Author = author10,
                BookGenre = Genre.Classic,
                LastBorrowed = DateTime.Now.AddDays(-55),
                LastReturned = DateTime.Now.AddDays(-45)
            };

            // Add books to the library
            lib.AddBook(book1);
            lib.AddBook(book2);
            lib.AddBook(book3);
            lib.AddBook(book4);
            lib.AddBook(book5);
            lib.AddBook(book6);
            lib.AddBook(book7);
            lib.AddBook(book8);
            lib.AddBook(book9);
            lib.AddBook(book10);

            // Ensure that the library is not null
            if (lib.Books == null)
            {
                lib.Books = new List<Book>();  // Initialize if necessary
            }

            // Pass the library instance to the view
            return View(lib);
        }
    }
}
