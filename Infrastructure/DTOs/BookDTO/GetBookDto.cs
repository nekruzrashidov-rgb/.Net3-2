namespace Infrastructure.DTOs.BookDTO;

public partial class GetBookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Pages { get; set; }
    public string Description { get; set; } = "";
    public int AuthorId { get; set; }
    public int GenreId { get; set; }
}
