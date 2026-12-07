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
    if(maxSales < sale)
    {
        maxSales = sale;
    }
    if(minSales > sale)
    {
        minSales = sale;
    }
}

averageSales = totalSales / sales.Length;

foreach (decimal sale in sales)
{
    if(sale > averageSales)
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