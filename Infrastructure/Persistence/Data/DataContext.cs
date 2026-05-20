using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<Author> authors { get; set; }
    public DbSet<Book> books { get; set; }
    public DbSet<Genre> genres { get; set; }

}

