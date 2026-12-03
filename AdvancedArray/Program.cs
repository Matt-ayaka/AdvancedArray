using System;

namespace AdvancedArray
{
        class Program
    {
        static void Main(string[] args)
        {
            int[,] grid = { { 4, 8, 2 }, { 7, 1, 9 } };

            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    Console.Write(grid[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}