using System;

static class Program
{
    static void Main()
    {
        double speed = ReadNumber("Скорость лодки в стоячей воде, км/ч: ");
        double current = ReadNumber("Скорость течения, км/ч: ");
        double time = ReadNumber("Время движения, ч: ");

        double distance = CalculateDistance(speed, current, time);
        Console.WriteLine($"Путь лодки = {distance} км");
    }

    static double ReadNumber(string message)
    {
        Console.Write(message);
        return Convert.ToDouble(Console.ReadLine());
    }

    static double CalculateDistance(double speed, double current, double time)
    {
        return (speed + current) * time;
    }
}
