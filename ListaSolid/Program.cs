using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parte2();

            //1 - 
        }

        static void Parte2()
        {
            List<NaveEspacial> naves = new List<NaveEspacial>();
            naves.Add(new NaveDeCarga("Nave 1", 100));
            naves.Add(new NaveDeCombate("Nave 2", 95));
            naves.Add(new NaveDeLuxo("Nave 3", 50));
            naves.Add(new NaveExploradora("Nave 4", 80));

            foreach (var nave in naves)
            {
                Console.WriteLine(nave.Decolar());
            }
        }
    }
}
