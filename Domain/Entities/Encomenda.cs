using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Encomenda
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "Pendente"; // Pendente, Paga, Expedida, Cancelada
        public decimal Total { get; set; }

        public string ClienteId { get; set; } = string.Empty;
        public Cliente Cliente { get; set; } = null!;

        public List<EncomendaProduto> EncomendaProdutos { get; set; } = new();
    }
}
