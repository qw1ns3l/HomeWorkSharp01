using System;
namespace HomeWorkSharp01;
class Program
{
    static void Main()
    {
        Tusk1();
        Tusk2();
        Tusk3();
        Tusk4();
    }

    // Задание 1
    static void Tusk1()
    {
        Console.WriteLine("Задание 1");

        int[] arr = { 1, 0, 5, 0, 3 };
        int index = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] != 0)
            {
                arr[index] = arr[i];
                index = index + 1;
            }
        }

        for (int i = index; i < arr.Length; i++)
        {
            arr[i] = -1;
        }

        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }

        Console.WriteLine("\n");
    }

    // Задание 2
    static void Tusk2()
    {
        Console.WriteLine("Задание 2");

        int[] arr = { 3, -1, 0, -5, 8 };
        int[] result = new int[arr.Length];
        int index = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < 0)
            {
                result[index] = arr[i];
                index = index + 1;
            }
        }

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] >= 0)
            {
                result[index] = arr[i];
                index = index + 1;
            }
        }

        for (int i = 0; i < result.Length; i++)
        {
            Console.Write(result[i] + " ");
        }

        Console.WriteLine("\n");
    }

    // Задание 3
    static void Tusk3()
    {
        Console.WriteLine("Задание 3");

        int[] arr = { 1, 2, 2, 3, 2 };


        Console.WriteLine("Массив: { 1, 2, 2, 3, 2 }");
        Console.Write("Введите число: ");
        int num = int.Parse(Console.ReadLine());

        int count = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == num)
            {
                count = count + 1;
            }
        }

        Console.WriteLine("Количество: " + count);
        Console.WriteLine();
    }

    // Задание 4
    static void Tusk4()
    {
        Console.WriteLine("Задание 4");

        int[,] matrix =
        {
            {1, 2, 3},
            {4, 5, 6}
        };

        int col1 = 0;
        int col2 = 2;

        for (int i = 0; i < 2; i++)
        {
            int temp = matrix[i, col1];
            matrix[i, col1] = matrix[i, col2];
            matrix[i, col2] = temp;
        }

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}