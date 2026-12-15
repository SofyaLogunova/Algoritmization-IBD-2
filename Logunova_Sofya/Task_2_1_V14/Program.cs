using System;

enum Operation
{
    None,
    Arithmetic,
    Geometric
}

enum ErrorCode
{
    Success,
    InvalidNumber,
    InvalidOperation
}

static class Program
{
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

    static Operation ReadOperation()
    {
        Console.WriteLine($"{(int)Operation.Arithmetic} — сумма, разность и среднее арифметическое");
        Console.WriteLine($"{(int)Operation.Geometric} — среднее геометрическое");
        Console.Write("Выберите действие: ");

        if (!Enum.TryParse(Console.ReadLine(), true, out Operation choice))
            return Operation.None;

        return choice;
    }

    static void ShowArithmetic(long a, long b)
    {
        const double count = 2;

        Console.WriteLine($"Сумма = {a + b}");
        Console.WriteLine($"Разность = {a - b}");
        Console.WriteLine($"Среднее арифметическое = {(a + b) / count}");
    }

    static void ShowGeometric(long a, long b)
    {
        if (a * b > 0)
            Console.WriteLine($"Среднее геометрическое = {Math.Sqrt(a * b)}");
        else
            Console.WriteLine("Нужны два положительных или два отрицательных числа");
    }
}
