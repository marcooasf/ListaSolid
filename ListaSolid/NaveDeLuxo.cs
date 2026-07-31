using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class NaveDeLuxo : NaveEspacial, ITeletransportavel
    {
        public NaveDeLuxo(string nome, int combustivel) : base(nome, combustivel)
        {
        }
        public override string Decolar()
        {
            return "Decolando com estilo.";
        }

        public void Teletransportar(string destino)
        {
            Console.WriteLine($"Esta nave foi teletransportada para {destino}"); ;
        }
    }
}
