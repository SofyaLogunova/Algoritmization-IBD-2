using System;

static class Program
{
    /// <summary>
    /// Считывает скорости и время движения, выводит путь лодки
    /// </summary>
    static void Main()
    {
        double speed = ReadNumber("Скорость лодки в стоячей воде, км/ч: ");
        double current = ReadNumber("Скорость течения, км/ч: ");
        double time = ReadNumber("Время движения, ч: ");

        double distance = CalculateDistance(speed, current, time);
        Console.WriteLine($"Путь лодки = {distance} км");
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
    /// Вычисляет путь лодки по течению
    /// </summary>
    /// <param name="speed">Скорость лодки в стоячей воде в км/ч</param>
    /// <param name="current">Скорость течения в км/ч</param>
    /// <param name="time">Время движения в часах</param>
    /// <returns>Путь лодки в километрах</returns>
    static double CalculateDistance(double speed, double current, double time)
    {
        return (speed + current) * time;
    }
}
