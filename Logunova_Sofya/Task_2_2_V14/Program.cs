using System;

static class Program
{
    /// <summary>
    /// Проверяет массу посылки и выводит стоимость отправки
    /// </summary>
    static void Main()
    {
        Console.Write("Масса посылки, кг: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal mass) && mass > 0)
            Console.WriteLine($"Стоимость = {CalculatePrice(mass)} ₽");
        else
            Console.WriteLine("Введите положительную массу");
    }

    /// <summary>
    /// Вычисляет стоимость отправки посылки
    /// </summary>
    /// <param name="mass">Масса посылки в килограммах</param>
    /// <returns>Стоимость отправки в рублях</returns>
    static decimal CalculatePrice(decimal mass)
    {
        switch (mass)
        {
            case < 1:
                return 300;
            case <= 5:
                return 500;
            default:
                return 500 + (mass - 5) * 50;
        }
    }
}
