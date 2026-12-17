using System;

static class Program
{
    /// <summary>
    /// Считывает x и выводит значения x и y
    /// </summary>
    static void Main()
    {
        double x = ReadNumber("Введите x: ");
        double y = CalculateY(x);
        Console.WriteLine($"x = {x}, y = {y}");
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
    /// Вычисляет y по заданной формуле
    /// </summary>
    /// <param name="x">Значение аргумента</param>
    /// <returns>Значение функции y</returns>
    static double CalculateY(double x)
    {
        const double a = 2;
        const double b = 1;
        const double c = 3;

        return 3.0 / 4 * a * Math.Sqrt(x * x + b * Math.Abs(x))
            + c * Math.Tan(x / 3);
    }
}
