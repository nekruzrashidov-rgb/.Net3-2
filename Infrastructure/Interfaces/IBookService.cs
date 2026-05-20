using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.DTOs.BookDTO;

namespace Infrastructure.Interfaces;

public interface IBookService
{
    Task<List<GetBookDto>> GetAllBooks();
    Task<GetBookDto> GetBookById(int id);
    Task<bool> CreateBook(CreateBookDto dto);
    Task<bool> UpdateBook(UpdateBookDto dto,  int id);
    Task<bool> DeleteBook(int id);
}