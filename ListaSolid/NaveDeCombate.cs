using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class NaveDeCombate : NaveEspacial
    {
        public NaveDeCombate(string nome, int combustivel) : base(nome, combustivel)
        {
        }
        public override string Decolar()
        {
            return "Decolagem rápida, segure firme!";
        }
    }
}
