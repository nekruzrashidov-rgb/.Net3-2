using Domain.Entities;
using Infrastructure.DTOs.AuthorDTO;
using Infrastructure.DTOs.BookDTO;
using Infrastructure.DTOs.GenreDTO;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Infrastructure.Services;

using Serilog;

public class GenreService (DataContext context, ILogger<GenreService> logger) : IGenreService
{
    public async Task<List<GetGenreDto>> GetGenres()
    {
        try
        {   
            var genres = await context.genres.ToListAsync();

            return genres.Select(genr => new GetGenreDto()
            {
                Id = genr.Id,
                Name = genr.Name,
                Description = genr.Description,
                IsFiction = genr.IsFiction,
                Popularity = genr.Popularity
            }).ToList();
        }
        
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return [];
        }
    }

    public async Task<GetGenreDto> GetGenreById(int id)
    {
        try
        {
            var genre = await context.genres.FindAsync(id);
            if (genre == null)
            {
                logger.LogError("Genre with id {Id} not found", id);
                return null!;
            }

            return new GetGenreDto()
            {
                Id = genre.Id,
                Name = genre.Name,
                Description = genre.Description,
                IsFiction = genre.IsFiction,
                Popularity = genre.Popularity
            };
            
            
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return null!;
        }
    }

    public async Task<bool> CreateGenre(CreateGenreDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                logger.LogError("Name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                logger.LogError("Description is required");
                return false;
            }

            if (dto.Popularity < 0)
            {
                logger.LogError("Popularity is required");
                return false;
            }

            var genre = new Genre()
            {
                Name = dto.Name,
                Description = dto.Description,
                IsFiction = dto.IsFiction,
                Popularity = dto.Popularity
            };

            context.genres.Add(genre);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error");
            return false;
        }
    }
    
    
    public async Task<bool> UpdateGenre(UpdateGenreDto dto, int id)
    {
        try
        {
            var genre = await context.genres.FindAsync(id);
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                logger.LogError("Name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                logger.LogError("Description is required");
                return false;
            }

            if (dto.Popularity < 0)
            {
                logger.LogError("Popularity is required");
                return false;
            }

            if (genre == null)
            {
                logger.LogError("Genre with id {Id} not found", id);
                return false;
            }
            
            dto.Name = genre.Name;
            dto.Description = genre.Description;
            dto.IsFiction = genre.IsFiction;
            dto.Popularity = genre.Popularity;
            
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error");
            return false;
        }
    }

    public async Task<bool> DeleteGenre(int id)
    {
        try
        {
            var genre = context.genres.Find(id);
            
            if (genre == null) 
            {
                logger.LogError("Genre with id {Id} not found", id);
                return false;
            }
            
            context.genres.Remove(genre);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error");
            return false;
        }
    }
}