using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAAAAA2
{
    class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            char[] arreglo;
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            arreglo = nombre.ToCharArray();
            Console.Write("Bienvenidos: ");
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.Write(arreglo[i]);
            }
            Console.ReadKey();
        }
    }
}
