using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KonyvtarProjekt.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReadersController : Controller
    {
        private readonly IReaderService _readerService;

        public ReadersController(IReaderService readerService)
        {
            _readerService = readerService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Readers>>> GetAll()
        {
            var readers = await _readerService.GetReaders();
            return Ok(readers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Readers>> Get(int id)
        {
            var reader = await _readerService.GetReaderByID(id);

            if (reader is null)
            {
                return NotFound();
            }

            return Ok(reader);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Readers reader)
        {
            var existingReader = await _readerService.GetReaderByID(reader.id);

            if (existingReader is not null)
            {
                return Conflict("A reader with this ID already exists.");
            }

            await _readerService.AddReader(reader);

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Readers reader)
        {
            if (id != reader.id)
            {
                return BadRequest("ID mismatch.");
            }

            var oldReader = await _readerService.GetReaderByID(id);

            if (oldReader is null)
            {
                return NotFound();
            }

            await _readerService.UpdateReader(reader);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingReader = await _readerService.GetReaderByID(id);

            if (existingReader is null)
            {
                return NotFound();
            }

            await _readerService.DeleteReader(id);

            return Ok();
        }
    }
}
