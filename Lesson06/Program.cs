using Lesson06;

PrintTestCreateAccount(-1, "Alex");
PrintTestCreateAccount(0, "Alex");
PrintTestCreateAccount(1, null);
PrintTestCreateAccount(1, "");
PrintTestCreateAccount(1, "   ");
PrintTestCreateAccount(1, " A ");
PrintTestCreateAccount(1, "  Alex  ");
PrintTestCreateAccount(2, "John");
PrintTestCreateAccount(3, "Li");

static void PrintTestCreateAccount(int id, string? owner)
{
    if (BankAccount.TryCreate(id, owner, out BankAccount? account) && account != null)
    {
        Console.WriteLine($"""
        Аккаунт успешно создан
        Результат: True
        """);

        PrintAccount(account);
    }
    else
    {
        Console.WriteLine($"""
        Ошибка создания пользователя
        Результат: False
        """);
    }
}


if (BankAccount.TryCreate(1, "Alex", out BankAccount? account) && account != null)
{
    Console.WriteLine("Аккаунт успешно создан");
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
    Console.WriteLine(account.TryWithdraw(-500m));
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
        HasMoney: {account.HasMoney}
        IsEmpty: {account.IsEmpty}
        CreatedCount {BankAccount.CreatedCount}
        """);
    Console.WriteLine();
}