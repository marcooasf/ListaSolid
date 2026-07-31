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
            /*1 - Isso viola o LSP porque a NaveModoFesta muda o comportamento esperado do metodo Abastecer() estabelecido na classe NaveEspacial e herdado de NaveDeLuxo.
             Quando o código solicitar nave.Abastecer(30) ele estaria esperando +30 litros, mas terá seu resultado alterado silenciosamente diferente do esperado enchendo o tanque completamente.
             O método Abastecer não é o local adequado para determinar o tanque sempre cheio,
             esse parametro deveria ser estabelecido direto no construtor ou com um novo método EncherParaFesta(), por exemplo.*/
            
            Parte2();
            
            Desafio2();
        }

        static void Parte2()
        {
            List<NaveEspacial> naves = new List<NaveEspacial>();
            naves.Add(new NaveDeCarga("Nave de carga 1", 100));
            naves.Add(new NaveDeCombate("Nave de combate 1", 95));
            naves.Add(new NaveDeLuxo("Nave de luxo 1", 50));
            naves.Add(new NaveExploradora("Nave exploradora 1", 80));

            foreach (var nave in naves)
            {
                Console.WriteLine(nave.Decolar());
            }
        }

        static void Desafio2()
        {
            var centralDocas = new CentralDocas();

            NaveEspacial naveCarga = new NaveDeCarga("Zepelim Estelar", 90);
            NaveEspacial naveCombate = new NaveDeCombate("X-Wing", 100);
            
            centralDocas.AutorizarDecolagem(naveCarga);
            centralDocas.AutorizarDecolagem(naveCombate);
            
        }
    }
}
