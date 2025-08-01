using LibararyWebApplication.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibararyWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly PrnContext _context;

        public AuthorsController(PrnContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDTO>>> GetAuthors()
        {
            var authors = await _context.Authors
                .Select(a => new AuthorDTO
                {
                    Id = a.Id,
                    Name = a.Name
                })
                .ToListAsync();
            return authors;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Author>> GetAuthor(int id)
        {
            var category = await _context.Authors.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return category;
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDTO>> CreateAuthor(AuthorDTO authorDto)
        {
            if (authorDto == null || string.IsNullOrWhiteSpace(authorDto.Name))
            {
                return BadRequest("Invalid author data.");
            }
            var author = new Author
            {
                Name = authorDto.Name
            };
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            authorDto.Id = author.Id; // Set the Id of the created author
            return CreatedAtAction(nameof(GetAuthors), new { id = author.Id }, authorDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound("Author not found.");
            }
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] AuthorDTO authorDto)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(s => s.Id == id);

            if (author == null)
            {
                return NotFound("Author not found.");
            }

            if (id != authorDto.Id)
            {
                return BadRequest("Author ID mismatch.");
            }
            author.Name = authorDto.Name;
            _context.Entry(author).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
