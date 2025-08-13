using BookManager.DTOs;
using BookManager.Models;
using BookManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repo;
        private readonly ILogger<BooksController> _logger;
        public BooksController(IBookRepository repo, ILogger<BooksController> logger) { _repo = repo; _logger = logger; }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResult<BookDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _repo.GetAllAsync(page, pageSize);
            return Ok(new PagedResult<BookDto> { Items = result.Items.Select(ToDto), TotalCount = result.TotalCount, Page = result.Page, PageSize = result.PageSize });
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<BookDto>> GetById(int id)
        {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(ToDto(book));
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<BookDto>>> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(Enumerable.Empty<BookDto>());
            var items = await _repo.SearchAsync(q);
            return Ok(items.Select(ToDto));
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<BookDto>> Create([FromBody] CreateUpdateBookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var book = new Book { Title = dto.Title, Author = dto.Author, ISBN = dto.ISBN, PublishedDate = dto.PublishedDate, Price = dto.Price, Genre = dto.Genre, Stock = dto.Stock, CreatedBy = userId, CreatedAt = DateTime.UtcNow };
            book = await _repo.AddAsync(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id, version = "1.0" }, ToDto(book));
        }

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] CreateUpdateBookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var isAdmin = User.IsInRole("Admin");
            if (book.CreatedBy != userId && !isAdmin) return Forbid();
            book.Title = dto.Title; book.Author = dto.Author; book.ISBN = dto.ISBN; book.PublishedDate = dto.PublishedDate; book.Price = dto.Price; book.Genre = dto.Genre; book.Stock = dto.Stock;
            await _repo.UpdateAsync(book);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var isAdmin = User.IsInRole("Admin");
            if (book.CreatedBy != userId && !isAdmin) return Forbid();
            await _repo.DeleteAsync(book);
            return NoContent();
        }

        private static BookDto ToDto(Book b) => new BookDto { Id=b.Id, Title=b.Title, Author=b.Author, ISBN=b.ISBN, PublishedDate=b.PublishedDate, Price=b.Price, Genre=b.Genre, Stock=b.Stock, CreatedBy=b.CreatedBy, CreatedAt=b.CreatedAt };
    }
}