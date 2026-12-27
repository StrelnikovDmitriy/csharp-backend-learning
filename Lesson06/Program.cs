using Lesson06;

BankAccount account = new(1, "Alex");

Console.WriteLine(account.TryDeposit(1000m));
PrintAccount(account);
Console.WriteLine(account.TryDeposit(-100m));
PrintAccount(account);
Console.WriteLine(account.TryDeposit(0m));
PrintAccount(account);
Console.WriteLine(account.TryWithdraw(300m));
PrintAccount(account);
Console.WriteLine(account.TryWithdraw(1000m));
PrintAccount(account);
Console.WriteLine(account.TryWithdraw(-100m));
PrintAccount(account);
Console.WriteLine(account.TryWithdraw(0m));
PrintAccount(account);
Console.WriteLine(account.TryWithdraw(700m));
PrintAccount(account);
Console.WriteLine(account.TryWithdraw(1m));
PrintAccount(account);

Console.WriteLine(account.TryChangeOwner(null));
PrintAccount(account);
Console.WriteLine(account.TryChangeOwner(""));
PrintAccount(account);
Console.WriteLine(account.TryChangeOwner("   "));
PrintAccount(account);
Console.WriteLine(account.TryChangeOwner("A"));
PrintAccount(account);
Console.WriteLine(account.TryChangeOwner("  John  "));
PrintAccount(account);
Console.WriteLine(account.TryChangeOwner("  J  "));
PrintAccount(account);

static void PrintAccount(BankAccount account)
{
    Console.WriteLine();
    Console.WriteLine($"""
        ID: {account.Id}
        Owner: {account.Owner}
        Balance: {account.Balance}
        """);
    Console.WriteLine();
}