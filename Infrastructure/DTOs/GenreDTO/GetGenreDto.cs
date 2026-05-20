namespace Infrastructure.DTOs.GenreDTO;

public class GetGenreDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsFiction { get; set; }
    public int Popularity { get; set; }
}