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
        // GET: api/<BooksController>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(BookStore.Books);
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

            return Ok(result.ToList());
        }


        // GET api/<BooksController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<BooksController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<BooksController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<BooksController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
