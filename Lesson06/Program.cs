using Lesson06;

PrintTestCreatAccount(-1, "Alex");
PrintTestCreatAccount(0, "Alex");
PrintTestCreatAccount(1, null);
PrintTestCreatAccount(1, "");
PrintTestCreatAccount(1, "   ");
PrintTestCreatAccount(1, " A ");
PrintTestCreatAccount(1, "  Alex  ");
PrintTestCreatAccount(2, "John");
PrintTestCreatAccount(3, "Li");

static void PrintTestCreatAccount(int id, string owner)
{
    if (BankAccount.TryCreate(id, owner, out BankAccount? account) && account != null)
    {
        Console.WriteLine($"""
        Аккаунт успешно создан
        Результат: True
        CreatedCount {BankAccount.CreatedCount}
        """);
    }
    else
    {
        Console.WriteLine($"""
        Ошибка создания пользователя
        Результат: False
        CreatedCount {BankAccount.CreatedCount}
        """);
    }
}


if (BankAccount.TryCreate(1, "Alex", out BankAccount? account) && account != null)
{
    Console.WriteLine("Аккаунт успешно создан");
    Console.WriteLine($"""
        Balance: {account.Balance}
        HasMoney: {account.HasMoney}
        IsEmpty: {account.IsEmpty}
        """);

    Console.WriteLine(account.TryDeposit(1000m));
    PrintAccount(account);
    Console.WriteLine($"""
        Balance: {account.Balance}
        HasMoney: {account.HasMoney}
        IsEmpty: {account.IsEmpty}
        """);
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
    Console.WriteLine($"""
        Balance: {account.Balance}
        HasMoney: {account.HasMoney}
        IsEmpty: {account.IsEmpty}
        """);
    Console.WriteLine(account.TryWithdraw(1m));
    PrintAccount(account);

    Console.WriteLine(account.ChangeOwner(null));
    PrintAccount(account);
    Console.WriteLine(account.ChangeOwner(""));
    PrintAccount(account);
    Console.WriteLine(account.ChangeOwner("   "));
    PrintAccount(account);
    Console.WriteLine(account.ChangeOwner("A"));
    PrintAccount(account);
    Console.WriteLine(account.ChangeOwner("  John  "));
    PrintAccount(account);
    Console.WriteLine(account.ChangeOwner("  J  "));
    PrintAccount(account);
}
else
{
    Console.WriteLine("Ошибка создания пользователя");
}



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