
using System;

class Program
{
    static void Main()
    {
        double[] prices = new double[100];
        int count = 0;
        int choice = 0;

        while (choice != 3)
        {
            Console.WriteLine("===== АВТОСАЛОН =====");
            Console.WriteLine("1. Додати ціну автомобіля");
            Console.WriteLine("2. Показати ціни");
            Console.WriteLine("3. Вихід");
            Console.Write("Ваш вибір: ");

            int.TryParse(Console.ReadLine(), out choice);

            if (choice == 1)
            {
                if (count < 100)
                {
                    Console.Write("Введіть ціну автомобіля: ");
                    double price;

                    if (double.TryParse(Console.ReadLine(), out price))
                    {
                        AddValue(prices, ref count, price);
                        Console.WriteLine("Ціну додано!");
                    }
                    else
                    {
                        Console.WriteLine("Помилка введення!");
                    }
                }
                else
                {
                    Console.WriteLine("Масив заповнений!");
                }
            }
            else if (choice == 2)
            {
                ShowValues(prices, count);
            }
            else if (choice != 3)
            {
                Console.WriteLine("Неправильний вибір!");
            }

            if (choice != 3)
            {
                Console.WriteLine("\nНатисніть клавішу...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void AddValue(double[] values, ref int count, double value)
    {
        if (count < values.Length)
        {
            values[count] = value;
            count++;
        }
    }

    static void ShowValues(double[] values, int count)
    {
        Console.WriteLine("\nЦіни автомобілів:");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i}. {values[i]} грн");
        }
    }
}
