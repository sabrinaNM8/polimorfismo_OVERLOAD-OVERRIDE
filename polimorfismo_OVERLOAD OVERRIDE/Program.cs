using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo_OVERLOAD_OVERRIDE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador pc = new Computador();
            pc.Ligarpc();

        }
        public class Processador
        {
            public void Ligar()
            {
                Console.WriteLine($" -Processador iniciado- ");
            }
        }
        public class Computador
        {
            private Processador prd;

            public Computador()
            {
                this.prd = new Processador();
            }


            public void Ligarpc()
            {
                prd.Ligar();
            }
        }
    }
}
