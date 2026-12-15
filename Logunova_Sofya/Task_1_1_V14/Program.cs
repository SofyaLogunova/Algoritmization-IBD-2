using System;

static class Program
{
    static void Main()
    {
        double x = ReadNumber("Введите x: ");
        double y = CalculateY(x);
        Console.WriteLine($"x = {x}, y = {y}");
    }

    static double ReadNumber(string message)
    {
        Console.Write(message);
        return Convert.ToDouble(Console.ReadLine());
    }

    static double CalculateY(double x)
    {
        const double a = 2;
        const double b = 1;
        const double c = 3;

        return 3.0 / 4 * a * Math.Sqrt(x * x + b * Math.Abs(x))
            + c * Math.Tan(x / 3);
    }
}
