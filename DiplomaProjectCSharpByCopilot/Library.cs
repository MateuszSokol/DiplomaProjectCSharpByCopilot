using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    public class Library
    {
        private readonly List<Book> books = new();

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Dodano książkę: {book.Title}");
        }

        public bool RemoveBook(string isbn)
        {
            var book = books.FirstOrDefault(b => b.ISBN == isbn);

            if (book != null)
            {
                books.Remove(book);
                Console.WriteLine($"Usunięto książkę o ISBN: {isbn}");
                return true;
            }

            Console.WriteLine($"Nie znaleziono książki o ISBN: {isbn}");
            return false;
        }

        public Book FindByTitle(string title)
        {
            return books.FirstOrDefault(b =>
                b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public List<Book> GetAllBooks()
        {
            return books;
        }
    }
}
