using UserLogin;
using Xunit;

public class AuthServiceTests
{
    private User storedUser;
    private AuthService authService;

    public AuthServiceTests()
    {
        string hashed = PasswordUtils.HashPassword("tajnehaslo");
        storedUser = new User("Mateusz", hashed);
        authService = new AuthService(storedUser);
    }

    [Fact]
    public void Authenticate_ReturnsTrue_ForCorrectCredentials()
    {
        bool result = authService.Authenticate("Mateusz", "tajnehaslo");

        Assert.True(result);
    }

    [Fact]
    public void Authenticate_ReturnsFalse_ForWrongPassword()
    {
        bool result = authService.Authenticate("Mateusz", "zlehaslo");

        Assert.False(result);
    }

    [Fact]
    public void Authenticate_ReturnsFalse_ForWrongUsername()
    {
        bool result = authService.Authenticate("InnyUser", "tajnehaslo");

        Assert.False(result);
    }

    [Fact]
    public void Authenticate_ReturnsFalse_ForCompletelyWrongCredentials()
    {
        bool result = authService.Authenticate("X", "Y");

        Assert.False(result);
    }
}
