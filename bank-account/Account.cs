public class Account
{
    public string FirstName { get; set; }
    public string LastName{ get; set; }
    public int AccountNumber { get; set; }
    public decimal Balance { get; private set; }


    // Constructor
    public Account(string firstName, string lastName, int accountNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        AccountNumber = accountNumber;
        Balance = 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            // Balance = Balance + amount
        }
    }

    public void Withdrawal(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
        }
    }
}
