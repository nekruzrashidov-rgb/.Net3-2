using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.HasKey(Genre => Genre.Id);

        builder.Property(Genre => Genre.Description)
            .IsRequired()
            .HasMaxLength(30);


        builder.Property(Genre => Genre.IsFiction)
            .IsRequired();

        builder.Property(Genre => Genre.IsFiction)
            .IsRequired();

        builder.Property(Genre => Genre.Name)
            .IsRequired();

        builder.Property(Genre => Genre.Popularity)
            .IsRequired();


        builder.HasMany(g => g.Books)
            .WithOne(b => b.Genre)
            .HasForeignKey(b => b.GenreId);


        builder.ToTable("Genres");
    }   
}
    