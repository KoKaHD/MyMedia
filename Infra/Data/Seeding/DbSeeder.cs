using Domain.Entities;
using Infra.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Domain.Entities;
using Infrastructure.Data;
namespace Infrastructure.Data.Seeding
{
    public static class DbSeeder
    {
        public static async Task Seed(MyMEDIADbContext context, UserManager<Utilizador> userManager)
        {
            if (!context.Categorias.Any())
            {
                var cat1 = new Categoria { Nome = "Música" };
                var cat2 = new Categoria { Nome = "Cinema" };
                var cat3 = new Categoria { Nome = "Acessórios" };

                context.Categorias.AddRange(cat1, cat2, cat3);
                await context.SaveChangesAsync();
            }

            if (!userManager.Users.Any())
            {
                var admin = new Utilizador
                {
                    UserName = "admin@loja.pt",
                    Email = "admin@loja.pt",
                    NomeCompleto = "Administrador Geral",
                    Ativo = true
                };

                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Administrador");
            }
        }
    }
}
