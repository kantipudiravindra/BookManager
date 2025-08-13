using BookManager.Data;
using BookManager.DTOs;
using BookManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManager.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _ctx;
        public BookRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<PagedResult<Book>> GetAllAsync(int page, int pageSize)
        {
            var query = _ctx.Books.AsNoTracking().OrderByDescending(b => b.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<Book> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
        }

        public Task<Book?> GetByIdAsync(int id) => _ctx.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

        public async Task<Book> AddAsync(Book book)
        {
            _ctx.Books.Add(book);
            await _ctx.SaveChangesAsync();
            return book;
        }

        public async Task UpdateAsync(Book book)
        {
            _ctx.Books.Update(book);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(Book book)
        {
            _ctx.Books.Remove(book);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Book>> SearchAsync(string term)
        {
            term = term.ToLower();
            return await _ctx.Books.AsNoTracking()
                .Where(b => b.Title.ToLower().Contains(term) || b.Author.ToLower().Contains(term))
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }
    }
}