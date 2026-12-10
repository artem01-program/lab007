
using System;

class Program
{
    static void Main()
    {
        int choice = 0;

        while (choice != 4)
        {
            Console.WriteLine("=== АВТОСАЛОН ===");
            Console.WriteLine("1. Довідка");
            Console.WriteLine("2. Табулювання");
            Console.WriteLine("3. Таблиця продажів");
            Console.WriteLine("4. Вихід");
            Console.Write("Ваш вибір: ");

            int.TryParse(Console.ReadLine(), out choice);

            if (choice == 1)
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
            else if (choice == 2)
            {
                Console.Write("Введіть ціну автомобіля: ");
                double price;

                if (double.TryParse(Console.ReadLine(), out price))
                {
                    for (double i = 0; i <= 3.5; i += 0.5)
                    {
                        Console.WriteLine(i + " років - " +
                            (price - price * 0.1 * i));
                    }
                }
                else
                    Console.WriteLine("Помилка!");
            }
            else if (choice == 3)
            {
                Console.Write("Кількість рядків: ");
                int rows;

                if (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0)
                {
                    Console.WriteLine("Помилка!");
                    Console.WriteLine("Натисніть клавішу...");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                Console.Write("Кількість стовпців: ");
                int cols;

                if (!int.TryParse(Console.ReadLine(), out cols) || cols <= 0)
                {
                    Console.WriteLine("Помилка!");
                    Console.WriteLine("Натисніть клавішу...");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                int[,] a = new int[rows, cols];

                int total = 0;

                for (int i = 0; i < rows; i++)
                {
                    int sum = 0;

                    for (int j = 0; j < cols; j++)
                    {
                        Console.Write("Введіть кількість продажів: ");
                        int.TryParse(Console.ReadLine(), out a[i, j]);

                        sum += a[i, j];
                        total += a[i, j];
                    }

                    Console.WriteLine("Сума рядка: " + sum);
                }

                Console.WriteLine("Загальний підсумок: " + total);
            }
            else if (choice != 4)
            {
                Console.WriteLine("Неправильний вибір!");
            }

            if (choice != 4)
            {
                Console.WriteLine("Натисніть будь-яку клавішу..");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
