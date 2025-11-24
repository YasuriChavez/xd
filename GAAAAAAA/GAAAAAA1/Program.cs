using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAAAAAA1
{
    class Program
    {
        static void Main(string[] args)
        {
            string palabra;
            char[] arreglo;
            Console.WriteLine("Ingrese una palabra: ");
            palabra = Console.ReadLine();
            //Convertir la palabra string a aun arreglo char
            arreglo = palabra.ToCharArray();
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.Write("[" + arreglo[i] + "]" + " ");


            }
    }
}
