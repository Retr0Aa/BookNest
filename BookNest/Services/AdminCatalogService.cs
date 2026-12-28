using BookNest.Data;
using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services;

internal sealed class AdminCatalogService(AppDbContext dbContext)
{
    public bool CreateBook(User actor, string title, string description, int genreId)
    {
        EnsureAdmin(actor);
        if (!IsValidTitle(title) ||
            string.IsNullOrWhiteSpace(description) ||
            description.Trim().Length > 1000 ||
            !dbContext.Genres.Any(genre => genre.Id == genreId))
        {
            return false;
        }

        dbContext.Books.Add(new Book
        {
            Title = title.Trim(),
            Description = description.Trim(),
            GenreId = genreId
        });
        dbContext.SaveChanges();
        return true;
    }

    public bool UpdateBook(User actor, int bookId, string title, string description, int genreId)
    {
        EnsureAdmin(actor);
        if (!IsValidTitle(title) ||
            string.IsNullOrWhiteSpace(description) ||
            description.Trim().Length > 1000 ||
            !dbContext.Genres.Any(genre => genre.Id == genreId))
        {
            return false;
        }

        var book = dbContext.Books.SingleOrDefault(item => item.Id == bookId);
        if (book is null)
        {
            return false;
        }

        book.Title = title.Trim();
        book.Description = description.Trim();
        book.GenreId = genreId;
        dbContext.SaveChanges();
        return true;
    }

    public bool DeleteBook(User actor, int bookId)
    {
        EnsureAdmin(actor);
        var book = dbContext.Books.SingleOrDefault(item => item.Id == bookId);
        if (book is null)
        {
            return false;
        }

        dbContext.Books.Remove(book);
        dbContext.SaveChanges();
        return true;
    }

    public bool CreateGenre(User actor, string name)
    {
        EnsureAdmin(actor);
        if (!IsValidGenreName(name))
        {
            return false;
        }

        dbContext.Genres.Add(new Genre { Name = name.Trim() });
        dbContext.SaveChanges();
        return true;
    }

    public bool UpdateGenre(User actor, int genreId, string name)
    {
        EnsureAdmin(actor);
        if (!IsValidGenreName(name))
        {
            return false;
        }

        var genre = dbContext.Genres.SingleOrDefault(item => item.Id == genreId);
        if (genre is null)
        {
            return false;
        }

        genre.Name = name.Trim();
        dbContext.SaveChanges();
        return true;
    }

    public bool DeleteGenre(User actor, int genreId)
    {
        EnsureAdmin(actor);
        var genre = dbContext.Genres.SingleOrDefault(item => item.Id == genreId);
        if (genre is null)
        {
            return false;
        }

        dbContext.Genres.Remove(genre);
        dbContext.SaveChanges();
        return true;
    }

    private static bool IsValidTitle(string title) =>
        !string.IsNullOrWhiteSpace(title) && title.Trim().Length <= 160;

    private static bool IsValidGenreName(string name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 80;

    private static void EnsureAdmin(User actor)
    {
        if (!actor.IsAdmin)
        {
            throw new UnauthorizedAccessException("Administrator access is required.");
        }
    }
}
