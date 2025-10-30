using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PropostaDTO
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public bool Aprovada { get; set; }
        public decimal? LimiteCredito { get; set; }
        public int? CartoesPermitidos { get; set; }
        public int ScoreCredito { get; set; }        
        public DateTime DataCriacao { get; set; } = DateTime.Now;

    }
}
