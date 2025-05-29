using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pokemon.Models
{
    public class Ataque
    {
        public string Nome { get; set; }
        public Tipo Tipo { get; set; }
        public string Poder { get; set; }
        public int Precisao { get; set; }
        public int Prioridade { get; set; }
        public string Categoria { get; set; }

        public void VerificarSeAtaqueEspecial() { }

        public void VerificarSeAtaqueFisico() { }

        public void VerificarSeAtaqueDeStatus() { }
    }
}
