namespace HomeWorkSharp01;
using System;
using System.Linq;

//Задание1


//Демонстрация работы
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Задание 1");
        int[] arr1 = { 1, 0, 2, 3, 0, 4, 0, 5 };
        Console.WriteLine("Исходный: " + string.Join(" ", arr1));
        ArrayCompressor.Compress(ref arr1);
        Console.WriteLine("Результат: " + string.Join(" ", arr1) + "\n");

        Console.WriteLine("Задание 2");
        int[] arr2 = { 3, -1, 0, -5, 2, -8, 7, 0, -2 };
        Console.WriteLine("Исходный: " + string.Join(" ", arr2));
        ArrayRearranger.Rearrange(arr2);
        Console.WriteLine("Результат: " + string.Join(" ", arr2) + "\n");

        Console.WriteLine("Задание 3");
        int[] arr3 = { 5, 2, 5, 8, 5, 3, 2, 5, 1 };
        Console.WriteLine("Массив: " + string.Join(" ", arr3));
        Console.Write("Введите число: ");
        if (int.TryParse(Console.ReadLine(), out int target))
        {
            int count = OccurrenceCounter.Count(arr3, target);
            Console.WriteLine($"Число {target} встречается {count} раз\n");
        }
        else
        {
            Console.WriteLine("Ошибка ввода\n");
        }

        Console.WriteLine("Задание 4 ");
        int[,] matrix = {
            { 1, 2, 3, 4 },
            { 5, 6, 7, 8 },
            { 9, 10, 11, 12 }
        };
        Console.WriteLine("Исходная матрица:");
        MatrixColumnSwapper.Print(matrix);
        Console.Write("Введите номера двух столбцов через пробел (от 0 до {0}): ", matrix.GetLength(1) - 1);
        string[] inputs = Console.ReadLine().Split();
        if (inputs.Length == 2 &&
            int.TryParse(inputs[0], out int col1) &&
            int.TryParse(inputs[1], out int col2) &&
            col1 >= 0 && col1 < matrix.GetLength(1) &&
            col2 >= 0 && col2 < matrix.GetLength(1))
        {
            MatrixColumnSwapper.SwapColumns(matrix, col1, col2);
            Console.WriteLine("Матрица после обмена:");
            MatrixColumnSwapper.Print(matrix);
        }
        else
        {
            Console.WriteLine("Некорректные номера столбцов");
        }
    }
}
