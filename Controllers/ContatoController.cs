
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using GlobalExceptionMiddleware.Repository;
using GlobalExceptionMiddleware.Entities;

namespace GlobalExceptionMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly IContatoRepository _repository;

        public ContatoController(IContatoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
                var contatos = await _repository.GetAllAsync();
                return Ok(contatos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Contato contato)
        {
                var novoContato = await _repository.AddAsync(contato);
                return CreatedAtAction(nameof(Get), new { id = novoContato.Id }, novoContato);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
                var sucesso = await _repository.DeleteAsync(id);
                if (!sucesso) return NotFound();
                return NoContent();
        }
    }
}
