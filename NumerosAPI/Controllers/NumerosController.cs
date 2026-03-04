using Microsoft.AspNetCore.Mvc;
using Repository.Interfaces;
using Repository.Modelos;

namespace NumerosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NumerosController : ControllerBase
    {
        private readonly INumeroRepository _repo;

        public NumerosController(INumeroRepository repo)
        {
            _repo = repo;
        }

        // GET api/numeros
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var numeros = await _repo.GetAllAsync();
            return Ok(numeros);
        }

        // GET api/numeros/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item is null)
                return NotFound(new { message = $"Numero with Arabigo={id} not found." });
            return Ok(item);
        }

        // GET api/numeros/buscar?patron=X%25
        [HttpGet("buscar")]
        public async Task<IActionResult> FindByRomano([FromQuery] string patron)
        {
            var numeros = await _repo.FindByRomanoAsync(patron);
            return Ok(numeros);
        }

        // GET api/numeros/existe/5
        [HttpGet("existe/{arabigo:int}")]
        public async Task<IActionResult> Exists(int arabigo)
        {
            var exists = await _repo.ExistsAsync(arabigo);
            return Ok(new { arabigo, exists });
        }

        // POST api/numeros
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Numero item)
        {
            var rows = await _repo.AddAsync(item);
            if (rows == 0)
                return BadRequest(new { message = "Could not insert the entry." });
            return CreatedAtAction(nameof(GetById), new { id = item.Arabigo }, item);
        }

        // PUT api/numeros/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Numero item)
        {
            if (id != item.Arabigo)
                return BadRequest(new { message = "The URL id does not match the Arabigo in the body." });

            var rows = await _repo.UpdateAsync(item);
            if (rows == 0)
                return NotFound(new { message = $"Numero with Arabigo={id} not found." });
            return NoContent();
        }

        // DELETE api/numeros/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            if (rows == 0)
                return NotFound(new { message = $"Numero with Arabigo={id} not found." });
            return NoContent();
        }
    }
}
