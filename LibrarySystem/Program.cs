using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    class Book
    {
        public string Title { get; }
        public string Author { get; }
        public bool IsBorrowed { get; private set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            IsBorrowed = false;
        }

        public bool Borrow()
        {
            if (IsBorrowed) return false;
            IsBorrowed = true;
            return true;
        }

        public bool Return()
        {
            if (!IsBorrowed) return false;
            IsBorrowed = false;
            return true;
        }
    }

    class Program
    {
        static void Main()
        {
            var books = new Dictionary<string, Book>();
            Console.WriteLine("How many books do you want to add?");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write("Enter book title: ");
                string title = Console.ReadLine();
                Console.Write("Enter author: ");
                string author = Console.ReadLine();
                books[title] = new Book(title, author);
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine("\nChoose action: 1-Borrow 2-Return 3-Show Books 4-Exit");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter book title: ");
                    string title = Console.ReadLine();
                    if (books.ContainsKey(title))
                    {
                        if (!books[title].Borrow()) Console.WriteLine("Already borrowed");
                    }
                    else Console.WriteLine("Book not found");
                }
                else if (choice == 2)
                {
                    Console.Write("Enter book title: ");
                    string title = Console.ReadLine();
                    if (books.ContainsKey(title))
                    {
                        if (!books[title].Return()) Console.WriteLine("Not borrowed");
                    }
                    else Console.WriteLine("Book not found");
                }
                else if (choice == 3)
                {
                    foreach (var b in books.Values)
                    {
                        string status = b.IsBorrowed ? "Borrowed" : "Available";
                        Console.WriteLine($"{b.Title} by {b.Author} - {status}");
                    }
                }
                else if (choice == 4)
                {
                    running = false;
                }
            }
        }
    }
}
