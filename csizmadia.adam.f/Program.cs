using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csizmadia.adam.f
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = new int[10];
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(-50, 51);
            }
            foreach (var elem in szamok)
            {
                Console.Write($"{elem}, ");
            }
            double pozitiv = elem / 2 == 0
               
            
            
        }
    }
}
