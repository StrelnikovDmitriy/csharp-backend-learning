using static System.Net.Mime.MediaTypeNames;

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
decimal summOrderTask1 = 0;
decimal discountOrderTask1 = 0; // Скидка в процентах

while (true)
{
    Console.Write("Вводите сумму заказа: ");
    input = Console.ReadLine() ?? String.Empty;

    if (decimal.TryParse(input, out summOrderTask1) && summOrderTask1 > 0)
    {
        if (summOrderTask1 < 100)
        {
            discountOrderTask1 = 0m;

        }
        else if (summOrderTask1 <= 500m)
        {
            discountOrderTask1 = 5m;
        }
        else if (summOrderTask1 <= 1000m)
        {
            discountOrderTask1 = 10m;
        }
        else
        {
            discountOrderTask1 = 15m;
        }

        decimal discountAmount = summOrderTask1 * (discountOrderTask1 / 100);

        Console.WriteLine($"""
        Enter order amount: {summOrderTask1:F2}

        Order amount: {summOrderTask1:F2} EUR
        Discount: {discountOrderTask1:F2}%
        Discount amount: {discountAmount:F2} EUR
        Total: {(summOrderTask1 - discountAmount):F2} EUR
        """);
        break;
    }

    Console.WriteLine("Неверная сумма заказа");
}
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
int statusOrderTask2;

while (true)
{
    Console.Write("Вводите статус заказа: ");
    input = Console.ReadLine() ?? String.Empty;

    if (int.TryParse(input, out statusOrderTask2))
    {
        switch (statusOrderTask2)
        {
            case 0:
                Console.WriteLine("Created");
                break;
            case 1:
                Console.WriteLine("Pending payment");
                break;
            case 2:
                Console.WriteLine("Paid");
                break;
            case 3:
                Console.WriteLine("Shipped");
                break;
            case 4:
                Console.WriteLine("Delivered");
                break;
            case 5:
                Console.WriteLine("Cancelled");
                break;
            default:
                Console.WriteLine("Unknown status");
                break;
        }

        string statusTask2 = statusOrderTask2 switch
        {
            0 => "Created",
            1 => "Pending payment",
            2 => "Paid",
            3 => "Shipped",
            4 => "Delivered",
            5 => "Cancelled",
            _ => "Unknown status"
        };

        Console.WriteLine(statusTask2);

        break;
    }

    Console.WriteLine("Неверный статус заказа.");
}
#endregion

