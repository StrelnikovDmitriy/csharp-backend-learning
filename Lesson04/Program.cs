#region Упражнение №1 — Calculator
/*
Создай четыре метода:
static decimal Add(decimal a, decimal b)

static decimal Subtract(decimal a, decimal b)

static decimal Multiply(decimal a, decimal b)

static decimal Divide(decimal a, decimal b)


Каждый метод должен возвращать результат соответствующей операции.

Вызови все четыре метода с аргументами 20m и 5m.

Ожидаемые результаты:
Метод Результат
Add	25
Subtract	15
Multiply	100
Divide	4
В этом упражнении используй ненулевой делитель. Обработку деления на ноль разберём отдельно.*/

static decimal Add(decimal a, decimal b) { return a + b; }
static decimal Subtract(decimal a, decimal b) { return a - b; }
static decimal Multiply(decimal a, decimal b) { return a * b; }
static decimal Divide(decimal a, decimal b) { return a / b; }

static void RunCalculator()
{
    Console.WriteLine($"""
    Add {Add(20m, 5m)}
    Subtract {Subtract(20m, 5m)}
    Multiply {Multiply(20m, 5m)}
    Divide {Divide(20m, 5m)}
    
    """);
}
#endregion

#region Упражнение №2 — User Validator
/*Реализуй три метода:
static bool IsValidName(string? name)

static bool IsValidEmail(string? email)

static bool IsValidAge(int age)


Правила из первого урока:
-Имя: не пустое, не пробельное, минимум 2 символа.
- Email: не пустой, содержит @.
- Возраст: от 18 до 100 включительно.
Каждый метод возвращает только true или false. Ничего не выводит в консоль.

Проверь самостоятельно пограничные значения: null, пустую строку, возраст 17, 18, 100 и 101.*/

static bool IsValidName(string? name)
{
    if (String.IsNullOrWhiteSpace(name))
    {
        return false;
    }

    return name.Length >= 2;
}

static bool IsValidEmail(string? email)
{

    if (String.IsNullOrWhiteSpace(email))
    {
        return false;
    }

    return email.Contains('@');
}

static bool IsValidAge(int age)
{
    return age >= 18 && age <= 100;
}

static void RunUserValidator()
{
    Console.WriteLine($"""
    null {IsValidName(null)} {IsValidEmail(null)}
    пустую строку {IsValidName("")} {IsValidEmail("")}
    возраст 17 {IsValidAge(17)}
    возраст 18 {IsValidAge(18)}
    возраст 19 {IsValidAge(19)}
    возраст 100 {IsValidAge(100)}
    возраст 101 {IsValidAge(101)}
    """);
}
#endregion

#region Упражнение №3 — Sales Total
/*
Создай метод:
static decimal CalculateTotalSales(decimal[] sales)


Метод принимает массив продаж и возвращает общую сумму.

Используй foreach, без LINQ.

Проверь его на двух разных массивах, а также на пустом массиве.
decimal[] januarySales = [100m, 250m, 50m];

decimal[] februarySales = [500m, 200m, 300m];


Ожидаемые результаты: 400, 1000 и 0 для пустого массива.

Здесь ты впервые будешь передавать целую коллекцию в собственный метод.
*/
static decimal CalculateTotalSales(decimal[] sales)
{
    decimal result = 0m;

    foreach (var s in sales)
    {
        result += s;
    }

    return result;
}

static void RunSalesTotal()
{
    decimal[] januarySales = [100m, 250m, 50m];

    decimal[] februarySales = [500m, 200m, 300m];

    decimal[] marchSales = [];

    Console.WriteLine();
    Console.WriteLine($"""
        {CalculateTotalSales(januarySales)}
        {CalculateTotalSales(februarySales)}
        {CalculateTotalSales(marchSales)}
        """);
}
#endregion

#region Упражнение №4 — Balance Manager
/*
Упражнение №4 — Balance Manager
5 минут
Создай два метода:
static void Deposit(ref decimal balance, decimal amount)

static bool TryWithdraw(ref decimal balance, decimal amount)


Начальный баланс:
decimal balance = 1000m;


Пополнение должно принимать только положительную сумму. Снятие должно возвращать false при недостаточном балансе или некорректной сумме и true при успехе.

Проверь последовательность операций:
Операция	Баланс после
Пополнение 500	1500
Снятие 200	1300
Снятие 2000	1300
Пополнение −100	1300
Снятие 0	1300
Методы не должны самостоятельно запрашивать ввод или выводить информацию в консоль.
 */

