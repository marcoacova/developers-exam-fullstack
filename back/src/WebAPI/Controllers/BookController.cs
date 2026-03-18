using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;


namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IRepository<Book> _repository;

    public BookController(IRepository<Book> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Get(uint page = 1, uint pageSize = 10)
    {
        var books = await _repository.GetAllAsync();

        var result = books
            .Skip((int)((page - 1) * pageSize))
            .Take((int)pageSize);

        return Ok(result.Select(x => new
        {
            x.Id,
            x.Title,
            x.Author,
            x.Description
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookRequest request)
    {
        var books = await _repository.GetAllAsync();

        if (books.Any(x => x.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)))
            return BadRequest("Já existe um livro com esse título");

        var book = new Book(request.Title, request.Author, request.Description);

        if (!book.IsValid())
            return BadRequest(book.ValidationResult);

        await _repository.InsertAsync(book);

        return Ok(new
        {
            book.Id,
            book.Title,
            book.Author,
            book.Description
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] CreateBookRequest request)
    {
        var book = await _repository.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        var books = await _repository.GetAllAsync();

        if (books.Any(x => x.Id != id && x.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)))
            return BadRequest("Já existe um livro com esse título");

        book = new Book(request.Title, request.Author, request.Description);

        await _repository.UpdateAsync(book);

        return Ok(book);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var book = await _repository.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}