static int ReadInt(string message)
{
    Console.Write(message);
    if (!int.TryParse(Console.ReadLine(), out int number))
    {
        Console.WriteLine("Введите целое число");
        Environment.Exit(1);
    }
    return number;
}

static void ShowArithmetic(long a, long b)
{
    Console.WriteLine($"Сумма = {a + b}");
    Console.WriteLine($"Разность = {a - b}");
    Console.WriteLine($"Среднее арифметическое = {(a + b) / 2.0}");
}

static void ShowGeometric(long a, long b)
{
    if (a * b > 0)
        Console.WriteLine($"Среднее геометрическое = {Math.Sqrt(a * b)}");
    else
        Console.WriteLine("Нужны два положительных или два отрицательных числа");
}

int a = ReadInt("Первое число: ");
int b = ReadInt("Второе число: ");

Console.WriteLine("1 — сумма, разность и среднее арифметическое");
Console.WriteLine("2 — среднее геометрическое");
Operation choice = (Operation)ReadInt("Выберите действие: ");

switch (choice)
{
    case Operation.Arithmetic:
        ShowArithmetic(a, b);
        break;
    case Operation.Geometric:
        ShowGeometric(a, b);
        break;
    default:
        Console.WriteLine("Нужно выбрать 1 или 2");
        break;
}

enum Operation
{
    Arithmetic = 1,
    Geometric = 2
}
