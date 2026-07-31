using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class PainelDeControle
    {
        public void ControleStatus(NaveEspacial nave)
        {
            Console.WriteLine($"Nome da nave: {nave.Nome}");
            Console.WriteLine($"Combustível restante: {nave.NivelCombustivel()}");
        }
    }
}
