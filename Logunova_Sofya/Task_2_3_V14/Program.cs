using System;

static class Program
{
    /// <summary>
    /// Считывает четыре числа и выводит номер отличающегося числа
    /// </summary>
    static void Main()
    {
        decimal a1 = ReadNumber("a1 = ");
        decimal a2 = ReadNumber("a2 = ");
        decimal a3 = ReadNumber("a3 = ");
        decimal a4 = ReadNumber("a4 = ");

        int n = FindNumber(a1, a2, a3, a4);
        if (n == 0)
            Console.WriteLine("Три числа должны быть равны, а четвёртое отличаться");
        else
            Console.WriteLine($"n = {n}");
    }

    /// <summary>
    /// Считывает число с клавиатуры
    /// </summary>
    /// <param name="message">Подсказка для ввода</param>
    /// <returns>Введённое число</returns>
    static decimal ReadNumber(string message)
    {
        const int inputError = 1;

        Console.Write(message);
        if (!decimal.TryParse(Console.ReadLine(), out decimal number))
        {
            Console.WriteLine("Введите число");
            Environment.Exit(inputError);
        }
        return number;
    }

    /// <summary>
    /// Находит число, которое отличается от трёх остальных
    /// </summary>
    /// <param name="a1">Первое число</param>
    /// <param name="a2">Второе число</param>
    /// <param name="a3">Третье число</param>
    /// <param name="a4">Четвёртое число</param>
    /// <returns>Номер отличающегося числа от 1 до 4 или 0, если условие не выполнено</returns>
    static int FindNumber(decimal a1, decimal a2, decimal a3, decimal a4)
    {
        if (a2 == a3 && a3 == a4 && a1 != a2)
            return 1;
        if (a1 == a3 && a3 == a4 && a2 != a1)
            return 2;
        if (a1 == a2 && a2 == a4 && a3 != a1)
            return 3;
        if (a1 == a2 && a2 == a3 && a4 != a1)
            return 4;

        return 0;
    }
}
