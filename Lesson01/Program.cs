using System.Text.RegularExpressions;

// Задача №1 — User Profile

//string nameTask1 = "Alex";
//int ageTask1 = 25;
//string positionTask1 = "Frontend Developer";
//int experienceTask1 = 2;
//bool employedTask1 = true;
//decimal salaryTask1 = 2500.50M;

//Console.WriteLine("=== Developer Profile ===\r\n\r\n" +
//    $"Name: {nameTask1}\r\n" +
//    $"Age: {ageTask1}\r\n" +
//    $"Position: {positionTask1}\r\n" +
//    $"Experience: {experienceTask1} years\r\n" +
//    $"Employed: {employedTask1}\r\n" +
//    $"Salary: {salaryTask1} EUR\r\n\r\n");

// Задача №2 — Salary Calculator
string? enterUser = String.Empty;

//Console.Write("Ваше имя: ");

//string? nameUser = Console.ReadLine();

//Console.WriteLine("");

bool loop = true;
//decimal salary = 0;

//while (loop)
//{
//    Console.Write("Месячная зарплата: ");

//    enterUser = Console.ReadLine();

//    if (decimal.TryParse(enterUser, out salary) && salary >= 0)
//    {
//        loop = false;
//    }
//    else
//    {
//        Console.WriteLine("Неверные данные. Попробуйте еще раз!");
//    }
//}

//loop = true;
//int bonus = 0;

//while (loop)
//{
//    Console.Write("Бонусы в процентах: ");

//    enterUser = Console.ReadLine();

//    if (int.TryParse(enterUser, out bonus) && bonus >= 0 && bonus <= 100)
//    {
//        loop = false;
//    }
//    else
//    {
//        Console.WriteLine("Неверные данные. Попробуйте еще раз!");
//    }
//}

//decimal annualSalary = salary * 12;
//decimal annualBonus = annualSalary * bonus / 100;
//decimal totalIncome = annualSalary + annualBonus;

//Console.WriteLine($"Разработчик {nameUser}");
//Console.WriteLine($"Годовая зарплата {annualSalary}");
//Console.WriteLine($"Годовой бонус {annualBonus}");
//Console.WriteLine($"Общий доход {totalIncome}");

// Задача №3 — User Registration

loop = true;
string? nameTask3 = "";

while (loop)
{
    Console.Write("Введите ваше имя: ");

    enterUser = Console.ReadLine() ?? string.Empty;

    if (!String.IsNullOrWhiteSpace(enterUser) && enterUser?.Length >= 2)
    {
        nameTask3 = enterUser;
        loop = false;
    }
    else
    {
        Console.WriteLine("Невернно введено имя");
    }
}

loop = true;
string? emailTask3 = "";

while (loop)
{
    Console.Write("Введите ваш email: ");

    enterUser = Console.ReadLine() ?? string.Empty;

    if (enterUser.Contains("@"))
    {
        emailTask3 = enterUser;
        loop = false;
    }
    else
    {
        Console.WriteLine("Невернно введен email");
    }
}

loop = true;
int ageTask3 = 0;


while (loop)
{
    Console.Write("Введите ваш возраст: ");

    enterUser = Console.ReadLine() ?? string.Empty;

    if (int.TryParse(enterUser, out ageTask3) && ageTask3 >= 18 && ageTask3 <= 100)
    {
        loop = false;
    }
    else
    {
        Console.WriteLine("Возраст должен быть не менее 18 и не более 100 лет");
    }
}

loop = true;
string passwordTask3 = String.Empty;


while (loop)
{
    Console.Write("Введите пароль: ");

    enterUser = Console.ReadLine() ?? string.Empty;

    if (!String.IsNullOrWhiteSpace(enterUser) && enterUser?.Length >= 8)
    {
        passwordTask3 = enterUser;
        loop = false;
    }
    else
    {
        Console.WriteLine("Невернно введен пароль");
    }
}