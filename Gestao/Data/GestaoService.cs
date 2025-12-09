using Domain.Entities;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Gestao.Data
{
    public class GestaoService
    {
        private readonly MyMEDIADbContext _ctx;

        public GestaoService(MyMEDIADbContext ctx)
        {
            _ctx = ctx;
        }

        // Produtos
        public async Task<List<Produto>> GetProdutosAsync() =>
            await _ctx.Produtos.Include(p => p.Categoria).Include(p => p.Fornecedor).ToListAsync();

        public async Task<Produto?> GetProdutoAsync(int id) =>
            await _ctx.Produtos.FindAsync(id);

        public async Task UpdateProdutoAsync(Produto p)
        {
            _ctx.Produtos.Update(p);
            await _ctx.SaveChangesAsync();
        }

        public async Task AplicarPercentagemAsync(int id, decimal percentagem)
        {
            var p = await GetProdutoAsync(id);
            if (p == null) return;
            p.PrecoFinal = p.PrecoBase * (1 + percentagem / 100);
            await UpdateProdutoAsync(p);
        }

        // Encomendas
        public async Task<List<Encomenda>> GetEncomendasAsync() =>
            await _ctx.Encomendas
                      .Include(e => e.Cliente)
                      .Include(e => e.EncomendaProdutos)!
                      .ThenInclude(ep => ep.Produto)
                      .ToListAsync();

        public async Task UpdateEstadoEncomendaAsync(int id, string estado)
        {
            var e = await _ctx.Encomendas.FindAsync(id);
            if (e != null)
            {
                e.Estado = estado;
                await _ctx.SaveChangesAsync();
            }
        }

        // Utilizadores
        public async Task<List<Utilizador>> GetUtilizadoresAsync() =>
            await _ctx.Users.ToListAsync();

        public async Task ToggleAtivoAsync(string id)
        {
            var u = await _ctx.Users.FindAsync(id);
            if (u != null)
            {
                u.Ativo = !u.Ativo;
                await _ctx.SaveChangesAsync();
            }
        }
    }
}
