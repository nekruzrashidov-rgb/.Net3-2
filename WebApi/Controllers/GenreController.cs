using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.DTOs.GenreDTO;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("genres")]
public class GenreController
{
    private readonly IGenreService _genre;

    public GenreController(IGenreService genreService)
    {
        _genre = genreService;
    }

    [HttpGet]
    public async Task<List<GetGenreDto>> GetGenres()
    {
        return await _genre.GetGenres();
    }

    [HttpGet("{id:int}")]
    public async Task<GetGenreDto> GetGenre(int id)
    {
        return await _genre.GetGenreById(id);
    }

    [HttpPost]
    public async Task<bool> CreateGenre (CreateGenreDto genre)
    {
        return await _genre.CreateGenre(genre);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateGenre (UpdateGenreDto genre,  int id)
    {
        return await _genre.UpdateGenre(genre, id);
    }
    
    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteGenre (int id)
    {
        return await _genre.DeleteGenre(id);
    }
}