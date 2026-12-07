string? input;
/*
Задача №1 — Order Discount

10 минут
Сложность: 1/5
Напиши программу расчёта скидки интернет-магазина.

Пользователь вводит сумму заказа. Программа определяет размер скидки.
Сумма заказа	        Скидка
Менее 100 EUR	        0%
От 100 до 499,99 EUR	5%
От 500 до 999,99 EUR	10%
От 1000 EUR	            15%

Требования:
- Использовать decimal.
- Использовать if / else if / else.
- Проверять корректность суммы.
- Вывести размер скидки в деньгах и итоговую стоимость.
Пример:
Enter order amount: 750

Order amount: 750 EUR
Discount: 10%
Discount amount: 75 EUR
Total: 675 EUR
*/

#region Задача №1 — Order Discount
//decimal orderAmountTask1 = 0;
//decimal discountPercentTask1 = 0; // Скидка в процентах

//while (true)
//{
//    Console.Write("Вводите сумму заказа: ");
//    input = Console.ReadLine();

//    if (decimal.TryParse(input, out orderAmountTask1) && orderAmountTask1 > 0)
//    {
//        if (orderAmountTask1 < 100)
//        {
//            discountPercentTask1 = 0m;

//        }
//        else if (orderAmountTask1 < 500m)
//        {
//            discountPercentTask1 = 5m;
//        }
//        else if (orderAmountTask1 < 1000m)
//        {
//            discountPercentTask1 = 10m;
//        }
//        else
//        {
//            discountPercentTask1 = 15m;
//        }

//        decimal discountAmount = orderAmountTask1 * (discountPercentTask1 / 100);

//        Console.WriteLine($"""
//        Enter order amount: {orderAmountTask1:F2}

//        Order amount: {orderAmountTask1:F2} EUR
//        Discount: {discountPercentTask1:F2}%
//        Discount amount: {discountAmount:F2} EUR
//        Total: {(orderAmountTask1 - discountAmount):F2} EUR
//        """);
//        break;
//    }

//    Console.WriteLine("Неверная сумма заказа");
//}
#endregion

/*
Задача №2 — Order Status

10 минут
Сложность: 2/5
Напиши программу, которая принимает числовой статус заказа и выводит его описание.

Код	Статус
0	Created
1	Pending payment
2	Paid
3	Shipped
4	Delivered
5	Cancelled

Если пользователь ввёл неизвестный код, вывести Unknown status. Некорректный числовой ввод обработать через TryParse.

Реализуй два варианта: обычный switch и современный switch expression.
*/

#region Задача №2 — Order Status
//int statusOrderTask2;

//while (true)
//{
//    Console.Write("Вводите статус заказа: ");
//    input = Console.ReadLine();

//    if (int.TryParse(input, out statusOrderTask2))
//    {
//        switch (statusOrderTask2)
//        {
//            case 0:
//                Console.WriteLine("Created");
//                break;
//            case 1:
//                Console.WriteLine("Pending payment");
//                break;
//            case 2:
//                Console.WriteLine("Paid");
//                break;
//            case 3:
//                Console.WriteLine("Shipped");
//                break;
//            case 4:
//                Console.WriteLine("Delivered");
//                break;
//            case 5:
//                Console.WriteLine("Cancelled");
//                break;
//            default:
//                Console.WriteLine("Unknown status");
//                break;
//        }

//        string statusTask2 = statusOrderTask2 switch
//        {
//            0 => "Created",
//            1 => "Pending payment",
//            2 => "Paid",
//            3 => "Shipped",
//            4 => "Delivered",
//            5 => "Cancelled",
//            _ => "Unknown status"
//        };

//        Console.WriteLine(statusTask2);

//        break;
//    }

//    Console.WriteLine("Неверный статус заказа.");
//}
#endregion

//Задача №3 — Login System

//20 минут
//Сложность: 3/5
//Реализуй упрощённую систему авторизации.

//Заранее заданные учебные данные:
//string correctLogin = "admin";
//string correctPassword = "admin123";


//Требования:
//-Пользователь вводит логин и пароль.
//- Максимальное количество попыток — 3.
//- При успешном входе завершить цикл через break.
//- При ошибке показать количество оставшихся попыток.
//- После трёх неудачных попыток вывести Account locked.
//- Не выводить пароль в консоль как часть результата.

//Пример:
//Login: admin
//Password: test
//Invalid credentials.
//Attempts remaining: 2

//Login: admin
//Password: admin123
//Login successful!

//Это исключительно учебная имитация. В настоящем Backend пароли не хранят в открытом виде.

