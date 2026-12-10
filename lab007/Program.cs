
using System;

class Program
{
    static void Main()
    {
        const int Capacity = 100;

        int[] numbers = new int[Capacity];
        string[] vins = new string[Capacity];
        string[] brands = new string[Capacity];
        int[] models = new int[Capacity];
        int[] years = new int[Capacity];
        int[] mileages = new int[Capacity];
        string[] colors = new string[Capacity];
        double[] prices = new double[Capacity];
        bool[] sold = new bool[Capacity];

        int count = 0;
        int nextIndex = 1;
        int choice = 0;

        while (choice != 5)
        {
            Console.WriteLine("1. Додати автомобіль");
            Console.WriteLine("2. Показати автомобілі");
            Console.WriteLine("3. Автоматичне заповнення");
            Console.WriteLine("4. Показати середню ціну");
            Console.WriteLine("5. Вихід");

            int.TryParse(Console.ReadLine(), out choice);

            if (choice == 1)
            {
                AddCar(numbers, vins, brands, models, years,
                    mileages, colors, prices, sold,
                    ref count, ref nextIndex);
            }
            else if (choice == 2)
            {
                ShowCars(numbers, vins, brands, models, years,
                    mileages, colors, prices, sold, count);
            }
            else if (choice == 3)
            {
                FillCars(numbers, vins, brands, models, years,
                    mileages, colors, prices, sold,
                    ref count, ref nextIndex);
            }
            else if (choice == 4)
            {
                double average = CalculateAveragePrice(prices, sold, count);

                if (count == 0)
                {
                    Console.WriteLine("Сховище порожнє!");
                }
                else
                {
                    Console.WriteLine("Середня ціна непроданих автомобілів: "
                                      + average.ToString("F2") + " грн");
                }
            }
            else if (choice != 5)
            {
                Console.WriteLine("Неправильний вибір!");
            }

            if (choice != 4)
            {
                Console.WriteLine("\nНатисніть клавішу...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void AddCar(int[] numbers, string[] vins,
        string[] brands, int[] models, int[] years,
        int[] mileages, string[] colors, double[] prices,
        bool[] sold, ref int count, ref int nextIndex)
    {
        if (count >= 100)
        {
            Console.WriteLine("Сховище заповнене!");
            return;
        }

        Console.Write("VIN: ");
        vins[count] = ReadText();

        Console.Write("Марка: ");
        brands[count] = ReadText();

        Console.Write("Код моделі: ");
        models[count] = ReadInt();

        Console.Write("Рік випуску: ");
        years[count] = ReadInt();

        Console.Write("Пробіг: ");
        mileages[count] = ReadInt();

        Console.Write("Колір: ");
        colors[count] = ReadText();

        Console.Write("Ціна: ");
        prices[count] = ReadDouble();

        Console.Write("Проданий? (так/ні): ");
        string answer = ReadText().ToLower();

        while (answer != "так" && answer != "ні")
        {
            Console.Write("Введіть так або ні: ");
            answer = ReadText().ToLower();
        }

        sold[count] = answer == "так";

        numbers[count] = nextIndex;
        Console.WriteLine("Номер автомобіля: " + nextIndex);

        nextIndex++;
        count++;

        Console.WriteLine("Автомобіль додано!");
    }

    static void ShowCars(int[] numbers, string[] vins,
        string[] brands, int[] models, int[] years,
        int[] mileages, string[] colors, double[] prices,
        bool[] sold, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє!");
            return;
        }

        Console.WriteLine("\nСПИСОК АВТОМОБІЛІВ");

        Console.WriteLine(
            "№".PadRight(5) +
            "VIN".PadRight(15) +
            "Марка".PadRight(12) +
            "Модель".PadRight(9) +
            "Рік".PadRight(7) +
            "Пробіг".PadRight(10) +
            "Колір".PadRight(12) +
            "Ціна".PadRight(14) +
            "Проданий");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(
                numbers[i].ToString().PadRight(5) +
                vins[i].PadRight(15) +
                brands[i].PadRight(12) +
                models[i].ToString().PadRight(9) +
                years[i].ToString().PadRight(7) +
                mileages[i].ToString().PadRight(10) +
                colors[i].PadRight(12) +
                prices[i].ToString("F2").PadRight(14) +
                (sold[i] ? "Так" : "Ні"));
        }

        Console.WriteLine("\nКількість автомобілів: " + count);
    }

    static string ReadText()
    {
        string value = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(value))
        {
            Console.Write("Поле не може бути порожнім. Повторіть: ");
            value = Console.ReadLine();
        }

        return value;
    }

    static int ReadInt()
    {
        int number;

        while (!int.TryParse(Console.ReadLine(), out number) || number < 0)
        {
            Console.Write("Помилка! Введіть додатне ціле число: ");
        }

        return number;
    }

    static double ReadDouble()
    {
        double number;

        while (!double.TryParse(Console.ReadLine(), out number) || number <= 0)
        {
            Console.Write("Помилка! Введіть ціну більше нуля: ");
        }

        return number;
    }
    static void FillCars(int[] numbers, string[] vins,
        string[] brands, int[] models, int[] years,
        int[] mileages, string[] colors, double[] prices,
        bool[] sold, ref int count, ref int nextIndex)
    {
        string[] newBrands = {
            "BMW", "Audi", "Mercedes", "Toyota",
            "Honda", "Volkswagen", "Ford"
        };

        for (int i = 0; i < 7; i++)
        {
            if (count >= 100)
            {
                Console.WriteLine("Сховище заповнене!");
                return;
            }

            numbers[count] = nextIndex;
            vins[count] = "VIN00000" + nextIndex;
            brands[count] = newBrands[i];
            models[count] = i + 1;
            years[count] = 2020 + i;
            mileages[count] = 10000 + i * 5000;
            colors[count] = "Чорний";
            prices[count] = 300000 + i * 50000;
            sold[count] = false;

            count++;
            nextIndex++;
        }

        Console.WriteLine("Додано 7 автомобілів!");
    }
    
    static double CalculateAveragePrice(double[] prices,
        bool[] sold, int count)
    {
        double sum = 0;
        int amount = 0;

        for (int i = 0; i < count; i++)
        {
            if (sold[i] == false)
            {
                sum += prices[i];
                amount++;
            }
        }

        if (amount == 0)
            return 0;

        return sum / amount;
    }

}
