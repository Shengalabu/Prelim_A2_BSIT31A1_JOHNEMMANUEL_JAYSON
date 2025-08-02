namespace Prelim_A1_BSIT31A1_johnemmenuel_jayson_activity2.Models
{
    public class User
    {
        public string Name { get; set; }

        public Book[] BorrowedBooks { get; set; }

        public User()
        {
            BorrowedBooks = new Book[0]; 
        }

        public void BorrowBook(Book book)
        {
            var tempList = BorrowedBooks.ToList(); 
            tempList.Add(book); 
            BorrowedBooks = tempList.ToArray(); 
        }
    }



}
