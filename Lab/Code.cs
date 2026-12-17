
using System;
using System.Collections.Generic;

class Program
{
    const int MIN_VALUE = -1000000;
    const int MAX_VALUE = 1000000;
    const int MIN_N = 1;
    const int MAX_N = 1000;

    static int ReadInt(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            int value;

            if (!int.TryParse(input, out value))
            {
                Console.WriteLine("ERROR_INTEGER: Необходимо ввести целое число.");
                continue;
            }

            if (value < min || value > max)
            {
                Console.WriteLine($"ERROR_RANGE: Допустимый диапазон от {min} до {max}.");
                continue;
            }

            return value;
        }
    }

    static void Main()
    {
        Console.WriteLine("ВАРИАНТ 3");
        Console.WriteLine("Поиск элементов массива, больших числа C.\n");

        int n = ReadInt("Введите количество элементов массива (1-1000): ", MIN_N, MAX_N);

        int[] array = new int[n];

        Console.WriteLine("\nЗаполните массив:");

        for (int i = 0; i < n; i++)
        {
            array[i] = ReadInt($"Введите элемент [{i}]: ", MIN_VALUE, MAX_VALUE);
        }

        int c = ReadInt("\nВведите число C: ", MIN_VALUE, MAX_VALUE);

        List<int> indexes = new List<int>();

        for (int i = 0; i < n; i++)
        {
            if (array[i] > c)
            {
                indexes.Add(i);
            }
        }

        Console.WriteLine("\nРЕЗУЛЬТАТ:");

        Console.WriteLine("Количество элементов, больших C: " + indexes.Count);

        Console.WriteLine("Индексы найденных элементов: " + string.Join(", ", indexes));

        Console.WriteLine("RESULT_COUNT=" + indexes.Count);
        Console.WriteLine("RESULT_INDICES=" + string.Join(",", indexes));

        if (indexes.Count == 0)
        {
            Console.WriteLine("В массиве нет элементов, больших C.");
        }
    }
}
