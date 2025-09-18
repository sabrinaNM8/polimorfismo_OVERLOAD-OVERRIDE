using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo_OVERLOAD_OVERRIDE._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor prof = new Professor();
            prof.Trabalhar();

            Engenheiro eng = new Engenheiro();
            eng.Trabalhar();
        }
        public class Funcionario
        {
            public virtual void Trabalhar()
            {
                Console.WriteLine($" -Os funcioanrios estão trabalhando- ");
            }
        }
        public class Professor : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine(" -O professor está em aula!- ");
            }
        }
        public class Engenheiro : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine(" -O engenheiro está trabalhando em um projeto!- ");
            }
        }
    }
}
