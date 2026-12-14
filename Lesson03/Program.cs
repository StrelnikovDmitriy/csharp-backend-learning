string? input;

/*
Задача 1 — Sales Analytics (Array)
decimal[] sales = [120.50m, 340m, 89.99m, 560m, 230m, 150m, 410m];
Циклами рассчитай сумму, среднее, максимум, минимум, количество дней выше среднего. 
Не используй Sum(), Average(), Max(), Min() и LINQ.

Ожидаемый результат:
Total sales: 1900.49 EUR
Average sales: 271.50 EUR
Max sales: 560.00 EUR
Min sales: 89.99 EUR
Days above average: 3
Подсказка: начальное значение min/max можно взять из первого элемента; для подсчёта дней выше среднего сначала нужно вычислить среднее.
 */

#region Задача 1 — Sales Analytics (Array)
decimal[] sales = [120.50m, 340m, 89.99m, 560m, 230m, 150m, 410m];

decimal totalSales = 0m;
decimal averageSales = 0m;
decimal maxSales = sales[0];
decimal minSales = sales[0];
int daysAboveAverag = 0;

foreach (decimal sale in sales)
{
    totalSales += sale;
    if (maxSales < sale)
    {
        maxSales = sale;
    }
    if (minSales > sale)
    {
        minSales = sale;
    }
}

averageSales = totalSales / sales.Length;

foreach (decimal sale in sales)
{
    if (sale > averageSales)
    {
        daysAboveAverag += 1;
    }
}

Console.WriteLine($"""
    Total sales: {totalSales:F2} EUR
    Average sales: {averageSales:F2} EUR
    Max sales: {maxSales:F2} EUR
    Min sales: {minSales:F2} EUR
    Days above average: {daysAboveAverag}
    """);
#endregion

#region Задача 2 — Shopping List (List)
/*
Задача 2 — Shopping List (List)
List<string> products = [];

Меню:
1. Add product
2. Remove product
3. Show products
4. Search product
0. Exit

Добавляй и удаляй по названию, 
Запрети пустые и пробельные названия. 
Дубликаты разрешены. 
ищи через Contains(), 
выводи список с порядковыми номерами от 1 и общее количество. 
Сообщай, если удаляемый продукт не найден или список пуст. 
Обрабатывай некорректные команды и EOF. 
Не путай порядковый номер и индекс.
 */

//List<string> products = [];
//int selectedOperation;
//bool isRunning = true;

//do
//{
//    Console.WriteLine();

//    Console.WriteLine("""
//        1. Добавить продукт
//        2. Удалить продукт
//        3. Показать продукты
//        4. Поиск продуктов
//        0. Выход
//        """);

//    Console.Write("Выберите действие: ");
//    input = Console.ReadLine();
//    Console.WriteLine();


//    if (input == null)
//    {
//        break;
//    }

//    if (!int.TryParse(input, out selectedOperation))
//    {
//        Console.WriteLine("Выберите команду от 0 до 4!!!");
//        Console.WriteLine();
//        continue;
//    }

//    switch (selectedOperation)
//    {
//        case 0:
//            Console.WriteLine("Программа завершена");
//            isRunning = false;
//            break;
//        case 1:
//            Console.WriteLine("Операция добавить продукт:");
//            Console.Write("Введите наименомание продукта (если хотите выйти введите Exit):");
//            input = Console.ReadLine();
//            if (input == null)
//            {
//                isRunning = false;
//                break;
//            }

//            if (String.IsNullOrWhiteSpace(input))
//            {
//                Console.Write("Неверное наименомание продукта:");
//                break;
//            }

//            if (input.ToLower() == "exit")
//            {
//                break;
//            }

//            products.Add(input);

//            break;
//        case 2:
//            Console.WriteLine("Операция удаления продукта.");

//            if (products.Count == 0)
//            {
//                Console.WriteLine("Список пустой.");
//                break;
//            }

//            Console.Write("Введите наименомание продукта (если хотите выйти введите Exit):");
//            input = Console.ReadLine();
//            if (input == null)
//            {
//                isRunning = false;
//                break;
//            }

//            if (String.IsNullOrWhiteSpace(input))
//            {
//                Console.Write("Неверное наименомание продукта:");
//                break;
//            }

//            if (input.ToLower() == "exit")
//            {
//                break;
//            }

//            if (products.Contains(input, StringComparer.OrdinalIgnoreCase))
//            {
//                for (int i = 0; i < products.Count; i++)
//                {
//                    if (products[i].ToLower() == input.ToLower())
//                    {
//                        products.RemoveAt(i);
//                        break;

//                    }
//                }

