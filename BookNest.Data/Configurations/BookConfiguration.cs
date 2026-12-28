using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Data.Configurations;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(book => book.Id);
        builder.Property(book => book.Title).HasMaxLength(160).IsRequired();
        builder.Property(book => book.Description).HasMaxLength(1000).IsRequired();
        builder.HasIndex(book => new { book.GenreId, book.Title }).IsUnique();
        builder.HasOne(book => book.Genre)
            .WithMany(genre => genre.Books)
            .HasForeignKey(book => book.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Book { Id = 1, Title = "Treasure Island", Description = "An adventure novel about a voyage to an island hiding buried treasure.", GenreId = 1 },
            new Book { Id = 2, Title = "Robinson Crusoe", Description = "A story of survival and life alone on a remote island.", GenreId = 1 },
            new Book { Id = 3, Title = "The Count of Monte Cristo", Description = "An adventure novel about wrongful imprisonment, escape, and revenge.", GenreId = 1 },
            new Book { Id = 4, Title = "Twenty Thousand Leagues Under the Sea", Description = "A voyage aboard the Nautilus through the depths of the oceans.", GenreId = 1 },
            new Book { Id = 5, Title = "The War of the Worlds", Description = "A science fiction novel about a Martian invasion of Earth.", GenreId = 2 },
            new Book { Id = 6, Title = "The Time Machine", Description = "An inventor travels far into the future in a time machine.", GenreId = 2 },
            new Book { Id = 7, Title = "The Hitchhiker's Guide to the Galaxy", Description = "A comic series of space adventures across the galaxy.", GenreId = 2 },
            new Book { Id = 8, Title = "Frankenstein", Description = "A classic novel about a scientist and the living being he creates.", GenreId = 2 },
            new Book { Id = 9, Title = "The Little Prince", Description = "A fable about a journey, friendship, and responsibility.", GenreId = 3 },
            new Book { Id = 10, Title = "Under the Yoke", Description = "A novel about life in a Bulgarian village before the April Uprising.", GenreId = 3 },
            new Book { Id = 11, Title = "Don Quixote", Description = "A classic tale of the wandering knight Don Quixote.", GenreId = 3 },
            new Book { Id = 12, Title = "Pride and Prejudice", Description = "A novel about family, social expectations, and relationships.", GenreId = 3 });
    }
}
