using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class NaveExploradora : NaveEspacial, ITeletransportavel
    {
        public NaveExploradora(string nome, int combustivel) : base(nome, combustivel)
        {
        }
        public override string Decolar()
        {
            return "Decolagem suave, estamos prontos para explorar o desconhecido!";
        }
        public void Teletransportar(string destino)
        {
            Console.WriteLine($"Teletransportando para {destino}...");
        }
    }
}
