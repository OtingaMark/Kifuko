
using Kifuko.Day1.Models;

Pocket pocket = new Pocket("Emergency");

Console.WriteLine("TEST 1: Initial balance");
Console.WriteLine($"Expected: 0 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 2: Valid deposit");
var deposit = pocket.Deposit(5000m);
Console.WriteLine(deposit.Message);
Console.WriteLine($"Expected: 5000 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 3: Insufficient withdrawal");
var insufficient = pocket.Withdraw(7000m);
Console.WriteLine(insufficient.Message);
Console.WriteLine($"Expected: 5000 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 4: Withdraw exact balance");
var exact = pocket.Withdraw(5000m);
Console.WriteLine(exact.Message);
Console.WriteLine($"Expected: 0 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 5: Withdraw from empty pocket");
var empty = pocket.Withdraw(100m);
Console.WriteLine(empty.Message);
Console.WriteLine($"Expected: 0 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 6: Negative deposit");
var negative = pocket.Deposit(-500m);
Console.WriteLine(negative.Message);
Console.WriteLine($"Expected: 0 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 7: Zero withdrawal");
var zero = pocket.Withdraw(0m);
Console.WriteLine(zero.Message);
Console.WriteLine($"Expected: 0 | Actual: {pocket.Balance}");

Console.WriteLine("\nTEST 8: Empty pocket name");

try
{
    Pocket invalidPocket = new Pocket(" ");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Correctly rejected: {ex.Message}");
}
