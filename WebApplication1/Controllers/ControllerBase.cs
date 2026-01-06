using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.DTOs;
using Microsoft.EntityFrameworkCore; 
//czemu kazało dać tę nazwę, a nie authorsController?
namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("authors")] // Do testów??
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;//dc

        public AuthorsController(AppDbContext context)// db do uzytku
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
        {
            var authors = await _context.Authors
                .Select(a => new AuthorDto // przy pobieraniu danych od razu robimyu dto
                {
                    id = a.id,
                    first_name = a.first_name,
                    last_name = a.last_name
                })
                .ToListAsync();

            return Ok(authors); //sprawdzić, czemu tu ma być ok, a nie po prostu authors
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> CreateAuthor(AuthorCreateDto authorDto)
        {
            if(string.IsNullOrWhiteSpace(authorDto.first_name) || string.IsNullOrWhiteSpace(authorDto.last_name))
            {
                return BadRequest("nie moze byc puste"); //to samo, czy przez API?
            }
            var author = new Author
            {
                first_name = authorDto.first_name,
                last_name = authorDto.last_name
            };
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            var returnDto = new AuthorDto
            {
                id = author.id,
                first_name = author.first_name,
                last_name = author.last_name
            };
            return CreatedAtAction(nameof(GetAuthors), new { id = author.id }, returnDto);//po co to zwracamny?
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> GetAuthor(long id)
        {
            if (id > int.MaxValue || id < int.MinValue)
            {
                return NotFound();
            }

            // 2. Pobranie z bazy
            var author = await _context.Authors.FindAsync((int)id);

            if (author == null)
            {
                return NotFound();
            }

            return Ok(new AuthorDto
            {
                id = author.id,
                first_name = author.first_name,
                last_name = author.last_name
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult > UpdateAuthor(long id, AuthorUpdateDto authorDto)
        {
            if (string.IsNullOrWhiteSpace(authorDto.first_name) || string.IsNullOrWhiteSpace(authorDto.last_name))
            {
                return BadRequest("nie moze byc puste"); //to samo, czy przez API?
            }

            if (id > int.MaxValue || id < int.MinValue)
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync((int)id);
            if (author == null)
            {
                return NotFound();
            }

            author.first_name = authorDto.first_name;
            author.last_name = authorDto.last_name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
            {
                return NotFound();
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}