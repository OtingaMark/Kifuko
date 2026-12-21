
namespace Kifuko.Day1.Models;

public class PocketOperationResult
{
    public bool Success { get; private set; }

    public string Message { get; private set; }

    public decimal AvailableBalance { get; private set; }

    public decimal Shortfall { get; private set; }

    public PocketOperationResult(
        bool success,
        string message,
        decimal availableBalance,
        decimal shortfall = 0m)
    {
        Success = success;
        Message = message;
        AvailableBalance = availableBalance;
        Shortfall = shortfall;
    }
}
