using BookManager.DTOs;
using BookManager.Models;

namespace BookManager.Repositories
{
    public interface IBookRepository
    {
        Task<PagedResult<Book>> GetAllAsync(int page, int pageSize);
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(Book book);
        Task<IEnumerable<Book>> SearchAsync(string term);
    }
}