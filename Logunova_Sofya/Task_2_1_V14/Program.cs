using System;

/// <summary>
/// Варианты действий с двумя числами
/// </summary>
enum Operation
{
    None,
    Arithmetic,
    Geometric
}

/// <summary>
/// Коды завершения программы
/// </summary>
enum ErrorCode
{
    Success,
    InvalidNumber,
    InvalidOperation
}

static class Program
{
    /// <summary>
    /// Считывает два целых числа и выполняет выбранное действие
    /// </summary>
    static void Main()
    {
        int a = ReadInt("Первое число: ");
        int b = ReadInt("Второе число: ");
        Operation choice = ReadOperation();

        switch (choice)
        {
            case Operation.Arithmetic:
                ShowArithmetic(a, b);
                break;
            case Operation.Geometric:
                ShowGeometric(a, b);
                break;
            default:
                Console.WriteLine("Неверный выбор действия");
                Environment.Exit((int)ErrorCode.InvalidOperation);
                break;
        }
    }

    /// <summary>
    /// Считывает целое число с клавиатуры
    /// </summary>
    /// <param name="message">Подсказка для ввода</param>
    /// <returns>Введённое целое число</returns>
    static int ReadInt(string message)
    {
        Console.Write(message);
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Введите целое число");
            Environment.Exit((int)ErrorCode.InvalidNumber);
        }
        return number;
    }

    /// <summary>
    /// Показывает меню и считывает выбор пользователя
    /// </summary>
    /// <returns>Выбранное действие или Operation.None при ошибке ввода</returns>
    static Operation ReadOperation()
    {
        Console.WriteLine($"{(int)Operation.Arithmetic} — сумма, разность и среднее арифметическое");
        Console.WriteLine($"{(int)Operation.Geometric} — среднее геометрическое");
        Console.Write("Выберите действие: ");

        if (!Enum.TryParse(Console.ReadLine(), true, out Operation choice))
            return Operation.None;

        return choice;
    }

    /// <summary>
    /// Выводит сумму, разность и среднее арифметическое двух чисел
    /// </summary>
    /// <param name="a">Первое число</param>
    /// <param name="b">Второе число</param>
    static void ShowArithmetic(long a, long b)
    {
        const double count = 2;

        Console.WriteLine($"Сумма = {a + b}");
        Console.WriteLine($"Разность = {a - b}");
        Console.WriteLine($"Среднее арифметическое = {(a + b) / count}");
    }

    /// <summary>
    /// Выводит среднее геометрическое двух чисел одного знака или сообщение об ошибке
    /// </summary>
    /// <param name="a">Первое число</param>
    /// <param name="b">Второе число</param>
    static void ShowGeometric(long a, long b)
    {
        if (a * b > 0)
            Console.WriteLine($"Среднее геометрическое = {Math.Sqrt(a * b)}");
        else
            Console.WriteLine("Нужны два положительных или два отрицательных числа");
    }
}
