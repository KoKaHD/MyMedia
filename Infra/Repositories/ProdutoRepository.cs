using Domain.Entities;
using Infra.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using Infrastructure.Data;
namespace Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly MyMEDIADbContext _context;

        public ProdutoRepository(MyMEDIADbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> GetAllAsync() =>
            await _context.Produtos.Include(p => p.Categoria).Include(p => p.Fornecedor).ToListAsync();

        public async Task<Produto?> GetByIdAsync(int id) =>
            await _context.Produtos.Include(p => p.Categoria).Include(p => p.Fornecedor).FirstOrDefaultAsync(p => p.Id == id);

        public async Task AddAsync(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var prod = await GetByIdAsync(id);
            if (prod != null)
            {
                _context.Produtos.Remove(prod);
                await _context.SaveChangesAsync();
            }
        }
    }
}
