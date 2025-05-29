using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pokemon.Models
{
    public class Pokemon
    {
        public string Nome { get; set; }
        public double Peso { get; set; }
        public double Altura { get; set; }
        public List<Tipo> Tipos { get; set; } = new List<Tipo>();
        public List<Ataque> Ataques { get; set; } = new List<Ataque>();

        public void AprenderAtaque(string ataque)
        {
            Ataques.Add(new Ataque() { Nome = ataque });
        }

        public void Apresentar()
        {
            Console.WriteLine($"Olá! Eu sou o {Nome}");
            Console.WriteLine($"Peso: {Peso} Kg");
            Console.WriteLine($"Altura: {Altura} m");

            Console.WriteLine($"Tipos: ");
            foreach (var tipo in Tipos)
            {
                Console.WriteLine($"- {tipo.Nome}");
            }

            Console.WriteLine($"Ataques: ");
            foreach (var ataque in Ataques)
            {
                Console.WriteLine($"- {ataque.Nome}");
            }
        }
    }
}
