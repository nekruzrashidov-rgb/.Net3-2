namespace Infrastructure.DTOs.GenreDTO;

public class UpdateGenreDto
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsFiction { get; set; }
    public int Popularity { get; set; }
}