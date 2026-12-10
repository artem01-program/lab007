
using System;

class Program
{
    
    static void FindMax(double[] values, int count,
        out double max, out int index)
    {
        max = values[0];
        index = 0;

        for (int i = 1; i < count; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
                index = i;
            }
        }
    }

    static void ChangeNumber(int number)
    {
        number = 100;
    }

    static void ChangeArrayElement(double[] values)
    {
        values[0] = 999999;
    }

    static void Main()
    {
        double[] prices = new double[100];
        int count = 0;
        int choice = 0;

        while (choice != 5)
        {
            Console.WriteLine("1. Додати ціну автомобіля");
            Console.WriteLine("2. Показати ціни");
            Console.WriteLine("3. Знайти найдорожчий автомобіль");
            Console.WriteLine("4. Перевірка параметрів");
            Console.WriteLine("5. Вихід");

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
            else if (choice == 3)
            {
                if (count > 0)
                {
                    FindMax(prices, count, out double max, out int index);

                    Console.WriteLine("Найбільша ціна: " + max);
                    Console.WriteLine("Номер автомобіля: " + index);
                }
                else
                {
                    Console.WriteLine("Масив порожній!");
                }
            }
            else if (choice == 4)
            {
                int number = 10;

                ChangeNumber(number);
                Console.WriteLine("Число після методу: " + number);

                if (count > 0)
                {
                    double oldPrice = prices[0];

                    ChangeArrayElement(prices);

                    Console.WriteLine("Ціна після зміни: " + prices[0]);

                    prices[0] = oldPrice;
                }
                else
                {
                    Console.WriteLine("Масив порожній!");
                }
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
