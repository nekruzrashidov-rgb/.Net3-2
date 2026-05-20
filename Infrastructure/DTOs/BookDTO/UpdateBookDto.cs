namespace Infrastructure.DTOs.BookDTO;

public class UpdateBookDto
{
    
    public string Title { get; set; } = "";
    public int Pages { get; set; }
    public string Isbn { get; set; } = "";
    public int AuthorId { get; set; }
    public int GenreId { get; set; }
    public string Description { get; set; } = "";
}