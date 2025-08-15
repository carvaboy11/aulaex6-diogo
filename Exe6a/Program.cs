using System;
using System.Linq;

public class Ordenador
{
    public static int[] GerarValoresAleatorios()
    {
        var random = new Random();
        return Enumerable.Range(0, 1000)
                         .Select(i => random.Next(1, 10001))
                         .ToArray();
    }

    public static void BubbleSort(int[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                }
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        int[] vetor = Ordenador.GerarValoresAleatorios();

        Console.WriteLine("Valores originais (primeiros 20):");
        Console.WriteLine(string.Join(", ", vetor.Take(20)));

        Ordenador.BubbleSort(vetor);

        Console.WriteLine("\n---");

        Console.WriteLine("\nValores ordenados (primeiros 20):");
        Console.WriteLine(string.Join(", ", vetor.Take(20)));

        Console.WriteLine("\nValores ordenados (últimos 20):");
        Console.WriteLine(string.Join(", ", vetor.Skip(980)));
    }
}