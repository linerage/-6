using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество строк от 1-10: ");
        int rows = int.Parse(Console.ReadLine());

        int[][] array = new int[rows][];
        int minValue = int.MaxValue;
        int minRow = 0, minCol = 0;

        for (int i = 0; i < rows; i++)
        {
            Console.Write($"Введите количество элементов в строке {i}: ");
            int cols = int.Parse(Console.ReadLine());
            array[i] = new int[cols];

            for (int j = 0; j < cols; j++)
            {
                Console.Write($"Введите элемент [{i},{j}]: ");
                array[i][j] = int.Parse(Console.ReadLine());

                if (array[i][j] < minValue)
                {
                    minValue = array[i][j];
                    minRow = i;
                    minCol = j;
                }
            }
        }
        Console.WriteLine("Массив:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < array[i].Length; j++)
            {
                Console.Write(array[i][j] + " ");
            }
            Console.WriteLine();
        }

        Console.WriteLine($"Минимальный элемент: {minValue}; строка {minRow}; столбец {minCol}.");
    }
}