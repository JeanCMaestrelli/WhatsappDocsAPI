using WhatsappDocsAPI.Models;
using WhatsappDocsAPI.Repository;
using Microsoft.AspNetCore.Mvc;
using WhatsappDocsAPI.Bkp;

namespace WhatsappDocsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadastrosController : ControllerBase
    {
        private readonly CadastroRepository _repository;

        public CadastrosController(CadastroRepository repository)
        {
            _repository = repository;
        }

        // GET: api/cadastros
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _repository.GetAllAsync();
            if (!response.IsOk)
                return BadRequest(response);

            return Ok(response);
        }

        // GET: api/cadastros/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _repository.GetByIdAsync(id);
            if (!response.IsOk)
                return BadRequest(response);

            if (response.Data == null || !response.Data.Any())
                return NotFound(new ResponseDto { IsOk = false, Error = "Cadastro não encontrado" });

            return Ok(response);
        }

        // POST: api/cadastros
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Cadastro cadastro)
        {
            var response = await _repository.InsertAsync(cadastro);
            if (!response.IsOk)
                return BadRequest(response);

            var id = response.Data?.FirstOrDefault();
            return CreatedAtAction(nameof(GetById), new { id }, response);
        }

        // PUT: api/cadastros/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Cadastro cadastro)
        {
            if (id != cadastro.Id)
                return BadRequest(new ResponseDto { IsOk = false, Error = "Id informado não confere com o objeto" });

            var response = await _repository.UpdateAsync(cadastro);
            if (!response.IsOk)
                return BadRequest(response);

            return Ok(response);
        }

        // DELETE: api/cadastros/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _repository.DeleteAsync(id);
            if (!response.IsOk)
                return BadRequest(response);

            return Ok(response);
        }
    }
}