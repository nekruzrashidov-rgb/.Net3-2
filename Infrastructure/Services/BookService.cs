using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.DTOs.BookDTO;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Infrastructure.Services;

using Serilog;

public class BookService (DataContext context, ILogger<BookService> logger) : IBookService
{
    public async Task<List<GetBookDto>> GetAllBooks()
    {
        try
        {
            var books = await context.books.ToListAsync();
            return books.Select(book => new GetBookDto()
            {
                Id = book.Id,
                Title = book.Title,
                Pages = book.Pages,
                Description = book.Description,
                AuthorId = book.AuthorId,
                GenreId = book.GenreId
            }).ToList();
            
        }
        catch (Exception e) 
        {
            logger.LogError(e, "Error");
            return [];
        }
    }

    
    public Task<GetBookDto> GetBookById(int id)
    {
        try
        {
            var book = context.books.Find(id);
            if (book == null)
            {
                logger.LogError("Book with id {Id} not found", id);
                return null!;
            }

            return new Task<GetBookDto>(() => new GetBookDto()
            {
                Id = book.Id,
                Title = book.Title,
                Pages = book.Pages,
                Description = book.Description,
                AuthorId = book.AuthorId,
                GenreId = book.GenreId
            });
        }
        
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return null!;
        }
    }

    public async Task<bool> CreateBook(CreateBookDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title)) 
            {
                logger.LogError("Title is required");
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                logger.LogError("Description is required"); 
                return false;
            }

            if (dto.GenreId < 0)
            {
                logger.LogError("GenreId is required");
                return false;
            }
            
            if(dto.AuthorId < 0)
            {
                logger.LogError("AuthorId is required");
                return false;
            }
            
            if(dto.Pages < 0)
            {
                logger.LogError("Pages is required");
                return false; 
            }

            if (string.IsNullOrWhiteSpace(dto.Isbn))
            {
                logger.LogError("Isbn is required");
                return false;
            }

            var book = new Book()
            {
                Title = dto.Title,
                Description = dto.Description,
                AuthorId = dto.AuthorId,
                GenreId = dto.GenreId,
                Pages = dto.Pages,
                ISBN = dto.Isbn
            };
            
            context.books.Add(book);
            await context.SaveChangesAsync();
            logger.LogInformation("User with id {Id} added successfully", book.Id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return false;
        }
    }

    public async Task<bool> UpdateBook(UpdateBookDto dto, int id)
    {
        try
        {
            var book = await context.books.FindAsync(id);
            if (string.IsNullOrWhiteSpace(dto.Title)) 
            {
                logger.LogError("Title is required");
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                logger.LogError("Description is required"); 
                return false;
            }

            if (dto.GenreId < 0)
            {
                logger.LogError("GenreId is required");
                return false;
            }
            
            if(dto.AuthorId < 0)
            {
                logger.LogError("AuthorId is required");
                return false;
            }
            
            if(dto.Pages < 0)
            {
                logger.LogError("Pages is required");
                return false; 
            }

            if (string.IsNullOrWhiteSpace(dto.Isbn))
            {
                logger.LogError("Isbn is required");
                return false;
            }

            if (book == null)
            {
                logger.LogError("Book with id {Id} not found", id);
                return false;
            }
            
            book.Title = dto.Title;
            book.Description = dto.Description;
            book.AuthorId = dto.AuthorId;
            book.GenreId = dto.GenreId;
            book.Pages = dto.Pages;
            book.ISBN = dto.Isbn;
            
            
            await context.SaveChangesAsync();
            logger.LogInformation("User with id {Id} updated successfully", book.Id);
            
            return true;

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return false;
        }
    }

    public async Task<bool> DeleteBook(int id)
    {
        try
        {
            var book = await context.books.FindAsync(id);
            
            if (book == null)
            {
                logger.LogError("Book with id {Id} not found", id);
                return false;
            }
            
            context.books.Remove(book);
            await context.SaveChangesAsync();
            logger.LogInformation("Book with id {Id} deleted successfully", id);
            return true;
        }
        
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return false;
        }

    }
}