static void RunBalanceManager()
{
    decimal balance = 1000m;
    decimal amount = 0;

    BalanceManager(ref balance, ref amount);
}

/// <summary>Метод для ввода суммы</summary>
/// <param name="amount">Сумма переданная по ссылке</param>
static bool EnteryAmount(ref decimal amount, ref bool isRunning)
{

    Console.WriteLine();
    Console.Write("Введите число:");
    var input = Console.ReadLine();

    if (input == null)
    {
        Console.WriteLine("Входной поток завершён.");
        isRunning = false;
        return false;
    }

    if (decimal.TryParse(input, out amount) && amount > 0)
    {
        Console.WriteLine(amount);
        return true;
    }
    else if (amount < 0)
    {
        Console.WriteLine("Число должно быть больше 0");
        return false;
    }
    else
    {
        Console.WriteLine("Введите число");
        return false;
    }
}

static void ShowMenu()
{
    Console.WriteLine("""
        ==== Balance Manager ====
        1. Пополнить
        2. Снять
        0. Выход
        """);
}

static void BalanceManager(ref decimal balance, ref decimal amount)
{
    bool isRunning = true;
    do
    {
        Console.WriteLine();
        ShowMenu();

        Console.WriteLine();
        Console.Write("Введите тип операции:");
        var input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Входной поток завершён.");
            isRunning = false;
            break;
        }

        if (int.TryParse(input, out int selectedOperation))
        {
            switch (selectedOperation)
            {
                case 0:
                    Console.WriteLine("Выход.");
                    isRunning = false;
                    break;
                case 1:
                    if (!EnteryAmount(ref amount, ref isRunning))
                    {
                        break;
                    }
                    if(Deposit(ref balance, amount))
                    {
                        Console.WriteLine($"""
                        Пополнение: 
                            Сумма: {amount}
                            Баланс: {balance}
                        """);
                    }
                    else
                    {
                        Console.WriteLine("Неверная сумма пополнения");
                    }
                    
                    break;
                case 2:
                    if (!EnteryAmount(ref amount, ref isRunning))
                    {
                        break;
                    }
                    if (TryWithdraw(ref balance, amount))
                    {
                        Console.WriteLine($"""
                        Списание: 
                            Сумма: {amount}
                            Баланс: {balance}
                        """);
                    }
                    else
                    {
                        Console.WriteLine("Неверная сумма списания");
                    }

                    break;
                default:
                    Console.WriteLine("Не верный номер операцции");
                    break;


            }
        }
    } while (isRunning);
}

static bool Deposit(ref decimal balance, decimal amount)
{
    if (amount <= 0)
    {
        return false;
    }
    balance += amount;

    return true;
}

static bool TryWithdraw(ref decimal balance, decimal amount)
{
    if (amount > balance || amount <= 0)
    {
        return false;
    }

    balance -= amount;
    return true;
}
#endregion

#region Упражнение №5 — User Search
/*
Создай словарь:
Dictionary<int, string> users = new()
{
    { 1, "Alex" },
    { 2, "John" },
    { 3, "Mike" }
};


Реализуй собственный метод:
static bool TryFindUser(
    Dictionary<int, string> users,
    int id,
    out string? name)


Используй TryGetValue().

Проверь два сценария:
ID  return	out name
2	true	John
999	false	null
Цель — закрепить передачу коллекций и выходных параметров.
*/

static void RunUserSearch()
{
    Dictionary<int, string> users = new()
    {
        { 1, "Alex" },
        { 2, "John" },
        { 3, "Mike" }
    };
    string? name = "";

    Console.WriteLine($"2 {TryFindUser(users, 2, out name)} {name}");
    Console.WriteLine($"999 {TryFindUser(users, 999, out name)} {name}");
}

static bool TryFindUser(Dictionary<int, string> users, int id, out string? name)
{
    return users.TryGetValue(id, out name);
}

Console.WriteLine();
#endregion


RunCalculator();
RunUserValidator();
RunSalesTotal();
RunBalanceManager();
RunUserSearch();
RunTaskManager();


