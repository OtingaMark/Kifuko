
using Kifuko.Day1.Models;
using Kifuko.Day1.Services;

int passed = 0;
int failed = 0;

void Test(string testName, bool condition)
{
    if (condition)
    {
        Console.WriteLine($"PASS: {testName}");
        passed++;
    }
    else
    {
        Console.WriteLine($"FAIL: {testName}");
        failed++;
    }
}

Console.WriteLine("=== KIFUKO FEATURE 002 TEST SUITE ===\n");

// 1. Create a valid pocket
PocketManager manager = new PocketManager();

Test(
    "Create a valid pocket",
    manager.CreatePocket("Emergency"));

// 2. Reject empty name
Test(
    "Reject empty pocket name",
    !manager.CreatePocket(" "));

// 3. Reject duplicate
Test(
    "Reject duplicate pocket name",
    !manager.CreatePocket("Emergency"));

// 4. Reject case-insensitive duplicate
Test(
    "Reject duplicate with different capitalization",
    !manager.CreatePocket("emergency"));

// 5. Retrieve existing pocket
Pocket? emergency = manager.GetPocket("Emergency");

Test(
    "Retrieve existing pocket",
    emergency != null && emergency.Name == "Emergency");

// 6. Retrieve nonexistent pocket
Test(
    "Return null for nonexistent pocket",
    manager.GetPocket("Holiday") == null);

// Prepare balances
manager.CreatePocket("Food");
manager.CreatePocket("Transport");

manager.GetPocket("Emergency")!.Deposit(5000m);
manager.GetPocket("Food")!.Deposit(2000m);
manager.GetPocket("Transport")!.Deposit(1000m);

// 7. Successful transfer
PocketOperationResult transfer1 =
    manager.Transfer("Emergency", "Food", 1000m);

Test(
    "Successful transfer updates both balances",
    transfer1.Success &&
    manager.GetPocket("Emergency")!.Balance == 4000m &&
    manager.GetPocket("Food")!.Balance == 3000m);

// 8. Transfer entire balance
PocketOperationResult transfer2 =
    manager.Transfer("Emergency", "Transport", 4000m);

Test(
    "Allow transfer of entire available balance",
    transfer2.Success &&
    manager.GetPocket("Emergency")!.Balance == 0m &&
    manager.GetPocket("Transport")!.Balance == 5000m);

// 9. Insufficient funds
decimal emergencyBefore = manager.GetPocket("Emergency")!.Balance;
decimal foodBefore = manager.GetPocket("Food")!.Balance;

PocketOperationResult transfer3 =
    manager.Transfer("Emergency", "Food", 100m);

Test(
    "Reject insufficient funds without changing balances",
    !transfer3.Success &&
    manager.GetPocket("Emergency")!.Balance == emergencyBefore &&
    manager.GetPocket("Food")!.Balance == foodBefore);

// 10. Same pocket
decimal foodBalanceBefore = manager.GetPocket("Food")!.Balance;

PocketOperationResult transfer4 =
    manager.Transfer("Food", "Food", 100m);

Test(
    "Reject transfer to the same pocket",
    !transfer4.Success &&
    manager.GetPocket("Food")!.Balance == foodBalanceBefore);

// 11. Invalid amounts
decimal transportBefore = manager.GetPocket("Transport")!.Balance;

PocketOperationResult transfer5 =
    manager.Transfer("Food", "Transport", 0m);

PocketOperationResult transfer6 =
    manager.Transfer("Food", "Transport", -100m);

Test(
    "Reject zero and negative transfer amounts",
    !transfer5.Success &&
    !transfer6.Success &&
    manager.GetPocket("Transport")!.Balance == transportBefore);

// 12. Nonexistent destination
decimal foodBeforeMissing = manager.GetPocket("Food")!.Balance;

PocketOperationResult transfer7 =
    manager.Transfer("Food", "Holiday", 100m);

Test(
    "Reject nonexistent destination without changing source",
    !transfer7.Success &&
    manager.GetPocket("Food")!.Balance == foodBeforeMissing);

// Financial invariant
decimal totalBalance =
    manager.GetAllPockets().Sum(pocket => pocket.Balance);

Test(
    "Total money remains KSh 8,000",
    totalBalance == 8000m);

Console.WriteLine("\n=== TEST SUMMARY ===");
Console.WriteLine($"Passed: {passed}");
Console.WriteLine($"Failed: {failed}");
Console.WriteLine($"Total: {passed + failed}");
