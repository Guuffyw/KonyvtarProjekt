using KonyvtarShared;
using KonyvtarProjekt.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KonyvtarProjekt.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Books>>> GetAll()
        {
            var book = await _bookService.GetBook();
            return Ok(book);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Books>> Get(int id)
        {
            var book = await _bookService.GetBookByID(id);

            if (book is null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Books book)
        {
            var existingBook = await _bookService.GetBookByID(book.id);

            if (existingBook is not null)
            {
                return Conflict("A book with this ID already exists.");
            }

            await _bookService.AddBook(book);

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Books books)
        {
            if (id != books.id)
            {
                return BadRequest("ID mismatch.");
            }

            var oldBook = await _bookService.GetBookByID(id);

            if (oldBook is null)
            {
                return NotFound();
            }

            await _bookService.UpdateBook(books);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingBook = await _bookService.GetBookByID(id);

            if (existingBook is null)
            {
                return NotFound();
            }

            await _bookService.DeleteBook(id);

            return Ok();
        }
    }
}
