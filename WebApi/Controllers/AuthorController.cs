using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorController
{
    private readonly IAuthorService _author;

    public AuthorController(IAuthorService authorService)
    {
        _author = authorService;
    }

    [HttpGet]
    public async Task<List<GetAuthorDto>> GetAuthors()
    {
        return await _author.GetAllAuthors();
    }

    [HttpGet("{id:int}")]
    public async Task<GetAuthorDto> GetAuthorById(int id)
    {
        return await _author.GetAuthorById(id);
    }

    [HttpPost]
    public async Task<bool> CreateAuthor(CreateAuthorDto author)
    {
        return await _author.CreateAuthor(author);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAuthor(int id, UpdateAuthorDto author)
    {
        return await _author.UpdateAuthor(id, author);
    }
    
    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAuthor(int id)
    {
        return await _author.DeleteAuthor(id);
    }
}