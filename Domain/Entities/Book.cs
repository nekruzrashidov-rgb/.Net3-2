using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Book
{
    [Key]
    public int Id { get; set; }

    [MaxLength(30)]
    public string Title { get; set; } = "";


    public int Year { get; set; }

    [MaxLength(30)]
    public string ISBN { get; set; } = "";

    public int Pages { get; set; }

    [MaxLength(100)]
    public string Description { get; set; } = "";

    public int AuthorId { get; set; }

    public int GenreId { get; set; }

    public Author? Author { get; set; }
    
    public Genre? Genre { get; set; }

}
