using System;

static class Program
{
    static void Main()
    {
        double mass = ReadNumber("Масса детали, кг: ");
        double c = ReadNumber("Удельная теплоёмкость, Дж/(кг·°C): ");
        double t1 = ReadNumber("Начальная температура, °C: ");
        double t2 = ReadNumber("Конечная температура, °C: ");

        double heat = CalculateHeat(mass, c, t1, t2);
        Console.WriteLine($"Количество теплоты = {heat} Дж");
    }

    static double ReadNumber(string message)
    {
        Console.Write(message);
        return Convert.ToDouble(Console.ReadLine());
    }

    static double CalculateHeat(double mass, double c, double t1, double t2)
    {
        return c * mass * (t2 - t1);
    }
}
