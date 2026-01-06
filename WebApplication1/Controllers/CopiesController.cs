using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CopiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CopiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<CopyReadDto>> CreateCopy(CopyCreateDto copyDto)
        {
            var book = await _context.Books.FindAsync(copyDto.book_id);

            if (book == null)
            {
                return NotFound("Nie ma takiej książki");
            }

            var copy = new Copy
            {
                book_id = copyDto.book_id
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            var copyReadDto = new CopyReadDto
            {
                id = copy.id,
                book_id = copy.book_id
            };

            return CreatedAtAction(nameof(GetCopy), new { id = copy.id }, copyReadDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CopyReadDto>> GetCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            var copyReadDto = new CopyReadDto
            {
                id = copy.id,
                book_id = copy.book_id
            };

            return Ok(copyReadDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CopyReadDto>>> GetCopies()
        {
            var copies = await _context.Copies
                .Select(c => new CopyReadDto
                {
                    id = c.id,
                    book_id = c.book_id
                })
                .ToListAsync();

            return Ok(copies);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCopy(int id, CopyUpdateDto copyDto)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null)
            {
                return NotFound("Nie ma takiego egzemplarza");
            }

            var book = await _context.Books.FindAsync(copyDto.book_id);
            if (book == null)
            {
                return BadRequest("Taka książka nie istnieje");
            }

            copy.book_id = copyDto.book_id;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}