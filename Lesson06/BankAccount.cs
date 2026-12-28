
namespace Lesson06;

class BankAccount
{
    public int Id { get; }
    public string Owner { get; private set; }
    public decimal Balance { get; private set; }
    public bool HasMoney => Balance > 0;
    public bool IsEmpty => Balance == 0;
    public static int CreatedCount { get; private set; }

    private BankAccount(int id, string owner)
    {
        Id = id;
        Owner = owner;
        CreatedCount++;
    }

    public static bool TryCreate( int id, string? owner, out BankAccount? account)
    {
        account = null;
         
        if(id <= 0 || !TryChangeOwner(ref owner) || owner == null)
        {
            return false;
        }

        account = new(id, owner);

        return true;
    }

    /// <summary>
    /// Метод для пополнения баланса
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool TryDeposit(decimal amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        Balance += amount;

        return true;
    }

    /// <summary>
    /// Метод для списания с баланса денег
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool TryWithdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance -= amount;

        return true;
    }

    /// <summary>
    /// Метод для изменения владельца 
    /// </summary>
    /// <param name="newOwner"></param>
    /// <returns></returns>
    private static bool TryChangeOwner(ref string? newOwner)
    {
        if (String.IsNullOrWhiteSpace(newOwner))
        {
            return false;
        }

        newOwner = newOwner.Trim();

        if (newOwner.Length < 2)
        {
            return false;
        }

        return true;

    }
    public bool ChangeOwner(string? newOwner)
    {
        if (!TryChangeOwner(ref newOwner) || newOwner == null)
        {
            return false;
        }

        Owner = newOwner;

        return true;
    }
}


