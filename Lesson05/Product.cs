#region Задание №1 — Product
namespace Lesson05;

internal class Product
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название товара
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Цена
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Количество на складе
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Доступность товара
    /// </summary>
    public bool IsAvailable { get; set; }

    public Product(int id, string name, decimal price, int quantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
        IsAvailable = quantity > 0;
    }

    /// <summary>
    /// Метод выводы инф. о продукте
    /// </summary>
    /// <param name="product">Продукт</param>
    public static void PrintProduct(Product product)
    {
        Console.WriteLine($"""
            === Product ===
            ID: {product.Id}
            Name: {product.Name}
            Price: {product.Price} EUR
            Quantity: {product.Quantity}
            Available: {product.IsAvailable}
            Total cost: {product.GetTotalCost()} EUR
            """);
    }

    /// <summary>
    /// Подсчет общей стоимости товара 
    /// </summary>
    /// <returns>Общую стоимость с типом decimal</returns>
    public decimal GetTotalCost()
    {
        return Price * Quantity;
    }

    /// <summary>
    /// Метод продажи товара
    /// </summary>
    /// <param name="quantity">Количество</param>
    /// <returns></returns>
    public bool TrySell(int quantity)
    {
        if (quantity <= 0 || quantity > Quantity)
        {
            return false;
        }

        Quantity -= quantity;

        IsAvailable = !(Quantity == 0);

        return true;
    }

    /// <summary>
    /// Метод пополнение склада
    /// </summary>
    /// <param name="quantity">Количество</param>
    /// <returns></returns>
    public bool TryRestock(int quantity)
    {
        if (quantity <= 0)
        {
            return false;
        }

        Quantity += quantity;
        IsAvailable = Quantity > 0;
        

        return true;
    }

    /// <summary>
    /// Метод проверки цены, цена строго больше нуля
    /// </summary>
    /// <param name="price"></param>
    /// <returns></returns>
    public static bool IsValidPrice(decimal price)
    {
        return price > 0;
    }
}
#endregion