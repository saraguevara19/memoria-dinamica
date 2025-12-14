using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace memoria_dinamica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿Cuántos números quieres guardar? ");
            int n = int.Parse(Console.ReadLine());  

            int[] arr = new int[n];               

            // Leer los números que tú pongas
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Número {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            // Mostrar lo que se guardó
            Console.Write("Números guardados: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Pulsa una tecla para salir...");
            Console.ReadKey();
        }
    }
}
