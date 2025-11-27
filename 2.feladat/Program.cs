using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int atlag = 0;
            int legmagasabb = 0;
            int legkissebb = 0;
            int[] homersekletek = { 12, 8, -1, 5, 14, 7, 2 };
            Console.WriteLine($"{homersekletek}");

            foreach (var elem in homersekletek)
            { 
                if elem > homersekletek.Min()
                {
                    Console.WriteLine();

                }
            }










            Console.ReadKey();
        }
    }
}
