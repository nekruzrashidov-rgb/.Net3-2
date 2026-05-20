using Domain.Entities;
using Infrastructure.DTOs.BookDTO;
using Infrastructure.DTOs.GenreDTO;

namespace Infrastructure.Interfaces;

public interface IGenreService
{
    Task<List<GetGenreDto>> GetGenres();
    Task<GetGenreDto> GetGenreById(int id);
    Task<bool> CreateGenre(CreateGenreDto dto);
    Task<bool> UpdateGenre(UpdateGenreDto dto, int id);
    Task<bool> DeleteGenre(int id);
}