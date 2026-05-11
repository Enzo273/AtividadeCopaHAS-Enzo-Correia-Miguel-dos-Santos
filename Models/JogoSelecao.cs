using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CopaHAS.Models.Enuns
{
    public class JogoSelecao
    {
        public int JogoId { get; set; }

        public int SelecaoId { get; set; }

        public int Gols { get; set; }

        public int GolsProrrogação { get; set; }

        public int GolsDecisaoPenaltis { get; set; }

        public Jogo JogoIdNavegacao { get; set; }

        public Selecao SelecaoIdNavegacao { get; set; }
    }
}