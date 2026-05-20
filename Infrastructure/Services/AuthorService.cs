using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Infrastructure.Services;

using Serilog;

public class AuthorService(DataContext context, ILogger<AuthorService> logger) : IAuthorService
{
    public async Task<List<GetAuthorDto>> GetAllAuthors()
    {
        try
        {
            var authors = await context.authors.ToListAsync();

            return authors.Select(authorr => new GetAuthorDto()
            {
                Id = authorr.Id,
                Name = authorr.Name,
                BirthYear = authorr.BirthYear,
                Country = authorr.Country,
                Biography = authorr.Biography
            }).ToList();
        }

        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return [];
        }
    }

    public async Task<GetAuthorDto> GetAuthorById(int id)
    {
        try
        {
            var authors = await context.authors.FindAsync(id);

            if (authors == null)
            {
                logger.LogError($"Author with id {id} not found");
                return null!;
            }

            return new GetAuthorDto()
            {
                Id = authors.Id,
                Name = authors.Name,
                BirthYear = authors.BirthYear,
                Country = authors.Country,
                Biography = authors.Biography
            };
        }

        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return null!;
        }
    }


    public async Task<bool> CreateAuthor(CreateAuthorDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                logger.LogError("Name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Country))
            {
                logger.LogError("Country is required");
                return false;
            }

            if (dto.BirthYear > DateTime.Now.Year)
            {
                logger.LogError("Birth year is too early");
                return false;
            }

            var author = new Author()
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear,
                Country = dto.Country
            };

            context.authors.Add(author);
            context.SaveChanges();

            return true;


        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return false;
        }
    }


    public async Task<bool> UpdateAuthor(int id, UpdateAuthorDto dto)

    {
        try
        {
            
            var author = await context.FindAsync<Author>(id);
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                logger.LogError("Name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Country))
            {
                logger.LogError("Country is required");
                return false;
            }

            if (dto.BirthYear > DateTime.Now.Year)
            {
                logger.LogError("Birth year is too early");
                return false;
            }

            if (author != null)
            {
                author.Name = dto.Name;
                author.Country = dto.Country;
                author.BirthYear = dto.BirthYear;
            }

            await context.SaveChangesAsync();
            logger.LogInformation("User with id {Id} updated successfully", id);
            
            return true;
            
        }
        catch (Exception ex)
        {
            logger.LogError(ex,   "Error");
            return false!;
        }
        
    }

    public async Task<bool> DeleteAuthor(int id)
    {
        try
        {
            var author = await context.authors.FindAsync(id);
            if (author == null)
            {
                logger.LogError("Author with id {Id} not found", id);
                return false;
            }
            
            context.authors.Remove(author);
            await context.SaveChangesAsync();
            logger.LogInformation("User with id {Id} deleted successfully", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return false;
        }
    }
}