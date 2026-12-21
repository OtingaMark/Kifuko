
using Kifuko.Day1.Models;

namespace Kifuko.Day1.Services;

public class PocketManager
{
    private readonly Dictionary<string, Pocket> _pockets;

    public PocketManager()
    {
        _pockets = new Dictionary<string, Pocket>(
            StringComparer.OrdinalIgnoreCase);
    }

    // Create a new pocket
    public bool CreatePocket(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        if (_pockets.ContainsKey(name))
        {
            return false;
        }

        Pocket pocket = new Pocket(name);

        _pockets.Add(name, pocket);

        return true;
    }

    // Find a pocket by name
    public Pocket? GetPocket(string name)
    {
        if (_pockets.TryGetValue(name, out Pocket? pocket))
        {
            return pocket;
        }

        return null;
    }

    // Return all pockets
    public IReadOnlyCollection<Pocket> GetAllPockets()
    {
        return _pockets.Values;
    }

    // Transfer money between two pockets
    public PocketOperationResult Transfer(
        string sourceName,
        string destinationName,
        decimal amount)
    {
        // Validate amount
        if (amount <= 0)
        {
            return new PocketOperationResult(
                false,
                "Transfer amount must be greater than zero.",
                0m);
        }

        // Find both pockets
        Pocket? source = GetPocket(sourceName);
        Pocket? destination = GetPocket(destinationName);

        if (source == null || destination == null)
        {
            return new PocketOperationResult(
                false,
                "Source or destination pocket was not found.",
                0m);
        }

        // Prevent transferring to the same pocket
        if (ReferenceEquals(source, destination))
        {
            return new PocketOperationResult(
                false,
                "Cannot transfer money to the same pocket.",
                source.Balance);
        }

        // Check available funds
        if (source.Balance < amount)
        {
            decimal shortfall = amount - source.Balance;

            return new PocketOperationResult(
                false,
                $"Insufficient funds. You need another KSh {shortfall:N2}.",
                source.Balance,
                shortfall);
        }

        // Prevent destination balance overflow
        if (destination.Balance > decimal.MaxValue - amount)
        {
            return new PocketOperationResult(
                false,
                "Destination pocket cannot accept this amount.",
                destination.Balance);
        }

        // Withdraw from source
        PocketOperationResult withdrawal = source.Withdraw(amount);

        if (!withdrawal.Success)
        {
            return withdrawal;
        }

        // Deposit into destination
        PocketOperationResult deposit = destination.Deposit(amount);

        if (!deposit.Success)
        {
            // This is a limitation of our current in-memory design.
            return new PocketOperationResult(
                false,
                "Transfer could not be completed.",
                source.Balance);
        }

        // Transfer completed
        return new PocketOperationResult(
            true,
            $"Successfully transferred KSh {amount:N2} from {source.Name} to {destination.Name}.",
            destination.Balance);
    }
}
