using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KonyvtarProjekt.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoansController : Controller
    {
        private readonly ILoanService _loanService;

        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Loan>>> GetAll()
        {
            var loans = await _loanService.GetAllLoans();
            return Ok(loans);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Loan>> Get(int id)
        {
            var allLoans = await _loanService.GetAllLoans();
            var loan = allLoans.Find(l => l.Id == id);

            if (loan is null)
            {
                return NotFound();
            }

            return Ok(loan);
        }

        [HttpGet("reader/{readerId}")]
        public async Task<ActionResult<List<Loan>>> GetByReader(int readerId)
        {
            var loans = await _loanService.GetLoansByReader(readerId);

            if (loans == null || loans.Count == 0)
            {
                return NotFound();
            }

            return Ok(loans);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Loan loan)
        {
            if (loan is null || loan.BookId <= 0 || loan.ReaderId <= 0)
            {
                return BadRequest();
            }

            await _loanService.BorrowBook(loan.BookId, loan.ReaderId);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id)
        {
            var allLoans = await _loanService.GetAllLoans();
            var loan = allLoans.Find(l => l.Id == id);

            if (loan is null)
            {
                return NotFound();
            }

            await _loanService.ReturnBook(id);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var allLoans = await _loanService.GetAllLoans();
            var loan = allLoans.Find(l => l.Id == id);

            if (loan is null)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
