// Задача №1 — User Profile

using System.Text.RegularExpressions;

string name = "Alex";
int age = 25;
string position = "Frontend Developer";
int experience = 2;
bool employed = true;
decimal Salary = 2500.50M;

// Задача №2 — Salary Calculator
string? enterUser;

Console.Write("Ваше имя: ");

string? nameUser = Console.ReadLine();

Console.WriteLine("");

bool loop = true;
decimal salary = 0;

while (loop)
{
    Console.Write("Месячная зарплата: ");

    enterUser = Console.ReadLine();

    if (decimal.TryParse(enterUser, out salary) && salary >= 0)
    {
        loop = false;
    }
    else
    {
        Console.WriteLine("Неверные данные. Попробуйте еще раз!");
    }
}

loop = true;
int bonus = 0;

while (loop)
{
    Console.Write("Бонусы в процентах: ");

    enterUser = Console.ReadLine();

    if (int.TryParse(enterUser, out bonus) && bonus >= 0 && bonus <= 100)
    {
        loop = false;
    }
    else
    {
        Console.WriteLine("Неверные данные. Попробуйте еще раз!");
    }
}

decimal annualSalary = salary * 12;
decimal annualBonus = annualSalary * bonus / 100;
decimal totalIncome = annualSalary + annualBonus;

Console.WriteLine($"Разработчик {nameUser}");
Console.WriteLine($"Годовая зарплата {annualSalary}");
Console.WriteLine($"Годовой бонус {annualBonus}");
Console.WriteLine($"Общий доход {totalIncome}");

// Задача №3 — User Registration

loop = true;
string? nameTask3 = "";

while (loop)
{
    Console.Write("Введите ваше имя: ");

    enterUser = Console.ReadLine();

    if (enterUser.Length >= 2)
    {
        nameTask3 = enterUser;
        loop = false;
    }
}

loop = true;
string? emailTask3 = "";
string pattern = @"@+";

while (loop)
{
    Console.Write("Введите ваш email: ");

    enterUser = Console.ReadLine();

    if (Regex.IsMatch(enterUser, pattern))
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

    enterUser = Console.ReadLine();
    
    if(int.TryParse(enterUser, out ageTask3) && ageTask3 >= 18 && ageTask3 <= 100)
    {
        loop = false;
    }
    else
    {
        Console.WriteLine("Возраст должен быть не менее 18 и не более 100 лет");
    }
}