//                Console.WriteLine($"Продукт с наименованием {input} удален.");
//                Console.WriteLine();
//                if (products.Count == 0)
//                {
//                    Console.WriteLine("Был удален последний продукт. Список пуст.");
//                    break;
//                }
//                Console.WriteLine("Список продуктов:");
//                for (int i = 0; i < products.Count; i++)
//                {
//                    Console.WriteLine($"{i + 1}. {products[i]}");
//                }

//            }
//            else
//            {
//                Console.WriteLine($"Продукт с наименованием {input} не найден.");
//                Console.WriteLine();
//            }


//            break;
//        case 3:
//            Console.WriteLine("Список продуктов.");

//            if (products.Count == 0)
//            {
//                Console.WriteLine("Список пустой.");
//                Console.WriteLine($"Всего продуктов {products.Count}");

//                break;
//            }

//            for (int i = 0; i < products.Count; i++)
//            {
//                Console.WriteLine($"{i + 1}. {products[i]}");
//            }

//            Console.WriteLine();
//            Console.WriteLine($"Всего продуктов {products.Count}");
//            break;
//        case 4:
//            Console.WriteLine("Операция поиска продукта.");

//            if (products.Count == 0)
//            {
//                Console.WriteLine("Список пустой.");
//                break;

//            }

//            Console.Write("Введите наименомание продукта (если хотите выйти введите Exit):");
//            input = Console.ReadLine();
//            if (input == null)
//            {
//                isRunning = false;
//                break;
//            }

//            if (String.IsNullOrWhiteSpace(input))
//            {
//                Console.Write("Неверное наименомание продукта:");
//                break;
//            }

//            if (input.ToLower() == "exit")
//            {
//                break;
//            }

//            if (products.Contains(input, StringComparer.OrdinalIgnoreCase))
//            {
//                Console.WriteLine($"Продукт с наименованием {input} есть в списке.");
//                Console.WriteLine();
//                Console.WriteLine("Список продуктов:");
//                for (int i = 0; i < products.Count; i++)
//                {
//                    Console.WriteLine($"{i + 1}. {products[i]}");
//                }

//            }
//            else
//            {
//                Console.WriteLine($"Продукт с наименованием {input} не найден.");
//                Console.WriteLine();
//            }
//            break;
//        default:
//            Console.WriteLine("Выберите команду от 0 до 4!!!");
//            break;
//    }
//} while (isRunning);
#endregion


#region Задача 3 — Unique Users (HashSet)
/*
Задача 3 — Unique Users (HashSet)
string[] emails =
[
    "alex@mail.com", "john@mail.com", "alex@mail.com",
    "mike@mail.com", "john@mail.com", "anna@mail.com"
];

Создай пустой HashSet<string>, 
перебери исходный массив, 
добавь уникальные email. 

Для каждого дубликата выведи сообщение. 
Посчитай число уникальных адресов и дубликатов. 
Разный регистр считаем разными значениями.
Duplicate: alex@mail.com
Duplicate: john@mail.com

Всего писем: 6
Уникальные письма: 4
дубликаты: 2
 */

//string[] emails =
//[
//    "alex@mail.com", "john@mail.com", "alex@mail.com",
//    "mike@mail.com", "john@mail.com", "anna@mail.com"
//];

//HashSet<string> uniqueEmails = [];
//int duplicatesCount = 0;

//foreach (var email in emails)
//{

//    if (uniqueEmails.Add(email))
//    {

//    }
//    else
//    {
//        duplicatesCount++;
//        Console.WriteLine($"Дубликат: {email}");
//    }
//}

//Console.WriteLine();

//Console.WriteLine($"""
//    Всего писем: {emails.Length}
//    Уникальные письма: {uniqueEmails.Count}
//    Дубликаты: {duplicatesCount}
//    """);

#endregion

/*
Задача 4 — Task Manager
Первая консольная версия будущего TaskFlow. Пока без собственных классов:

Dictionary<int, string> tasks = [];
HashSet<int> completedTasks = [];
int nextId = 1;

В словаре храни ID и название задачи, в множестве — ID завершённых задач.

=== Task Manager ===
1. Add task
2. Show all tasks
3. Find task by ID
4. Complete task
5. Delete task
6. Show statistics
0. Exit

Требования:
1. Каждая новая задача получает уникальный числовой ID; удалённые ID не переиспользуются.
2. Название не может быть пустым или пробельным.
3. Выводи все задачи с ID, названием и статусом Completed / Pending.
4. Поиск по ID реализуй через TryGetValue.
5. Нельзя завершить несуществующую задачу или повторно завершить уже выполненную; выводи понятные сообщения.
6. При удалении задачи её ID также удаляется из completedTasks.
7. Статистика: Total tasks, Completed, Pending. Подумай, нужны ли дополнительные циклы.
8. Некорректный ввод не должен приводить к исключениям. EOF должен корректно завершать программу.
Пример состояния: tasks содержит 1 → Learn C#, 2 → Learn SQL, 3 → Create REST API. completedTasks содержит 1. Статистика: Total tasks: 3, Completed: 1, Pending: 2.

Операции соответствуют CRUD: Create — POST /tasks, Read — GET /tasks/1, Update — PATCH /tasks/1, Delete — DELETE /tasks/1. Пока работаем только в памяти.
 */

