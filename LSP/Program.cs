
var accounts = new BankAccount[]
{
    new SavingsAccount("Savings", 1000m),
    new FixedTermAccount("Fixed term", 1000m)
};

foreach (var account in accounts)
{
    Console.WriteLine($"Account: {account.Name}");

    if(account is IWithdraw withdrawable)
    {
        var success = withdrawable.Withdraw(100m);

        Console.WriteLine(
            $"Success: {success}, Balance: {account.Balance}");
    }
}


public interface IWithdraw
{
    bool Withdraw(decimal amount);
}

public abstract class BankAccount
{
    protected BankAccount(string name, decimal balance)
    {
        Name = name;
        Balance = balance;
    }

    public string Name { get; }

    public decimal Balance { get; protected set; }

    
}

public sealed class SavingsAccount : BankAccount, IWithdraw
{
    public SavingsAccount(string name, decimal balance)
        : base(name, balance) { }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (amount > Balance)
            return false;

        Balance -= amount;
        return true;
    }
}

public sealed class FixedTermAccount : BankAccount
{
    public FixedTermAccount(string name, decimal balance)
        : base(name, balance) { }

}
