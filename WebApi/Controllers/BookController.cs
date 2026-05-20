using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.DTOs.BookDTO;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("books")]
public class BookController
{
    private readonly IBookService _book;

    public BookController(IBookService bookService)
    {
        _book = bookService;
    }

    [HttpGet]
    public async Task<List<GetBookDto>> GetAllBooks()
    {
        return await _book.GetAllBooks();
    }

    [HttpGet("{id:int}")]
    public async Task<GetBookDto> GetBookById(int id)
    {
        return await _book.GetBookById(id);
    }

    [HttpPost]
    public async Task<bool> CreateAuthor(CreateBookDto book)
    {
        return await _book.CreateBook(book);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateBook (UpdateBookDto book,  int id)
    {
        return await _book.UpdateBook(book, id);
    }
    
    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteBook (int id)
    {
        return await _book.DeleteBook(id);
    }
}