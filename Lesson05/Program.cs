using Lesson05;

User user = new User();

user.Id = 1;
user.Name = "Alex";
user.Age = 25;
user.IsActive = true;

Console.WriteLine(user.Name);

#region Задание №1 — Product
/* Задание №1 — Product
Создай отдельный файл Product.cs.

Самостоятельно опиши класс товара интернет-магазина.
Требования к классу
Свойство	Тип	Назначение
Id	int	Идентификатор
Name	string	Название товара
Price	decimal	Цена
Quantity	int	Количество на складе
IsAvailable	bool	Доступность товара
Требования к программе
1. Создай три независимых объекта товара.
2. Заполни их через Object Initializer.
3. Выведи информацию о каждом товаре.
4. Измени цену первого товара.
5. Уменьши количество второго товара на единицу.
6. Сделай третий товар недоступным.
7. Повторно выведи информацию.
8. Рассчитай общую стоимость всех товаров на складе с учётом количества.
Пример ожидаемого вывода одного товара:
=== Product ===
ID: 1
Name: Laptop
Price: 1200 EUR
Quantity: 5
Available: True
Total cost: 6000 EUR

Дополнительное требование для повторения урока №4

Создай отдельный метод для вывода информации о товаре.
static void PrintProduct(Product product)

Пока не добавляй методы внутрь самого класса Product. Этим займёмся во второй части.
 
 */

//Product product1 = new()
//{
//    Id = 1,
//    Name = "Laptop",
//    Price = 1200m,
//    Quantity = 5,
//    IsAvailable = true,
//};

//Product product2 = new()
//{
//    Id = 2,
//    Name = "Pen",
//    Price = 120m,
//    Quantity = 2,
//    IsAvailable = true,
//};

//Product product3 = new()
//{
//    Id = 3,
//    Name = "Mouse",
//    Price = 100m,
//    Quantity = 15,
//    IsAvailable = true,
//};

//Console.WriteLine();

//PrintProduct(product1);
//PrintProduct(product2);
//PrintProduct(product3);

//product1.Price = 200;
//product2.Quantity -= 1;
//product3.IsAvailable = false;

//Console.WriteLine();


//PrintProduct(product1);
//PrintProduct(product2);
//PrintProduct(product3);

static void PrintProduct(Product product)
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

#endregion

#region Урок 5 часть 2 Задание 1

Product laptop = new(1, "Laptop", 1200m, 5);
Product mouse = new(2, "Mouse", 100m, 15);
Product keyboard = new(3, "Keyboard", 200m, 0);

PrintProduct(laptop);
PrintProduct(mouse);
PrintProduct(keyboard);

Console.WriteLine();

Console.WriteLine($"{laptop.TrySell(2)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TrySell(10)} Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TrySell(-1)} Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TrySell(0)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TrySell(3)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TrySell(1)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");

Console.WriteLine();


Console.WriteLine($"{laptop.TryRestock(0)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TryRestock(-1)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");
Console.WriteLine($"{laptop.TryRestock(1)}  Количество: {laptop.Quantity} Статус: {laptop.IsAvailable}");

Console.WriteLine();

Console.WriteLine(Product.IsValidPrice(0m));
Console.WriteLine(Product.IsValidPrice(-1m));
Console.WriteLine(Product.IsValidPrice(100m));

Console.WriteLine();

Console.WriteLine(Product.CreatedCount);

#endregion

#region Урок 5 часть 3

List<Product> products = [
    
    ];

Console.WriteLine();
foreach (var product in products)
{
        PrintProduct(product);
}

Console.WriteLine();

int CountAvailableProduct = 0;

foreach (var product in products)
{
    if (product.IsAvailable)
    {
        PrintProduct(product);
        CountAvailableProduct++;
    }
}

Console.WriteLine();

// Расчитать общую стоимость товара
static decimal CalculateInventoryValue(List<Product> products)
{
    decimal totalCost = 0m;

    foreach (var product in products)
    {
        totalCost += product.GetTotalCost();
    }

    return totalCost;
}

// Расчитать общее количество товара
static int CalculateTotalQuantity(List<Product> products)
{
    int totalQuantity = 0;

    foreach (var product in products)
    {
        totalQuantity += product.Quantity;
    }

    return totalQuantity;
}

static Product? FindMostExpensiveProduct(List<Product> products)
{
    if (products.Count == 0) return null;


    Product productHighestPrice = products[0];

    foreach (var product in products)
    {

        if (product.Price > productHighestPrice.Price)
        {
            productHighestPrice = product;
        }
    }

    return productHighestPrice;
}

Console.WriteLine($"Количество наименований: {products.Count}");
Console.WriteLine($"Доступных наименований: {CountAvailableProduct}");
Console.WriteLine($"Недоступных наименований: {products.Count - CountAvailableProduct}");

Console.WriteLine();

Console.WriteLine($"Количество единиц товара: {CalculateTotalQuantity(products)}");
Console.WriteLine($"Общая стоимость склада: {CalculateInventoryValue(products)}");

Console.WriteLine();
Console.WriteLine($"Самый дорогой товар: {FindMostExpensiveProduct(products)?.Name}");
Console.WriteLine($"Цена: {FindMostExpensiveProduct(products)?.Price} EUR");

Console.WriteLine();
#endregion