#region Упражнение №6 — Task Manager
static void RunTaskManager()
{
    Dictionary<int, string> tasks = [];
    HashSet<int> completedTasks = [];
    string errorCompleteTask = "";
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
            Console.WriteLine("Выберите команду от 0 до 6!!!");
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
                if (!ReadUserInput(out input, ref isRunning, "Добавление задачи.", "Введите наименование задачи"))
                {
                    break;
                }

                AddTask(tasks, input, ref nextId);

                break;
            case 2:
                if (!ShowTasks(tasks, completedTasks))
                {
                    break;
                }
                break;
            case 3:
                string titleTask = "";

                if (!ReadUserInput(out input, ref isRunning, "Найти задачу по ID.", "Введите ID задачи"))
                {
                    break;
                }

                if (!TryParsePositiveInt(input, out taskId))
                {
                    Console.WriteLine("Неверный ID.");
                    break;
                }

                if (TryFindTask(tasks, taskId, ref titleTask))
                {
                    Console.WriteLine(titleTask);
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

                if (CompleteTask(tasks, completedTasks, taskId, ref errorCompleteTask))
                {
                    Console.WriteLine($"Задача с номером {taskId} отмечена выполенной");
                }
                else
                {
                    foreach (var item in errorCompleteTask)
                    {
                        Console.WriteLine(item);
                    }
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

                if (DeleteTask(tasks, completedTasks, taskId))
                {
                    Console.WriteLine($"Задачи с номером {taskId} была удалена.");
                }
                else
                {
                    Console.WriteLine($"Задачи с номером {taskId} несуществует.");
                }
                break;
            case 6:
                ShowStatistics(tasks, completedTasks);
                break;
            default:
                Console.WriteLine("Выберите команду от 0 до 6!!!");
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
        0. Выход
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
    if (int.TryParse(input, out number))
    {
        if (number < 0)
        {
            return false;
        }
        return true;
    }
    return false;
}

///<summary>Метод добавления задачи</summary>
static void AddTask(Dictionary<int, string> tasks,
                    string input,
                    ref int nextId)
{
    tasks.Add(nextId, input);
    nextId++;
}

/// <summary>Метод поиска задач по ID</summary>
static bool TryFindTask(Dictionary<int, string> tasks, int taskId, ref string titleTask)
{
    if (tasks.TryGetValue(taskId, out string? task))
    {
        titleTask = task;
        return true;
    }
    return false;


}

/// <summary>Метод для отметки выполнения задачи</summary>
static bool CompleteTask(Dictionary<int, string> tasks, HashSet<int> completedTasks, int taskId, ref string errorCompleteTask)
{
    errorCompleteTask = "";

    if (!tasks.ContainsKey(taskId))
    {
        errorCompleteTask = $"Задача с номером {taskId} не найдена";
        return false;
    }
    if (completedTasks.Add(taskId))
    {
        return true;
    }
    else
    {
        errorCompleteTask = $"Задача с номером {taskId} была ранее отмечена выполенной";
        return false;
    }

}

///<summary>Метод удаления задачи</summary>
static bool DeleteTask(Dictionary<int, string> tasks, HashSet<int> completedTasks, int taskId)
{

    if (tasks.Remove(taskId))
    {
        completedTasks.Remove(taskId);
        return true;
    }
    else
    {
        return false;
    }

}

/// <summary>Метод для вывода статистики</summary>
static void ShowStatistics(Dictionary<int, string> tasks, HashSet<int> completedTasks)
{
    Console.WriteLine($"""
                === Статистика ===
                Всего задач: {tasks.Count}
                Выполненных: {completedTasks.Count}
                В работе: {tasks.Count - completedTasks.Count}
                """);
}

/// <summary>Метод для вывода всех задач</summary>
static bool ShowTasks(Dictionary<int, string> tasks, HashSet<int> completedTasks)
{
    Console.WriteLine("Показать все задачи.");

    if (tasks.Count == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return false;
    }

    foreach (var task in tasks)
    {
        string statusTask = completedTasks.Contains(task.Key) ? "Выполнен" : "В работе";
        Console.WriteLine($"{task.Key}: {task.Value} [{statusTask.ToLower()}]");
    }
    return true;
}
#endregion