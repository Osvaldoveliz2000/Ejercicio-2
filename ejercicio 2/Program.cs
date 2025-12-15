using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el tamaño del arreglo: ");
        int tamaño = int.Parse(Console.ReadLine());

        int[] arreglo = new int[tamaño];

        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.Write("Ingrese el valor en la posición " + i + ": ");
            arreglo[i] = int.Parse(Console.ReadLine());
        }

        int sumaIterativa = SumaIterativa(arreglo);
        int sumaRecursiva = SumaRecursiva(arreglo, arreglo.Length - 1);

        Console.WriteLine("Suma iterativa: " + sumaIterativa);
        Console.WriteLine("Suma recursiva: " + sumaRecursiva);

        Console.ReadKey();
    }

    static int SumaIterativa(int[] arreglo)
    {
        int suma = 0;

        for (int i = 0; i < arreglo.Length; i++)
        {
            suma += arreglo[i];
        }

        return suma;
    }

    static int SumaRecursiva(int[] arreglo, int indice)
    {
        if (indice < 0)
            return 0;

        return arreglo[indice] + SumaRecursiva(arreglo, indice - 1);
    }
}
