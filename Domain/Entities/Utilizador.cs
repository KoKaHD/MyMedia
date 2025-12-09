using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
namespace Domain.Entities
{
    public class Utilizador : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public DateTime DataRegisto { get; set; } = DateTime.UtcNow;
        public bool Ativo { get; set; } = false;
        public string? Morada { get; set; }
        public string? CodigoPostal { get; set; }
        public string? Localidade { get; set; }
    }
}
