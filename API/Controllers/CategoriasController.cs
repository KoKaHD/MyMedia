using Domain.Entities;
using Infra.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriasController : ControllerBase
    {
        private readonly MyMEDIADbContext _context;

        public CategoriasController(MyMEDIADbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _context.Categorias
                .Where(c => c.CategoriaPaiId == null)
                .Include(c => c.SubCategorias)
                .ToListAsync();

            return Ok(categorias);
        }

        [HttpGet("{id}/produtos")]
        [AllowAnonymous]
        public async Task<IActionResult> GetProdutosByCategoria(int id)
        {
            var produtos = await _context.Produtos
                .Where(p => p.CategoriaId == id && p.Visivel)
                .ToListAsync();

            return Ok(produtos);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Funcionario")]
        public async Task<IActionResult> Create([FromBody] Categoria dto)
        {
            var categoria = new Categoria
            {
                Nome = dto.Nome,
                CategoriaPaiId = dto.CategoriaPaiId
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = categoria.Id }, categoria);
        }
    }
}
