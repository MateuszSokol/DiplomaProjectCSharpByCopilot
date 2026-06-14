using UserLogin;
using Xunit;

public class UserTests
{
    [Fact]
    public void Constructor_SetsPropertiesCorrectly()
    {
        var user = new User("Mateusz", "hashed123");

        Assert.Equal("Mateusz", user.Username);
        Assert.Equal("hashed123", user.HashedPassword);
    }
}
