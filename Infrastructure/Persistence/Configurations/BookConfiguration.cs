using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(Book  => Book.Id);

        builder.Property(Book => Book.Title)
            .IsRequired()
            .HasMaxLength(30);


        builder.Property(Book => Book.Description)
            .IsRequired().HasMaxLength(200);
        
        builder.Property(Book => Book.ISBN)
            .IsRequired().HasMaxLength(50);

        builder.Property(Book => Book.Year)
            .IsRequired();
        
        builder.Property(Book => Book.Pages)    
            .IsRequired();
        
        builder.HasOne(Book => Book.Author)
            .WithMany(Authors => Authors.Books)
            .HasForeignKey(Book => Book.AuthorId);
        
        builder.HasOne(Book => Book.Genre)                  
            .WithMany(Genre  => Genre.Books) 
            .HasForeignKey(Book => Book.GenreId);

        builder.ToTable("Books");
    }

}
