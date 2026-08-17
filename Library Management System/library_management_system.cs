using System;
using System.Collections.Generic;

class Book
{
    public int Id;
    public string Title = "";
    public string Author = "";
    public bool Issued = false;
    public DateTime IssueDate;
}

class Program
{
    static List<Book> books = new List<Book>()
    {
        new Book{Id=1,Title="C# Programming",Author="John"},
        new Book{Id=2,Title="HTML & CSS",Author="David"},
        new Book{Id=3,Title="JavaScript Basics",Author="Smith"},
        new Book{Id=4,Title="Python Guide",Author="Mike"},
        new Book{Id=5,Title="Database Systems",Author="Thomas"}
    };

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==================================");
            Console.WriteLine("   LIBRARY MANAGEMENT SYSTEM");
            Console.WriteLine("==================================");
            Console.WriteLine("1. View Books");
            Console.WriteLine("2. Search Book");
            Console.WriteLine("3. Issue Book");
            Console.WriteLine("4. Return Book");
            Console.WriteLine("5. Exit");
            Console.Write("\nChoose: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ViewBooks();
                    break;

                case "2":
                    SearchBook();
                    break;

                case "3":
                    IssueBook();
                    break;

                case "4":
                    ReturnBook();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid Choice!");
                    Pause();
                    break;
            }
        }
    }

    static void ViewBooks()
    {
        Console.Clear();

        Console.WriteLine("ID\tTitle\t\t\tAuthor\t\tStatus");
        Console.WriteLine("--------------------------------------------------------------");

        foreach (Book b in books)
        {
            Console.WriteLine($"{b.Id}\t{b.Title,-20}\t{b.Author,-10}\t{(b.Issued ? "Issued" : "Available")}");
        }

        Pause();
    }

    static void SearchBook()
    {
        Console.Clear();

        Console.Write("Enter Book Title: ");
        string keyword = Console.ReadLine() ?? "";

        bool found = false;

        foreach (Book b in books)
        {
            if (b.Title.ToLower().Contains(keyword.ToLower()))
            {
                Console.WriteLine($"\nID: {b.Id}");
                Console.WriteLine($"Title: {b.Title}");
                Console.WriteLine($"Author: {b.Author}");
                Console.WriteLine($"Status: {(b.Issued ? "Issued" : "Available")}");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("\nBook Not Found.");

        Pause();
    }

    static void IssueBook()
    {
        Console.Clear();

        Console.Write("Enter Book ID: ");

        int id = int.Parse(Console.ReadLine() ?? "0");

        foreach (Book b in books)
        {
            if (b.Id == id)
            {
                if (b.Issued)
                {
                    Console.WriteLine("Book is already issued.");
                }
                else
                {
                    b.Issued = true;
                    b.IssueDate = DateTime.Now;

                    Console.WriteLine("Book Issued Successfully.");
                    Console.WriteLine("Issue Date: " + b.IssueDate.ToShortDateString());
                }

                Pause();
                return;
            }
        }

        Console.WriteLine("Book Not Found.");
        Pause();
    }

    static void ReturnBook()
    {
        Console.Clear();

        Console.Write("Enter Book ID: ");

        int id = int.Parse(Console.ReadLine() ?? "0");

        foreach (Book b in books)
        {
            if (b.Id == id)
            {
                if (!b.Issued)
                {
                    Console.WriteLine("Book was not issued.");
                }
                else
                {
                    int days = (DateTime.Now - b.IssueDate).Days;

                    int fine = 0;

                    if (days > 7)
                        fine = (days - 7) * 10;

                    b.Issued = false;

                    Console.WriteLine("\nBook Returned Successfully.");
                    Console.WriteLine("Days Borrowed : " + days);
                    Console.WriteLine("Fine : Rs. " + fine);
                }

                Pause();
                return;
            }
        }

        Console.WriteLine("Book Not Found.");
        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress any key...");
        Console.ReadKey();
    }
}