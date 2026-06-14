using DataOperationsSystem;
using Xunit;

public class PersonTests
{
    [Fact]
    public void Constructor_SetsPropertiesCorrectly()
    {
        var person = new Person(1, "Mateusz", 28, "Gdańsk");

        Assert.Equal(1, person.Id);
        Assert.Equal("Mateusz", person.Name);
        Assert.Equal(28, person.Age);
        Assert.Equal("Gdańsk", person.City);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var person = new Person(1, "Mateusz", 28, "Gdańsk");

        string result = person.ToString();

        Assert.Contains("Mateusz", result);
        Assert.Contains("28", result);
        Assert.Contains("Gdańsk", result);
        Assert.Contains("1", result);
    }
}
