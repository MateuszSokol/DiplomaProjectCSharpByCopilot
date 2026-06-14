using LibrarySystem;
using System;
using System.IO;
using System.Linq;
using Xunit;

public class LibraryTests
{
    private Library library;
    private StringWriter consoleOutput;

    public LibraryTests()
    {
        library = new Library();
        consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        library.AddBook(new Book("111", "Wiedźmin", "Sapkowski"));
        library.AddBook(new Book("222", "Hobbit", "Tolkien"));
        library.AddBook(new Book("333", "Dune", "Herbert"));
    }

    [Fact]
    public void AddBook_AddsBookToList()
    {
        var book = new Book("444", "Metro 2033", "Glukhovsky");

        library.AddBook(book);

        Assert.Equal(4, library.GetAllBooks().Count);
        Assert.Contains(book, library.GetAllBooks());
        Assert.Contains("Dodano książkę", consoleOutput.ToString());
    }

    [Fact]
    public void RemoveBook_RemovesExistingBook()
    {
        bool result = library.RemoveBook("111");

        Assert.True(result);
        Assert.Equal(2, library.GetAllBooks().Count);
        Assert.DoesNotContain(library.GetAllBooks(), b => b.ISBN == "111");
        Assert.Contains("Usunięto książkę", consoleOutput.ToString());
    }

    [Fact]
    public void RemoveBook_ReturnsFalse_WhenNotFound()
    {
        bool result = library.RemoveBook("999");

        Assert.False(result);
        Assert.Equal(3, library.GetAllBooks().Count);
        Assert.Contains("Nie znaleziono książki", consoleOutput.ToString());
    }

    [Fact]
    public void FindByTitle_ReturnsCorrectBook()
    {
        var book = library.FindByTitle("Hobbit");

        Assert.NotNull(book);
        Assert.Equal("222", book.ISBN);
    }

    [Fact]
    public void FindByTitle_IgnoresCase()
    {
        var book = library.FindByTitle("dUnE");

        Assert.NotNull(book);
        Assert.Equal("333", book.ISBN);
    }

    [Fact]
    public void FindByTitle_ReturnsNull_WhenNotFound()
    {
        var book = library.FindByTitle("Nieistniejąca");

        Assert.Null(book);
    }

    [Fact]
    public void GetAllBooks_ReturnsAllBooks()
    {
        var books = library.GetAllBooks();

        Assert.Equal(3, books.Count);
        Assert.Contains(books, b => b.Title == "Wiedźmin");
    }
}
