using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Fornecedor : Utilizador
    {
        public string NomeEmpresa { get; set; } = string.Empty;
        public string NIF { get; set; } = string.Empty;
        public List<Produto> Produtos { get; set; } = new();
    }
}
