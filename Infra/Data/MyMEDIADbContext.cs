

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infra.Data
{
    public class MyMEDIADbContext : IdentityDbContext<Utilizador>
    {
        public MyMEDIADbContext(DbContextOptions<MyMEDIADbContext> options)
            : base(options) { }

        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Encomenda> Encomendas => Set<Encomenda>();
        public DbSet<EncomendaProduto> EncomendaProdutos => Set<EncomendaProduto>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<EncomendaProduto>()
                .HasKey(ep => new { ep.EncomendaId, ep.ProdutoId });

            builder.Entity<Produto>()
                .HasOne(p => p.Fornecedor)
                .WithMany(f => f.Produtos)
                .HasForeignKey(p => p.FornecedorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Encomenda>()
                .HasOne(e => e.Cliente)
                .WithMany(c => c.Encomendas)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
