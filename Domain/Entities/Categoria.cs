using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int? CategoriaPaiId { get; set; }
        public Categoria? CategoriaPai { get; set; }
        public List<Categoria> SubCategorias { get; set; } = new();
        public List<Produto> Produtos { get; set; } = new();
    }
}
