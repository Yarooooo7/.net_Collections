using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Library
    {

        public List<Book> Books { get; set; } = new List<Book>();

        public Dictionary<int, User> Users { get; set; } = new Dictionary<int, User>();

        public Queue<int> BorrowingQueue { get; set; } = new Queue<int>();

        public Stack<Book> ReturnStack { get; set; } = new Stack<Book>();

        //Store and retrieve key-value pairs in a Hashtable
        public Hashtable Info { get; set; } = new Hashtable();
        public void AddBook(Book book)
        {
            Books.Add(book);
        }
        public void AddUser(User user)
        {
            Users[user.Id] = user;
        }

        public void BorrowBook(int userId,int bookId)
        {
            foreach (var b in Books)
            {
                if (b.Id == bookId)
                {
                    if (Users.ContainsKey(userId))
                    {
                        BorrowingQueue.Enqueue(userId);
                        Books.Remove(b);
                        Console.WriteLine($"User {userId} borrowed book '{b.Title}'");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("User not found.");
                        return;
                    }
                }
            }
            Console.WriteLine(" Book not found.");
        }
        public void ReturnBook(Book book)
        {
            Books.Add(book);
            ReturnStack.Push(book);
            Console.WriteLine($"Book '{book.Title}' returned.");
        }

        //Store some information/configuration, e.g. library open hours, number of books in stock in Hashtable
        public void AddInfo(string key, string value)
        {
            Info[key] = value;
        }

        // Retrieve and display information
        public string ShowInfo(string key)
        {
            return (string)Info[key];
        }

        //Show the current borrowing queue.
        public void ShowBorrowingQueue()
        {
            Console.WriteLine("Current Borrowing Queue:");
            foreach (var userId in BorrowingQueue)
            {
                Console.WriteLine($"User ID: {userId} User Name: {Users[userId].Name}");

            }
        }

        //Show the first three stack of returned books.
        public void Show3ReturnStack()
        {
            
            
            Console.WriteLine("Last three of Returned Books:");
            var arr = ReturnStack.ToArray();
            for (int i = 0; i < 3 && i < arr.Length; i++)
            {
                var book = arr[i];
                Console.WriteLine($"Book ID: {book.Id}, Title: {book.Title}, Author: {book.Author}");
            }

        }

        //display all books in the library
        public void DisplayBooks()
        {
            Console.WriteLine("Books in the Library:");
            foreach (var book in Books)
            {
                Console.WriteLine($"Book ID: {book.Id}, Title: {book.Title}, Author: {book.Author}");
            }
        }

        //display all users in the library
        public void DisplayUsers()
        {
            Console.WriteLine("Users in the Library:");
            foreach (var user in Users.Values)
            {
                Console.WriteLine($"User ID: {user.Id}, Name: {user.Name}");
            }
        }
    }
}
