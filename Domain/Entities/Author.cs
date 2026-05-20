using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Author
{
    [Key]
    public int Id { get; set; }

    [MaxLength(30)]
    public string Name { get; set; } = "";

    public int BirthYear { get; set; }

    [MaxLength(30)]
    public string Country { get; set; } = "";

    [MaxLength(200)]
    public string Biography { get; set; } = "";

    public List<Book>? Books { get; set; }
}
