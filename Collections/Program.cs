namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Library library = new Library();
            // Add some books
            
            Book book1 = new Book { Id = 1, Title = "1984", Author = "George Orwell" };
            Book book2 = new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee" };
            Book book3 = new Book { Id = 3, Title = "Pride and Prejudice", Author = "Jane Austen" };
            Book book4 = new Book { Id = 4, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" };
            Book book5 = new Book { Id = 5, Title = "Moby Dick", Author = "Herman Melville" };

            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(book3);
            library.AddBook(book4);
            library.AddBook(book5);

            // Add some users
            User user1 = new User { Id = 011, Name = "Alice" };
            User user2 = new User { Id = 012, Name = "Bob" };
            User user3 = new User { Id = 013, Name = "Charlie" };
            User user4 = new User { Id = 014, Name = "David" };
            
            library.AddUser(user1);
            library.AddUser(user2);
            library.AddUser(user3);
            library.AddUser(user4);
            // Borrow a book
            library.BorrowBook(011, 2); // Alice borrows "To Kill a Mockingbird"
            library.BorrowBook(012, 3); // Bob borrows "Pride and Prejudice"
            library.BorrowBook(013, 1); // Charlie borrows "1984"
            library.BorrowBook(013, 10); // Book not found
            library.BorrowBook(015, 1); // User not found

            // Return a book
            library.ReturnBook(book2);
            library.ReturnBook(book3);
            library.ReturnBook(book1);

            // Add some information
            library.AddInfo("OpenHours", "9 AM - 5 PM");
            
            library.AddInfo("Location", "123 Library St.");

            // Retrieve and display information
            library.ShowInfo("OpenHours");
            library.ShowInfo("Location");

            //Show the current borrowing queue.
            library.ShowBorrowingQueue();

            //Show the last 3 returned books.
            library.Show3ReturnStack();

            // Display all books in the library
            library.DisplayBooks();
            library.DisplayUsers();





        }
    }
}
