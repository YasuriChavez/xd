using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAAAAA3
{
    class Program
    {
        static void Main(string[] args)
        {
            string frase;
            char[] arreglo;
            int cantA = 0, contE = 0, contI = 0, contO = 0, contU = 0;
            Console.WriteLine("Ingrese una frase: ");
            frase = Console.ReadLine().ToLower();
            arreglo = frase.ToCharArray();
            //RECORRER CON SWTICH (H-o-l-a)
            for (int i = 0; i < arreglo.Length; i++)
            {
                switch (arreglo[i])
                {//l
                    case 'a': cantA++; break;
                    case 'e': contE++; break;
                    case 'i': contI++; break;
                    case 'o': contO++; break;//1
                    case 'u': contU++; break;
                }
            }
            Console.WriteLine("\nLa cantidad de vocales: ");
            Console.WriteLine("Vocal a = " + cantA +
                              "\nVocal e = " + contE +
                              "\nVocal i = " + contI +
                              "\nVocal o = " + contO +
                              "\nVocal u = " + contU);
            Console.ReadLine();
                    

        }
    }
}
