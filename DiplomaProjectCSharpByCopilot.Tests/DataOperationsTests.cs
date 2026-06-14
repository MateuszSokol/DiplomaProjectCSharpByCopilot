using System.Collections.Generic;
using DataOperationsSystem;
using Xunit;

public class DataOperationsTests
{
    private List<Person> people;

    public DataOperationsTests()
    {
        people = new List<Person>
        {
            new Person(1, "Mateusz", 28, "Gdańsk"),
            new Person(2, "Anna", 22, "Warszawa"),
            new Person(3, "Kamil", 35, "Gdańsk"),
            new Person(4, "Ola", 19, "Kraków")
        };
    }

    // -----------------------------
    // FindById
    // -----------------------------
    [Fact]
    public void FindById_ReturnsCorrectPerson()
    {
        var result = DataOperations.FindById(people, 3);

        Assert.NotNull(result);
        Assert.Equal("Kamil", result.Name);
    }

    [Fact]
    public void FindById_ReturnsNull_WhenNotFound()
    {
        var result = DataOperations.FindById(people, 99);

        Assert.Null(result);
    }

    // -----------------------------
    // FilterByCity
    // -----------------------------
    [Fact]
    public void FilterByCity_ReturnsMatchingPeople()
    {
        var result = DataOperations.FilterByCity(people, "Gdańsk");

        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.Name == "Mateusz");
        Assert.Contains(result, p => p.Name == "Kamil");
    }

    [Fact]
    public void FilterByCity_ReturnsEmptyList_WhenNoMatches()
    {
        var result = DataOperations.FilterByCity(people, "Poznań");

        Assert.Empty(result);
    }

    // -----------------------------
    // SortByAge
    // -----------------------------
    [Fact]
    public void SortByAge_ReturnsListSortedAscending()
    {
        var result = DataOperations.SortByAge(people);

        Assert.Equal("Ola", result[0].Name);      // 19
        Assert.Equal("Anna", result[1].Name);     // 22
        Assert.Equal("Mateusz", result[2].Name);  // 28
        Assert.Equal("Kamil", result[3].Name);    // 35
    }

    // -----------------------------
    // SortByName
    // -----------------------------
    [Fact]
    public void SortByName_ReturnsListSortedAlphabetically()
    {
        var result = DataOperations.SortByName(people);

        Assert.Equal("Anna", result[0].Name);
        Assert.Equal("Kamil", result[1].Name);
        Assert.Equal("Mateusz", result[2].Name);
        Assert.Equal("Ola", result[3].Name);
    }
}
