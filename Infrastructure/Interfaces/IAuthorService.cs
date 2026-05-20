using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;

namespace Infrastructure.Interfaces;

public interface IAuthorService
{
    Task<List<GetAuthorDto>> GetAllAuthors();
    Task<GetAuthorDto> GetAuthorById(int id);
    Task<bool> CreateAuthor(CreateAuthorDto dto);
    Task<bool> UpdateAuthor(int id, UpdateAuthorDto dto);
    Task<bool> DeleteAuthor(int id);
}