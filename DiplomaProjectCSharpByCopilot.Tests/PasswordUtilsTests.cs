using UserLogin;
using Xunit;

public class PasswordUtilsTests
{
    [Fact]
    public void HashPassword_ReturnsNonNullValue()
    {
        string hash = PasswordUtils.HashPassword("test123");

        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
    }

    [Fact]
    public void HashPassword_SameInputProducesSameHash()
    {
        string hash1 = PasswordUtils.HashPassword("abc");
        string hash2 = PasswordUtils.HashPassword("abc");

        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashPassword_DifferentInputsProduceDifferentHashes()
    {
        string hash1 = PasswordUtils.HashPassword("password1");
        string hash2 = PasswordUtils.HashPassword("password2");

        Assert.NotEqual(hash1, hash2);
    }
}
