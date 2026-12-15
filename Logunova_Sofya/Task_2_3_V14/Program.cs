using System;

static class Program
{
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
