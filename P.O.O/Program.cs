using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P.O.O
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa casa = new Casa();
            casa.Abrircasa();

        }
        public class Porta
        {
            public void Abrir()
            {
                Console.WriteLine($" -A porta foi aberta- ");
            }
        }
        public class Casa
        {
            private Porta porta;

            public Casa()
            {
                this.porta = new Porta();
            }


            public void Abrircasa()
            {
                porta.Abrir();
            }
        }

    }
}
