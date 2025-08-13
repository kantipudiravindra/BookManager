using System.Collections.Generic;
using System.Threading.Tasks;
using BookManager.Controllers;
using BookManager.DTOs;
using BookManager.Models;
using BookManager.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

public class BooksControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOk_WithData()
    {
        var repo = new Mock<IBookRepository>();
        repo.Setup(r => r.GetAllAsync(1, 10)).ReturnsAsync(new PagedResult<Book>
        {
            Items = new List<Book> { new Book { Id = 1, Title = "T", Author = "A" } },
            TotalCount = 1, Page = 1, PageSize = 10
        });
        var logger = Mock.Of<ILogger<BooksController>>();
        var controller = new BooksController(repo.Object, logger);
        var result = await controller.GetAll(1, 10);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<PagedResult<BookDto>>(ok.Value);
    }
}