#region Задача №3 — Login System
//string correctLogin = "admin";
//string correctPassword = "admin123";
//int remainingAttemptsTask3 = 3;

//string? inputCorrectLogin;
//string? inputCorrectPassword;

//while (remainingAttemptsTask3 > 0)
//{
//    Console.Write("Login: ");
//    inputCorrectLogin = Console.ReadLine() ?? String.Empty;
//    Console.Write("Password: ");
//    inputCorrectPassword = Console.ReadLine() ?? String.Empty;

//    if (correctLogin == inputCorrectLogin && correctPassword == inputCorrectPassword)
//    {
//        Console.WriteLine("Login successful!");
//        break;
//    }
//    else
//    {
//        remainingAttemptsTask3--;

//        Console.WriteLine("Invalid credentials.");
//        Console.WriteLine($"Attempts remaining: {remainingAttemptsTask3}");
//        if (remainingAttemptsTask3 == 0)
//        {
//            Console.WriteLine("Account locked!!!");
//        }
//    }
//}
#endregion

//Задача №4 — Banking System

//30 минут
//Сложность: 4/5
//Создай консольное банковское приложение.

//Начальный баланс:
//decimal balance = 1000m;


//Пользователю постоянно отображается меню:
//=== Banking System ===

//1.Check balance
//2. Deposit money
//3. Withdraw money
//0. Exit

//Select operation:


//Команда Действие
//1	Показать текущий баланс
//2	Пополнить баланс
//3	Снять деньги
//0	Завершить программу

//Обязательные требования:
//-Использовать цикл while или do while.
//- Использовать switch.
//- Использовать decimal для денежных операций.
//- Запретить пополнение и снятие отрицательных и нулевых сумм.
//- Запретить снятие суммы больше текущего баланса.
//- Обработать некорректный ввод.
//- После каждой операции снова показывать меню.
//- При выборе 0 завершить программу.

#region Задача №4 — Banking System
decimal balanceTask4 = 1000m;

int selectedOperationTask4;
bool isRunning = true;

do
{
    Console.WriteLine("""
    === Banking System ===

    1. Показать текущий баланс
    2. Пополнить баланс
    3. Снять деньги
    0. Завершить программу
    """);
    Console.WriteLine("");


    Console.Write("Выберите операцию: ");
    input = Console.ReadLine();
    Console.WriteLine("");

    if (input == null)
    {
        Console.WriteLine("Входной поток завершён");
        break;
    }

    if (!int.TryParse(input, out selectedOperationTask4))
    {
        Console.WriteLine("Неверная команда!!!");
        continue;
    }
    switch (selectedOperationTask4)
    {
        case 0:
            isRunning = false;
            Console.WriteLine("Программа завершина");
            break;
        case 1:
            Console.WriteLine($"Текущий баланс: {balanceTask4}");
            Console.WriteLine("");
            break;
        case 2:
            while (true)
            {
                Console.Write("Сумма пополнения баланса (если хотите выйти введите Exit): ");
                input = Console.ReadLine();

                if (input == null)
                {
                    isRunning = false;
                    break;
                }

                if (decimal.TryParse(input, out decimal depositAmount) && depositAmount > 0)
                {
                    balanceTask4 += depositAmount;
                    Console.WriteLine($"Текущий баланс: {balanceTask4}");
                    Console.WriteLine("");
                    break;
                }
                else if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Вы в главном меню");
                    break;
                }

                Console.WriteLine("Неверная сумма пополнения баланса!!!");
                Console.WriteLine("");
            }
            break;
        case 3:
            if (balanceTask4 > 0)
            {
                while (true)
                {
                    Console.Write("Сумма для снятия (если хотите выйти введите Exit): ");
                    input = Console.ReadLine();

                    if (input == null)
                    {
                        isRunning = false;
                        break;
                    }

                    if (decimal.TryParse(input, out decimal withdrawAmount) && withdrawAmount > 0 && withdrawAmount <= balanceTask4)
                    {
                        balanceTask4 -= withdrawAmount;
                        Console.WriteLine($"Текущий баланс: {balanceTask4}");
                        Console.WriteLine("");
                        break;
                    }
                    else if (input.ToLower() == "exit")
                    {
                        Console.WriteLine("Вы в главном меню");
                        break;
                    }

                    Console.WriteLine("Неверная сумма для сняти!!!");
                    Console.WriteLine("");
                }
            }
            else
            {
                Console.WriteLine("На балансе нет денег!!!");
                Console.WriteLine("");
            }
            break;
        default:
            Console.WriteLine("Неверная команда");
            break;

    }
} while (isRunning);
#endregion