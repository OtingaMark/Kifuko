
namespace Kifuko.Day1.Models;

public class Pocket
{
    public string Name { get; private set; }

    public decimal Balance { get; private set; }

    public Pocket(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Pocket name cannot be empty.",
                nameof(name));
        }

        Name = name;
        Balance = 0m;
    }

    public PocketOperationResult Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return new PocketOperationResult(
                false,
                "Deposit amount must be greater than zero.",
                Balance);
        }

        Balance += amount;

        return new PocketOperationResult(
            true,
            $"Successfully deposited KSh {amount:N2}.",
            Balance);
    }

    public PocketOperationResult Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            return new PocketOperationResult(
                false,
                "Withdrawal amount must be greater than zero.",
                Balance);
        }

        decimal remainingBalance = Balance - amount;

        if (remainingBalance < 0)
        {
            decimal shortfall = Math.Abs(remainingBalance);

            return new PocketOperationResult(
                false,
                $"Insufficient funds. You need another KSh {shortfall:N2}.",
                Balance,
                shortfall);
        }

        Balance = remainingBalance;

        return new PocketOperationResult(
            true,
            $"Successfully withdrew KSh {amount:N2}.",
            Balance);
    }
}
