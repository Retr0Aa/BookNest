using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Data.Configurations;

public sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("Genres");
        builder.HasKey(genre => genre.Id);
        builder.Property(genre => genre.Name).HasMaxLength(80).IsRequired();
        builder.HasIndex(genre => genre.Name).IsUnique();

        builder.HasData(
            new Genre { Id = 1, Name = "Adventure" },
            new Genre { Id = 2, Name = "Science Fiction" },
            new Genre { Id = 3, Name = "Classics" });
    }
}
