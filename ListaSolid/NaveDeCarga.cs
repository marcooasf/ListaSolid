using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class NaveDeCarga : NaveEspacial
    {
        public NaveDeCarga(string nome, int combustivel) : base(nome, combustivel)
        {

        }

        public override string Decolar()
        {
            return "Decolando devagar, essa nave é mais pesada que um bitrem.";
        }
    }
}
