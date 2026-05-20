namespace Infrastructure.DTOs.AuthorDTO;

public class GetAuthorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int BirthYear { get; set; }
    public string Country { get; set; } = "";
    public string Biography { get; set; } = "";
}