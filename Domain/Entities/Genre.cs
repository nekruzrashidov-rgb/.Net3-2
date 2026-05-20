using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Genre
{
    [Key]
    public int Id { get; set; }

    [MaxLength(30)]
    public string Description { get; set; } = "";

    
    [MaxLength(30)]
    public string Name { get; set; } = "";

    
    public bool IsFiction { get; set; }

    [Range(0, 100)]
    public int Popularity { get; set; }
    
    public List<Book>? Books { get; set; }
}
