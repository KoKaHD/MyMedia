using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Cliente : Utilizador
    {
        public string NIF { get; set; } = string.Empty;
        public List<Encomenda> Encomendas { get; set; } = new();
    }
}
