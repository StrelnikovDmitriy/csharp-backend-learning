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
    new(1, "Laptop", 1200m, 5),
    new(2, "Mouse", 100m, 15),
    new(3, "Keyboard", 200m, 0),
    new(4, "Monitor", 500m, 3),
    new(5, "Headphones", 150m, 2)
    ];

Console.WriteLine();
foreach (var product in products)
{
        PrintProduct(product);
}

Console.WriteLine();

int countAvailableProduct = 0;

foreach (var product in products)
{
    if (product.IsAvailable)
    {
        PrintProduct(product);
        countAvailableProduct++;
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
Console.WriteLine($"Доступных наименований: {countAvailableProduct}");
Console.WriteLine($"Недоступных наименований: {products.Count - countAvailableProduct}");

Console.WriteLine();

Console.WriteLine($"Количество единиц товара: {CalculateTotalQuantity(products)}");
Console.WriteLine($"Общая стоимость склада: {CalculateInventoryValue(products)}");

Console.WriteLine();
var resultFindProduct = FindMostExpensiveProduct(products);
if(resultFindProduct != null)
{
    Console.WriteLine($"Самый дорогой товар: {resultFindProduct.Name}");
    Console.WriteLine($"Цена: {resultFindProduct.Price} EUR");
}


Console.WriteLine();


Console.WriteLine("=== Task Manager ===");
Console.WriteLine();
#endregion

RunTaskManager();

static void RunTaskManager()
{
    Dictionary<int, TaskItem> tasks = [];
    //HashSet<int> completedTasks = [];
    string errorMessage= "";
    bool isRunning = true;
    string? input;
    int selectedOperation;
    int taskId;

    int nextId = 1;

    do
    {
        ShowMenuTaskManager();

        Console.WriteLine();
        Console.Write("Выберите действие: ");
        input = Console.ReadLine();
        Console.WriteLine();


        if (input == null)
        {
            break;
        }

        if (!int.TryParse(input, out selectedOperation))
        {
            Console.WriteLine("Выберите команду от 0 до 8!!!");
            Console.WriteLine();
            continue;
        }

        switch (selectedOperation)
        {
            case 0:
                Console.WriteLine("Программа завершина.");
                isRunning = false;
                break;
            case 1:
                if (!ReadUserInput(out input, ref isRunning, "Добавление задачи.", "Введите наименование задачи") || input == null)
                {
                    break;
                }

                TaskItem createdTask = AddTask(tasks, input, ref nextId);

                PrintTask(createdTask);

                break;
            case 2:
                ShowTasks(tasks);
                break;
            case 3:
                TaskItem? task;

                if (!ReadUserInput(out input, ref isRunning, "Найти задачу по ID.", "Введите ID задачи"))
                {
                    break;
                }

                if (!TryParsePositiveInt(input, out taskId))
                {
                    Console.WriteLine("Неверный ID.");
                    break;
                }

                if (TryFindTask(tasks, taskId, out task) && task != null)
                {
                    PrintTask(task);
                }
                else
                {
                    Console.WriteLine("Задача не найдена.");
                }

                break;
            case 4:
                if (!ReadUserInput(out input, ref isRunning, "Выполнить задание.", "Введите ID задачи которую нужно отметить выполненой"))
                {
                    break;
                }

                if (!TryParsePositiveInt(input, out taskId))
                {
                    Console.WriteLine("Неверный ID.");
                    break;
                }

                if (CompleteTask(tasks, taskId, out errorMessage))
                {
                    Console.WriteLine($"Задача с номером {taskId} отмечена выполенной");
                }
                else
                {
                    Console.WriteLine(errorMessage);
                }

                break;
            case 5:
                if (!ReadUserInput(out input, ref isRunning, "Удаление задачи.", "Введите ID задачи"))
                {
                    break;
                }

                if (!TryParsePositiveInt(input, out taskId))
                {
                    Console.WriteLine("Неверный ID.");
                    break;
                }

                if (DeleteTask(tasks, taskId))
                {
                    Console.WriteLine($"Задачи с номером {taskId} была удалена.");
                }
                else
                {
                    Console.WriteLine($"Задачи с номером {taskId} несуществует.");
                }
                break;
            case 6:
                ShowStatistics(tasks);
                break;
            case 7:
                if (!ReadUserInput(out input, ref isRunning, "Вернуть задачу в работу.", "Введите ID задачи которую нужно вернуть в работу") || input == null)
                {
                    break;
                }

                if (!TryParsePositiveInt(input, out taskId))
                {
                    Console.WriteLine("Неверный ID.");
                    break;
                }

                if (ReopenTask(tasks, taskId, out errorMessage))
                {
                    Console.WriteLine($"Задача с номером {taskId} возвращена в работу");
                }
                else
                {
                    Console.WriteLine(errorMessage);
                }
                break;
            case 8:
                if (!ReadUserInput(out input, ref isRunning, "Переименовать задачу.", "Введите ID задачи которую нужно переименовать") || input == null)
                {
                    break;
                }

                if (!TryParsePositiveInt(input, out taskId))
                {
                    Console.WriteLine("Неверный ID.");
                    break;
                }

                if (!ReadUserInput(out input, ref isRunning, "Переименовать задачу.", "Введите новое имя") || input == null)
                {
                    break;
                }

                if (RenameTask(tasks, taskId, out errorMessage, input))
                {
                    Console.WriteLine($"Задача с номером {taskId} переимнована");
                }
                else
                {
                    Console.WriteLine(errorMessage);
                }
                break;
            default:
                Console.WriteLine("Выберите команду от 0 до 8!!!");
                Console.WriteLine();
                break;
        }



    } while (isRunning);
}

/// <summary>Метод для вывода меню</summary>
static void ShowMenuTaskManager()
{
    Console.WriteLine();
    Console.WriteLine("""
        === Диспетчер задач ===
        1. Добавить задачу
        2. Показать все задачи
        3. Найти задачу по ID
        4. Выполнить задание
        5. Удалить задание
        6. Показать статистику
        7. Вернуть задачу в работу
        8. Переименовать задачу
        0. Выход
        """);
}

static void PrintTask(TaskItem task)
{
    Console.WriteLine();
    Console.WriteLine($"""
        === Задача ===

        ID: {task.Id}
        Название: {task.Title}
        Статус: {task.GetStatus()}
        """);
}

///<summary>Метод для ввода данных</summary>
static bool ReadUserInput(out string? input, ref bool isRunning, string title, string description)
{
    Console.WriteLine($"{title}");
    Console.Write($"{description} (если хотите выйти введите Exit): ");
    input = Console.ReadLine();
    Console.WriteLine();

    if (input == null)
    {
        isRunning = false;
        Console.WriteLine("Конец входного потока");
        return false;
    }

    if (String.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Не допустимые символы");
        return false;
    }
    if (input.ToLower() == "exit")
    {
        Console.WriteLine("выход из данного шага");
        return false;
    }
    return true;
}

/// <summary>Метод для проверки введенного значения, чтобы тип был int</summary>
static bool TryParsePositiveInt(string? input, out int number)
{

    return int.TryParse(input, out number) && number > 0;
}

///<summary>Метод добавления задачи</summary>
static TaskItem AddTask(
    Dictionary<int, TaskItem> tasks,
    string title,
    ref int nextId)
{
    TaskItem task = new(nextId, title);

    tasks.Add(task.Id, task);
    nextId++;

    return task;
}

/// <summary>Метод поиска задач по ID</summary>
static bool TryFindTask(Dictionary<int, TaskItem> tasks, int taskId, out TaskItem? task)
{
    return tasks.TryGetValue(taskId, out task);
}

/// <summary>Метод для отметки выполнения задачи</summary>
static bool CompleteTask(Dictionary<int, TaskItem> tasks, int taskId, out string errorMessage)
{
    TaskItem? task = null;
    errorMessage= "";


    if (!TryFindTask(tasks, taskId, out task) || task == null)
    {
        errorMessage= $"Задача с номером {taskId} не найдена";
        return false;
    }

    if (task.TryComplete())
    {
        PrintTask(task);
        return true;
    }
    else
    {
        errorMessage= $"Задача с номером {taskId} была ранее отмечена выполенной";
        return false;
    }

}

/// <summary>Метод для возвращения задачи в работу</summary>
static bool ReopenTask(Dictionary<int, TaskItem> tasks, int taskId, out string errorMessage)
{
    TaskItem? task = null;
    errorMessage= "";

    if (!TryFindTask(tasks, taskId, out task) || task == null)
    {
        errorMessage= $"Задача с номером {taskId} не найдена";
        return false;
    }

    if (task.TryReopen())
    {
        PrintTask(task);
        return true;
    }
    else
    {
        errorMessage= $"Задача с номером {taskId} уже находится в работе.";
        return false;
    }
}

static bool RenameTask(Dictionary<int, TaskItem> tasks, int taskId, out string errorMessage, string input)
{
    TaskItem? task = null;
    errorMessage= "";


    if (!TryFindTask(tasks, taskId, out task) || task == null)
    {
        errorMessage= $"Задача с номером {taskId} не найдена";
        return false;
    }

    if (task.TryRename(input))
    {
        PrintTask(task);
        return true;
    }
    else
    {
        errorMessage= $"Задача с номером {taskId} не удалось переименовать";
        return false;
    }
}

///<summary>Метод удаления задачи</summary>
static bool DeleteTask(Dictionary<int, TaskItem> tasks, int taskId)
{

    return tasks.Remove(taskId);

}

/// <summary>Метод для вывода статистики</summary>
static void ShowStatistics(Dictionary<int, TaskItem> tasks)
{
    int completedTasks = 0;
    foreach(var task in tasks)
    {
        if(task.Value.IsCompleted ){
            completedTasks++;
        }
    }

    Console.WriteLine($"""
                === Статистика ===
                Всего задач: {tasks.Count}
                Выполненных: {completedTasks}
                В работе: {tasks.Count - completedTasks}
                Процент выполнения: {(tasks.Count == 0 ? 0 : (double)completedTasks / tasks.Count):P2}
                """);
}

/// <summary>Метод для вывода всех задач</summary>
static bool ShowTasks(Dictionary<int, TaskItem> tasks)
{
    Console.WriteLine("Показать все задачи.");

    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return false;
    }

    foreach (var task in tasks)
    {
        Console.WriteLine($"{task.Key}: {task.Value.Title} [{task.Value.GetStatus()}]");
    }
    return true;
}