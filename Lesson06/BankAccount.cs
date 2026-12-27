
namespace Lesson06;

class BankAccount
{
    public int Id { get; private set; }
    public string Owner { get; private set; } = "";
    public decimal Balance { get; private set; }

    public BankAccount(int id, string owner)
    {
        Id = id;
        Owner = owner;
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
        if(amount <= 0)
        {
            return false;
        }
        if(amount > Balance)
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
    public bool TryChangeOwner(string? newOwner)
    {
        if(String.IsNullOrWhiteSpace(newOwner))
        {
            return false;
        }

        newOwner = newOwner.Trim();

        if (newOwner.Length < 2)
        {
            return false;
        }

        Owner = newOwner;

        return true;

    }
}
