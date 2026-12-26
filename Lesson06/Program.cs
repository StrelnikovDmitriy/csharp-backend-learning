using Lesson06;

BankAccount account = new();

account.TryDeposit(1000m);
PrintAccount(account);
account.TryDeposit(-100m);
PrintAccount(account);
account.TryDeposit(0m);
PrintAccount(account);
account.TryWithdraw(300m);
PrintAccount(account);
account.TryWithdraw(1000m);
PrintAccount(account);
account.TryWithdraw(-100m);
PrintAccount(account);
account.TryWithdraw(0m);
PrintAccount(account);
account.TryWithdraw(700m);
PrintAccount(account);
account.TryWithdraw(1m);
PrintAccount(account);

account.TryChangeOwner(null);
PrintAccount(account);
account.TryChangeOwner("");
PrintAccount(account);
account.TryChangeOwner("   ");
PrintAccount(account);
account.TryChangeOwner("A");
PrintAccount(account);
account.TryChangeOwner("  John  ");
PrintAccount(account);

static void PrintAccount(BankAccount account)
{
    Console.WriteLine();
    Console.WriteLine($"""
        ID: {account.Id}
        Owner: {account.Owner}
        Balance: {account.Balance}
        """);
}