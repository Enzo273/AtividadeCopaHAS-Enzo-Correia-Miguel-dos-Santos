using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CopaHAS.Models.Enuns;

namespace CopaHAS.Models
{
    public class Jogo
    {
        public int Id { get; set; }

        public DateTime DataHora { get; set; }

        public int EstadioId { get; set; }

        public List<JogoSelecao> JogoSelecaos { get; set; } =
            new List<JogoSelecao>();
    }
}