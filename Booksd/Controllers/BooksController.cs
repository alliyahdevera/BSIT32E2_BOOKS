using System.Drawing.Text;
using Booksd.Data;
using Booksd.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Booksd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BooksController(AppDbContext context)
        {
            _context = context;
        }
        // GET: api/<BooksController>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Books);
        }


        // 3. GET /api/books/search?query=&genre= -> 200 Book[]
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? query, [FromQuery] string? genre)
        {
            IEnumerable<GETBookDTO> result = BookStore.Books;

            var q = query?.Trim();
            if (!string.IsNullOrEmpty(q))
                result = result.Where(b =>
                    b.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(q, StringComparison.OrdinalIgnoreCase));

            var g = genre?.Trim();
            if (!string.IsNullOrEmpty(g) && !g.Equals("All", StringComparison.OrdinalIgnoreCase))
                result = result.Where(b => b.Genre == g);

            return Ok(_context.Books.ToList());   
        }


        // GET api/<BooksController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<BooksController>
        // 2. POST /api/books -> 201 Book | 400 { error }
        [HttpPost]
        public IActionResult Post([FromBody] POSTBookDTO? dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Title))
                return BadRequest(new { error = "title is required" });
            if (string.IsNullOrWhiteSpace(dto.Author))
                return BadRequest(new { error = "author is required" });

            var book = new GETBookDTO
            {
                Id = BookStore.Books.Count == 0 ? 1 : BookStore.Books.Max(b => b.Id) + 1,
                Title = dto.Title.Trim(),
                Author = dto.Author.Trim(),
                Genre = dto.Genre?.Trim() ?? string.Empty,
                IsBorrowed = false,
                BorrowerName = null
            };

            BookStore.Books.Add(book);
            return Created($"/api/books/{book.Id}", book);
        }

        // PUT api/<BooksController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] PUTBookDTO? dto)
        {
            var book = BookStore.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound(new { error = "Book not found" });

            if (string.IsNullOrWhiteSpace(dto?.Title))
                return BadRequest(new { error = "title is required" });
            if (string.IsNullOrWhiteSpace(dto.Author))
                return BadRequest(new { error = "author is required" });

            book.Title = dto.Title.Trim();
            book.Author = dto.Author.Trim();
            book.Genre = dto.Genre?.Trim() ?? string.Empty;

            return Ok(_context);
        }

        // DELETE api/<BooksController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            return NoContent(); 
        }
    }
}
