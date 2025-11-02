using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество строк 1-10: ");
        int rows = int.Parse(Console.ReadLine());

        Console.Write("Введите количество столбцов 1-10: ");
        int cols = int.Parse(Console.ReadLine());

        if (rows < 1 || rows > 10 || cols < 1 || cols > 10)
        {
            Console.WriteLine("Размеры должны быть от 1 до 10");
            return;
        }
        int[,] array = new int[rows, cols];
        int evenCount = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"Введите элемент [{i},{j}]: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out array[i, j]))
                {
                    Console.WriteLine("Некорректный ввод");
                    array[i, j] = 0;
                }
                if (array[i, j] % 2 == 0)
                    evenCount++;
            }
        }
        Console.WriteLine("Массив:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(array[i, j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Четных элементов: {evenCount}");
    }
}