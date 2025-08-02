namespace Prelim_A1_BSIT31A1_johnemmenuel_jayson_activity2.Models
{
    public class Library
    {
        // List of books in the library
        public List<Book> Books { get; set; }

        // Constructor to initialize the list
        public Library()
        {
            Books = new List<Book>(); // Initializes with an empty list
        }

        // Method to add a book to the library
        public void AddBook(Book book)
        {
            Books.Add(book); // Adds a book to the list
        }

        // Method to list all books in the library
        public void ListBooks()
        {
            foreach (var book in Books)
            {
                Console.WriteLine($"Title: {book.Title}, Author: {book.Author.Name}");
            }
        }
    }

}
