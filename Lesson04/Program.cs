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
    if (name == null)
    {
        return false;
    }

    if (String.IsNullOrWhiteSpace(name))
    {
        return false;
    }

    if (name.Length >= 2)
    {
        return true;
    }

    return false;
}

static bool IsValidEmail(string? email)
{
    if (email == null)
    {
        return false;
    }

    if (String.IsNullOrWhiteSpace(email))
    {
        return false;
    }

    if (email.Contains('@'))
    {
        return true;
    }

    return false;
}

static bool IsValidAge(int age)
{
    if (age >= 18 && age <= 100)
    {
        return true;
    }
    return false;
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

// Ответы на вопросы
/*
Вопрос №1 параметры задаются в методе, то что принимает метод. Аргумент это то что мы передаем в метод (в параметры)
Вопрос №2  14
Вопрос №3  нет, будет ошибка , не знаю ее название, потому что у метода только один выход внутри условия. А если условие не  выполнится
Вопрос №4  когда в методе мы дойдем до условия мы просто выйдем из метода так как 15 меньше 18 и будет выведено в консоль Program completed
Вопрос №5  Может быть потому что мы не сможем использовать эту скидку дальше в коде
 */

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
static decimal EnteryAmount(ref decimal amount)
{
    do
    {
        Console.WriteLine();
        Console.Write("Введите число:");
        var input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Входной поток завершён.");
            return amount = 0;
        }

        if (decimal.TryParse(input, out amount) && amount > 0)
        {
            Console.WriteLine(amount);
            return amount;
        }
        else if (amount < 0)
        {
            Console.WriteLine("Число должно быть больше 0");
        }
        else
        {
            Console.WriteLine("Введите число");
        }
    }
    while (true);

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
                    EnteryAmount(ref amount);
                    Deposit(ref balance, amount);
                    Console.WriteLine($"""
                        Пополнение: 
                            Сумма: {amount}
                            Баланс: {balance}
                        """);
                    break;
                case 2:
                    EnteryAmount(ref amount);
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
                        Console.WriteLine("Сумма списания не должна привышать баланас");
                    }

                    break;
                default:
                    Console.WriteLine("Не верный номер операцции");
                    break;


            }
        }
    } while (isRunning);
}

static void Deposit(ref decimal balance, decimal amount)
{
    balance += amount;
}

static bool TryWithdraw(ref decimal balance, decimal amount)
{
    if (amount > balance)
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
    string name = "";

    Console.WriteLine($"2 {TryFindUser(users, 2, out name)} {name}");
    Console.WriteLine($"999 {TryFindUser(users, 999, out name)} {name}");
}

static bool TryFindUser(Dictionary<int, string> users, int id, out string? name){
    if (users.TryGetValue(id, out name))
    {
        return true;
    }
    return false;
}

Console.WriteLine();
#endregion

// Ответы на вопросы
/* 
Вопрос №1 будет выведено число 10, так как аргумент мы передаем не по ссылке 
Вопрос №2 будет выведено число 100, так как мы передаем уже по ссылке, переменная внутри метода изменит свое значение
Вопрос №3 так как List является ссылочным типом, то в метод он передается по ссылке, а значит в него будет добавлено 40 и удалено 10
Элементы в списке: [20, 30, 40,]
Кол-во: 3
Вопрос №4 будет выведено 10, так как в методе мы меняем ссылку 
Вопрос №5 так как тут идет передача через входоной параметр out а для out обязательно чтобы в методе было присвое значение, то данные код не скомпилируется
Вопрос №6 нет. переменная number на ходит в окржуения метода ShowNumber и снаружи ее не видно
Вопрос №7 1. это то что для ref требуется начальное значени, а out нет 
          2. это то что для out метод обязан присвоить значение перед нормальным выходом, а ref нет 
Вопрос №8 потому что Dicrionary это ссылачная переменая 

Вопрос №14 тут мы полностью заменяем ссылку на список и будет выведено 2 и 100. Если передовать без ref  то мы передаем ссылку на список
Вопрос №15 тут как со списком когда мы пытаемся поменять ссылку на список без ref будет выведено Alex
Вопрос №16 будет выведено 1 3 4 done, цикл не завершится произайдет только выход изи метода 
Вопрос №17 static bool DeleteTask я выберу варианет с возращающим значение, которое уведомит об успешном удалении. 
            Учитываю нашу архитектуру нужно еще передать completedTasks
 */

RunCalculator();
RunUserValidator();
RunSalesTotal();
RunBalanceManager();
RunUserSearch();
//RunTaskManager();