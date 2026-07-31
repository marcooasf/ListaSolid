using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    public abstract class NaveEspacial
    {
        public string Nome { get; set; }
        public int Combustivel { get; private set; }

        protected NaveEspacial(string nome, int combustivel)
        {
            if (this.Nome != null)
                throw new ArgumentException("Nome inválido, tente novamente.");
            this.Nome = nome;
            this.Combustivel = combustivel;
        }

        public void Abastecer(int litros)
        {
            if (litros <= 0 || litros > 100)
            {
                throw new ArgumentException("Quantidade de combutivel inválida.");
            }
            else if (litros < 100)
            {
                this.Combustivel += litros;
                Console.WriteLine($"Quantidade de combustível da nave depois do abastecimento: {this.Combustivel}L");
            }
            
        }

        public void NivelCombustivel()
        {
            Console.WriteLine($"Quantidade de combustível da nave: {this.Combustivel}L");
        }

        public abstract string Decolar();
    }
}
