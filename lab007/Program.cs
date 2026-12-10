using System;

class Program
{
    
    static double CalculatePrice(double price, double years)
    {
        return price - price * 0.1 * years;
    }

    static void RunTabulation()
    {
        double start = ReadDouble("Початок: ", 0, 50);
        double end = ReadDouble("Кінець: ", start, 50);
        double step = ReadDouble("Крок: ", 0.1, 50);

        Tabulation(start, end, step);
    }

    static void Tabulation(double start, double end, double step)
    {
        Console.WriteLine("\nРоки       Вартість");

        for (double i = start; i <= end; i += step)
        {
            double price = CalculatePrice(500000, i);

            if (price < 0)
                price = 0;

            Console.WriteLine($"{i,-10:F1} {price:F2} грн");
        }
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        double number;

        while (true)
        {
            Console.Write(prompt);

            if (double.TryParse(Console.ReadLine(), out number)
                && number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine("Помилка! Спробуйте ще раз.");
        }
    }

    static void Main()
    {
        int choice = 0;

        while (choice != 4)
        {
            choice = ShowMenu();

            switch (choice)
            {
                case 1:
                    ShowAbout();
                    Pause();
                    break;

                case 2:
                    RunTabulation();
                    Pause();
                    break;

                case 3:
                    Console.WriteLine("Таблиця продажів буде додана.");
                    Pause();
                    break;

                case 4:
                    Console.WriteLine("Вихід з програми.");
                    break;

                default:
                    Console.WriteLine("Неправильний вибір!");
                    Pause();
                    break;
            }
        }
    }

    static int ShowMenu()
    {
        Console.WriteLine("===== АВТОСАЛОН =====");
        Console.WriteLine("1. Довідка");
        Console.WriteLine("2. Табулювання");
        Console.WriteLine("3. Таблиця продажів");
        Console.WriteLine("4. Вихід");
        Console.Write("Ваш вибір: ");

        int choice;

        if (int.TryParse(Console.ReadLine(), out choice))
            return choice;

        return 0;
    }

    static void Pause()
    {
        Console.WriteLine("\nНатисніть будь-яку клавішу...");
        Console.ReadKey();
        Console.Clear();
    }

    static void ShowAbout()
    {
        Console.WriteLine("Тема: Автосалон");
        Console.WriteLine("Сутність: Автомобіль");
        Console.WriteLine("string VIN");
        Console.WriteLine("string марка");
        Console.WriteLine("int код моделі");
        Console.WriteLine("int рік випуску");
        Console.WriteLine("int пробіг");
        Console.WriteLine("string колір");
        Console.WriteLine("double ціна");
        Console.WriteLine("bool чи проданий");
    }
}