using System.Xml.Linq;

static decimal Add(decimal a, decimal b) { return a + b; }
static decimal Subtract(decimal a, decimal b) { return a - b; }
static decimal Multiply(decimal a, decimal b) { return a * b; }
static decimal Divide(decimal a, decimal b) { return a / b; }

Console.WriteLine($"""
    Add {Add(20m, 5m)}
    Subtract {Subtract(20m, 5m)}
    Multiply {Multiply(20m, 5m)}
    Divide {Divide(20m, 5m)}
    
    """);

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

Console.WriteLine($"""
    null {IsValidName(null)} {IsValidEmail(null)}
    пустую строку {IsValidName("")} {IsValidEmail("")}
    возраст 17 {IsValidAge(17)}
    возраст 18 {IsValidAge(18)}
    возраст 19 {IsValidAge(19)}
    возраст 100 {IsValidAge(100)}
    возраст 101 {IsValidAge(101)}
    """);

static decimal CalculateTotalSales(decimal[] sales)
{
    decimal result = 0m;

    foreach (var s in sales)
    {
        result += s;
    }

    return result;
}

decimal[] januarySales = [100m, 250m, 50m];

decimal[] februarySales = [500m, 200m, 300m];

decimal[] marchSales = [];

Console.WriteLine();
Console.WriteLine($"""
    {CalculateTotalSales(januarySales)}
    {CalculateTotalSales(februarySales)}
    {CalculateTotalSales(marchSales)}
    """);
