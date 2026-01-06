using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<BookReadDto>> CreateBook(BookCreateDto bookDto)
        {

            if (string.IsNullOrWhiteSpace(bookDto.title))
            {
                return BadRequest("Tytuł nie może być pusty");
            }

            if (bookDto.year < 0)
            {
                return BadRequest("Rok nie może być ujemny");
            }

            var author = await _context.Authors.FindAsync(bookDto.authorId);
            if (author == null)
            {
                return BadRequest("Nie ma takiego autora");
            }

            var book = new Book
            {
                title = bookDto.title,
                year = bookDto.year,
                author_id = bookDto.authorId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var bookReadDto = new BookReadDto
            {
                id = book.id,
                title = book.title,
                year = book.year,
                Author = new AuthorDto
                {
                    id = author.id,
                    first_name = author.first_name,
                    last_name = author.last_name
                }
            };

            return CreatedAtAction(nameof(GetBook), new { id = book.id }, bookReadDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookReadDto>>> GetBooks([FromQuery] int? authorId)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .AsQueryable();

            if (authorId.HasValue)
            {
                query = query.Where(b => b.author_id == authorId.Value);
            }

            var books = await query
                .Select(b => new BookReadDto
                {
                    id = b.id,
                    title = b.title,
                    year = b.year,
                    Author = new AuthorDto
                    {
                        id = b.Author.id,
                        first_name = b.Author.first_name,
                        last_name = b.Author.last_name
                    }
                })
                .ToListAsync();

            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookReadDto>> GetBook(long id)
        {
            if (id > int.MaxValue || id < int.MinValue)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.id == (int)id);

            if (book == null)
            {
                return NotFound();
            }

            var bookDto = new BookReadDto
            {
                id = book.id,
                title = book.title,
                year = book.year,
                Author = new AuthorDto
                {
                    id = book.Author.id,
                    first_name = book.Author.first_name,
                    last_name = book.Author.last_name
                }
            };

            return Ok(bookDto);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(long id)
        {
            if (id > int.MaxValue || id < int.MinValue)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync((int)id);

            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(long id, BookUpdateDto bookDto)
        {
            if (string.IsNullOrWhiteSpace(bookDto.title))
            {
                return BadRequest("Tytuł nie może być pusty");
            }
            if (bookDto.year < 0)
            {
                return BadRequest("Rok nie może być ujemny");
            }

            if (id > int.MaxValue || id < int.MinValue)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync((int)id);
            if (book == null)
            {
                return NotFound("Nie ma takiej książki");
            }

            var author = await _context.Authors.FindAsync(bookDto.authorId);
            if (author == null)
            {
                return BadRequest("Nie ma takiego autora");
            }

            book.title = bookDto.title;
            book.year = bookDto.year;
            book.author_id = bookDto.authorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}