
using Kifuko.Day1.Models;

namespace Kifuko.Day1.Tests;

public class PocketTests
{
    [Fact]
    public void NewPocket_ShouldHaveZeroBalance()
    {
        // Arrange
        Pocket pocket = new Pocket("Emergency");

        // Act
        decimal actualBalance = pocket.Balance;

        // Assert
        Assert.Equal(0m, actualBalance);
    }
}
