using System.ComponentModel;
using System.Net;
using System.Reflection;

namespace BankAccountTests;

public class AccountTests
{
    [Fact] //Attribute from xunit - "This is a test"
    public void Constructor_ShouldInitialiseProperties()
    {
        // arranger
        // act
        Account accountBetty = new Account("Betty", "Henderson", 782346);
        //assert
        Assert.Equal("Betty", accountBetty.FirstName);
        Assert.Equal("Henderson", accountBetty.LastName);
        Assert.Equal(782346, accountBetty.AccountNumber);
        Assert.Equal(0, accountBetty.Balance);
        
    }

    [Fact]
    public void Deposit_ShouldIncreaseBalance()
    {
        //arrange
        Account accountMabel = new Account("Mabel", "Harding", 729874);
        //act
        accountMabel.Deposit(150m);
        //assert
        Assert.Equal(150, accountMabel.Balance);
    }

    [Fact]
    public void Deposit_ShouldNotChangeBalance_WhenAmountIsNegative()
    {
        Account accountBella = new Account("Bella", "Pavri", 027590);
        accountBella.Deposit(-150);
        Assert.Equal(0, accountBella.Balance);
    }

    [Fact]
    public void Withdrawal_ShouldDecreaseBalance()
    {
        //arrange
        Account accountBillie = new Account("Billie", "Heap", 392670); 
        accountBillie.Deposit(100);
        // act
        accountBillie.Withdrawal(20);
        // assert
        Assert.Equal(80, accountBillie.Balance);
    }

    [Fact]
    public void Withdrawal_ShouldDecreaseBalance_WhenInsufficientFunds()
    {
        // arrange
        Account accountJess = new Account("Jess", "Biddles", 822549);
        accountJess.Deposit(20);
        // act
        accountJess.Withdrawal(50);
        // assert
        Assert.Equal(20, accountJess.Balance);
    }
}
