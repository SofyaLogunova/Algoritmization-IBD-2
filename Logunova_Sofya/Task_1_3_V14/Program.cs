using System;

static class Program
{
    /// <summary>
    /// Считывает данные о нагреве детали и выводит количество теплоты
    /// </summary>
    static void Main()
    {
        double mass = ReadNumber("Масса детали, кг: ");
        double c = ReadNumber("Удельная теплоёмкость, Дж/(кг·°C): ");
        double t1 = ReadNumber("Начальная температура, °C: ");
        double t2 = ReadNumber("Конечная температура, °C: ");

        double heat = CalculateHeat(mass, c, t1, t2);
        Console.WriteLine($"Количество теплоты = {heat} Дж");
    }

    /// <summary>
    /// Считывает число с клавиатуры
    /// </summary>
    /// <param name="message">Подсказка для ввода</param>
    /// <returns>Введённое число</returns>
    static double ReadNumber(string message)
    {
        Console.Write(message);
        return Convert.ToDouble(Console.ReadLine());
    }

    /// <summary>
    /// Вычисляет количество теплоты, затраченное на нагрев детали
    /// </summary>
    /// <param name="mass">Масса детали в кг</param>
    /// <param name="c">Удельная теплоёмкость в Дж/(кг·°C)</param>
    /// <param name="t1">Начальная температура в °C</param>
    /// <param name="t2">Конечная температура в °C</param>
    /// <returns>Количество теплоты в джоулях</returns>
    static double CalculateHeat(double mass, double c, double t1, double t2)
    {
        return c * mass * (t2 - t1);
    }
}
