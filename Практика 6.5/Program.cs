using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество строк от 1-10: ");
        int rows = int.Parse(Console.ReadLine());

        int[][] array = new int[rows][];
        for (int i = 0; i < rows; i++)
        {
            array[i] = new int[i + 1];

            for (int j = 0; j <= i; j++)
            {
                array[i][j] = (i + 1) * (j + 1);
            }
        }
        Console.WriteLine("Массив:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                Console.Write(array[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}