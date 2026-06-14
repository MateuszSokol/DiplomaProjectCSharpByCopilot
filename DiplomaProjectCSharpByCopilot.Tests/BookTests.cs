using LibrarySystem;
using Xunit;

public class BookTests
{
    [Fact]
    public void Constructor_SetsPropertiesCorrectly()
    {
        var book = new Book("123", "Wiedźmin", "Sapkowski");

        Assert.Equal("123", book.ISBN);
        Assert.Equal("Wiedźmin", book.Title);
        Assert.Equal("Sapkowski", book.Author);
    }

    [Fact]
    public void ToString_ContainsAllFields()
    {
        var book = new Book("123", "Wiedźmin", "Sapkowski");

        string result = book.ToString();

        Assert.Contains("123", result);
        Assert.Contains("Wiedźmin", result);
        Assert.Contains("Sapkowski", result);
    }
}
