using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.HasKey(Author => Author.Id);

        builder.Property(Author => Author.Name)
        .IsRequired()
        .HasMaxLength(30);


        builder.Property(Author => Author.BirthYear)
            .IsRequired();
        
        builder.ToTable("Authors");
    }

}

