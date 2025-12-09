using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoRepository _repo;

        public ProdutosController(IProdutoRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var produtos = await _repo.GetAllAsync();
            return Ok(produtos.Where(p => p.Visivel));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var produto = await _repo.GetByIdAsync(id);
            return produto == null || !produto.Visivel ? NotFound() : Ok(produto);
        }

        [HttpPost]
        [Authorize(Roles = "Fornecedor")]
        public async Task<IActionResult> Create([FromBody] Produto produto)
        {
            produto.Ativo = false;
            produto.Visivel = false;
            await _repo.AddAsync(produto);
            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }
    }
}
