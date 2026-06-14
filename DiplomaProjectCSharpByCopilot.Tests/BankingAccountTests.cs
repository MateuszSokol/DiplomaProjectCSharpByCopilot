using System;
using System.IO;
using DiplomaProjects.BankingAccount;
using Xunit;

public class BankingAccountTests
{
    private BankingAccount account;
    private StringWriter consoleOutput;

    public BankingAccountTests()
    {
        account = new BankingAccount("Mateusz", "12345", 100.0);

        // Przechwytywanie Console.WriteLine
        consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);
    }

    // -----------------------------
    // Deposit()
    // -----------------------------
    [Fact]
    public void Deposit_PositiveAmount_IncreasesBalance()
    {
        account.Deposit(50);

        Assert.Equal(150.0, account.GetBalance());
        Assert.Contains("Deposit successful!", consoleOutput.ToString());
    }

    [Fact]
    public void Deposit_NegativeAmount_DoesNotChangeBalance()
    {
        account.Deposit(-20);

        Assert.Equal(100.0, account.GetBalance());
        Assert.Contains("Amount must be positive.", consoleOutput.ToString());
    }

    // -----------------------------
    // Withdraw()
    // -----------------------------
    [Fact]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        account.Withdraw(40);

        Assert.Equal(60.0, account.GetBalance());
        Assert.Contains("Withdraw successful!", consoleOutput.ToString());
    }

    [Fact]
    public void Withdraw_TooLargeAmount_DoesNotChangeBalance()
    {
        account.Withdraw(200);

        Assert.Equal(100.0, account.GetBalance());
        Assert.Contains("Insufficient funds.", consoleOutput.ToString());
    }

    [Fact]
    public void Withdraw_NegativeAmount_DoesNotChangeBalance()
    {
        account.Withdraw(-10);

        Assert.Equal(100.0, account.GetBalance());
        Assert.Contains("Only positive amount acceptable.", consoleOutput.ToString());
    }

    // -----------------------------
    // GetBalance()
    // -----------------------------
    [Fact]
    public void GetBalance_ReturnsCorrectValue()
    {
        Assert.Equal(100.0, account.GetBalance());
    }

    // -----------------------------
    // DisplayInfo()
    // -----------------------------
    [Fact]
    public void DisplayInfo_PrintsCorrectOutput()
    {
        account.DisplayInfo();

        string output = consoleOutput.ToString();

        Assert.Contains("Account Holder: Mateusz", output);
        Assert.Contains("Account Number: 12345", output);
        Assert.Contains("Balance: 100.00", output);
    }
}
