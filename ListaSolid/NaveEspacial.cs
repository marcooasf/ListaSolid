using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSolid
{
    public abstract class NaveEspacial
    {
        public string Nome { get;  private set; }
        private int Combustivel { get; set; }

        protected NaveEspacial(string nome, int combustivel)
        {
            if (string.IsNullOrEmpty(nome))
                throw new ArgumentException("Nome inválido, tente novamente.");
            this.Nome = nome;
            this.Combustivel = combustivel;
        }

        public void Abastecer(int litros)
        {
            if (litros <= 0 || litros > 100)
            {
                throw new ArgumentException("Quantidade de combustível inválida.");
            }
            else if (litros <= 100)
            {
                this.Combustivel = Math.Min(this.Combustivel + litros, 100);
                Console.WriteLine($"Quantidade de combustível da nave depois do abastecimento: {this.Combustivel}L");
            }
            
        }

        public int NivelCombustivel()
        {
            return this.Combustivel;
        }

        public abstract string Decolar();
    }
}
