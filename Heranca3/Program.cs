using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Erança2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InstrumentoMusical instrumentomusical = new InstrumentoMusical() {Som = "Esta produsindo Som"};
            instrumentomusical.Tocar();
            Violao violao = new Violao() { Nome1 = "Violão", Cordas = "Dedilhando" };
            violao.Dedilhar();
            Piano piano = new Piano() {Nome2 = "Piano", Tecla = "Precionando as tecla" };
            piano.PrecionarTecla();

        }
        public class InstrumentoMusical
        {
            public string Som; 
            public void Tocar()
            {
                Console.WriteLine("O instrumento está sendo tocado\n");
            }
        }
        public class Violao : InstrumentoMusical
        {
            public string Nome1;
            public string Cordas;

            public void Dedilhar()
            {
                Console.WriteLine($"O {Nome1} está tocando{Som}");
                Console.WriteLine($"O {Nome1} está {Cordas}\n");
            }
        }
        public class Piano : InstrumentoMusical
        {
            public string Tecla;
            public string Nome2;

            public void PrecionarTecla()
            {
                Console.WriteLine($"O {Nome2} está tocando as teclas{Som}");
                Console.WriteLine($"O Piano esta {Tecla}");
            }
        }
    }
}
