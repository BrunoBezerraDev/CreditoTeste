using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model
{
    public class ClienteDTO
    {
        public Guid Id { get; set; } 
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }       
        public int ScoreCredito { get; set; }       
       
        public decimal Renda { get; set; }
        public DateTime DataNascimento { get; set; }
    }
}
