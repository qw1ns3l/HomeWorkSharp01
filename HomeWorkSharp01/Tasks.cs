using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkSharp01;
internal class ArrayCompressor
{
    public static void Compress(ref int[] array)
    {
        int writePos = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] != 0)
                array[writePos++] = array[i];
        }
        while (writePos < array.Length)
            array[writePos++] = -1;
    }
}

//Задание 2
public static class ArrayRearranger
{
    public static void Rearrange(int[] array)
    {
        var negatives = array.Where(x => x < 0).ToArray();
        var nonNegatives = array.Where(x => x >= 0).ToArray();
        Array.Copy(negatives, 0, array, 0, negatives.Length);
        Array.Copy(nonNegatives, 0, array, negatives.Length, nonNegatives.Length);
    }
}

//Задание 3

public static class OccurrenceCounter
{
    public static int Count(int[] array, int value)
    {
        int count = 0;
        foreach (int item in array)
            if (item == value) count++;
        return count;
    }
}


//Задание 4

public static class MatrixColumnSwapper
{
    public static void SwapColumns(int[,] matrix, int colA, int colB)
    {
        int rows = matrix.GetLength(0);
        for (int i = 0; i < rows; i++)
        {
            int temp = matrix[i, colA];
            matrix[i, colA] = matrix[i, colB];
            matrix[i, colB] = temp;
        }
    }

    public static void Print(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
                Console.Write(matrix[i, j] + "\t");
            Console.WriteLine();
        }
    }
}
