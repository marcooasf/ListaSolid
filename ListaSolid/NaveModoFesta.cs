using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    internal class NaveModoFesta : NaveDeLuxo
    {
        public override string Abastecer(int Litros)
        {
            base.Abastecer(100);
        }
    }
}
