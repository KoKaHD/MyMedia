using Domain.Entities;
using Infra.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EncomendasController : ControllerBase
    {
        private readonly MyMEDIADbContext _context;

        public EncomendasController(MyMEDIADbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMinhas()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var encomendas = await _context.Encomendas
                .Where(e => e.ClienteId == userId)
                .Include(e => e.EncomendaProdutos)
                .ThenInclude(ep => ep.Produto)
                .ToListAsync();

            return Ok(encomendas);
        }

        [HttpPost]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Criar([FromBody] CriarEncomendaDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var encomenda = new Encomenda
            {
                ClienteId = userId!,
                Estado = "Pendente",
                EncomendaProdutos = dto.Items.Select(i => new EncomendaProduto
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = _context.Produtos.Find(i.ProdutoId)!.PrecoFinal
                }).ToList(),
                Total = dto.Items.Sum(i => i.Quantidade * _context.Produtos.Find(i.ProdutoId)!.PrecoFinal)
            };

            _context.Encomendas.Add(encomenda);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMinhas), new { id = encomenda.Id }, encomenda);
        }

        public class CriarEncomendaDto
        {
            public List<ItemDto> Items { get; set; } = new();
            public class ItemDto
            {
                public int ProdutoId { get; set; }
                public int Quantidade { get; set; }
            }
        }
    }
}