#region Задача 4 — Task Manager
Dictionary<int, string> tasks = [];
HashSet<int> completedTasks = [];

int nextId = 1;

int selectedOperation;
bool isRunning = true;

do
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
            Console.WriteLine("Добавление задачи.");
            Console.Write("Выберите наименование задачи (если хотите выйти введите Exit): ");
            input = Console.ReadLine();
            Console.WriteLine();


            if (input == null)
            {
                isRunning = false;
                break;
            }

            if (String.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Пустое наименование задачи.");
                break;
            }

            if (input.ToLower() == "exit")
            {
                break;
            }

            tasks.Add(nextId, input);
            nextId++;

            break;
        case 2:
            Console.WriteLine("Показать все задачи.");

            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                break;
            }

            foreach (var task in tasks)
            {
                string statusTask = completedTasks.Contains(task.Key) ? "Выполнен" : "В работе";
                Console.WriteLine($"{task.Key}: {task.Value} [{statusTask.ToLower()}]");
            }
            break;
        case 3:
            Console.WriteLine("Найти задачу по ID.");
            Console.Write("Введите ID задачи (если хотите выйти введите Exit): ");
            input = Console.ReadLine();
            Console.WriteLine();

            if (input == null)
            {
                isRunning = false;
                break;
            }

            if (String.IsNullOrWhiteSpace(input))
            {
                break;
            }

            if (input.ToLower() == "exit")
            {
                break;
            }

            if (int.TryParse(input, out int numberID))
            {
                if (tasks.TryGetValue(numberID, out string? task))
                {
                    Console.WriteLine(task);
                }
                else
                {
                    Console.WriteLine("Задача не найдена");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат ID");
            }
            break;
        case 4:
            Console.WriteLine("Выполнить задание.");
            Console.Write("Введите номер задачи которую нужно отметить выполненой (если хотите выйти введите Exit): ");
            input = Console.ReadLine();
            Console.WriteLine();

            if (input == null)
            {
                isRunning = false;
                break;
            }

            if (String.IsNullOrWhiteSpace(input))
            {
                break;
            }

            if (input.ToLower() == "exit")
            {
                break;
            }

            if (int.TryParse(input, out int numberIDStatus))
            {
                if (!tasks.ContainsKey(numberIDStatus))
                {
                    Console.WriteLine($"Задача с номером {numberIDStatus} не найдена");
                    break;
                }
                if (completedTasks.Add(numberIDStatus))
                {
                    Console.WriteLine($"Задача с номером {numberIDStatus} отмечена выполенной");
                }
                else
                {
                    Console.WriteLine($"Задача с номером {numberIDStatus} была ранее отмечена выполенной");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат ID");
            }
            break;
        case 5:
            Console.WriteLine("Удаление задачи.");
            Console.Write("Введите ID задачи (если хотите выйти введите Exit): ");
            input = Console.ReadLine();
            Console.WriteLine();


            if (input == null)
            {
                isRunning = false;
                break;
            }

            if (String.IsNullOrWhiteSpace(input))
            {
                break;
            }

            if (input.ToLower() == "exit")
            {
                break;
            }

            if (int.TryParse(input, out int numberIDRemove))
            {
                if (tasks.Remove(numberIDRemove))
                {
                    completedTasks.Remove(numberIDRemove);
                    Console.WriteLine($"Задачи с номером {numberIDRemove} была удалена.");
                }
                else
                {
                    Console.WriteLine($"Задачи с номером {numberIDRemove} несуществует.");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат ID");
            }
            break;
        case 6:
            Console.WriteLine($"""
                === Статистика ===
                Всего задач: {tasks.Count}
                Выполненных: {completedTasks.Count}
                В работе: {tasks.Count - completedTasks.Count}
                """);
            break;
        default:
            Console.WriteLine("Выберите команду от 0 до 6!!!");
            Console.WriteLine();
            break;
    }



} while (isRunning);

#endregion