namespace Infrastructure.DTOs.AuthorDTO;

public class CreateAuthorDto
{
    public string Name { get; set; } = "";
    public int BirthYear { get; set; }
    public string Country { get; set; } = "";
}