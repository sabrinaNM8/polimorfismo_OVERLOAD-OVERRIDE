using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P.O.O._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operacoes opc = new Operacoes();
            opc.Multiplicar(2, 4);
            opc.Multiplicar(2, 4, 6);
            opc.Multiplicar(2, 4, 6, 8);
        }
        public class Operacoes
        {
            public void Multiplicar(int a, int b)
            {
                Console.WriteLine($" -{a * b}- ");
            }
            public void Multiplicar(int a, int b, int c)
            {
                Console.WriteLine($" -{a * b * c}- ");
            }
            public void Multiplicar(int a, int b, int c, int d)
            {
                Console.WriteLine($" -{a * b * c * d}- ");
            }
        }
    }
}
