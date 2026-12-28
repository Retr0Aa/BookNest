using BookNest.Data;
using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services;

internal sealed class CatalogService(AppDbContext dbContext)
{
    public IReadOnlyList<Genre> GetGenres() =>
        dbContext.Genres.AsNoTracking().OrderBy(genre => genre.Name).ToList();

    public IReadOnlyList<Book> GetBooks(string? title = null, int? genreId = null)
    {
        var books = dbContext.Books
            .AsNoTracking()
            .Include(book => book.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            books = books.Where(book => book.Title.Contains(title));
        }

        if (genreId.HasValue)
        {
            books = books.Where(book => book.GenreId == genreId.Value);
        }

        return books.OrderBy(book => book.Title).ToList();
    }
}
