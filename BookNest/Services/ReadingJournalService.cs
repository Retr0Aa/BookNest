using BookNest.Data;
using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services;

internal sealed class ReadingJournalService(AppDbContext dbContext)
{
    public IReadOnlyList<ReadingEntry> GetEntries(int userId) =>
        dbContext.ReadingEntries
            .AsNoTracking()
            .Include(entry => entry.Book)
            .Where(entry => entry.UserId == userId)
            .OrderBy(entry => entry.Book.Title)
            .ToList();

    public ReadingEntry? GetEntry(int userId, int entryId) =>
        dbContext.ReadingEntries
            .AsNoTracking()
            .Include(entry => entry.Book)
            .ThenInclude(book => book.Genre)
            .SingleOrDefault(entry => entry.Id == entryId && entry.UserId == userId);

    public bool Create(int userId, int bookId, string status, string notes)
    {
        if (!IsValidStatus(status) || !dbContext.Books.Any(book => book.Id == bookId))
        {
            return false;
        }

        dbContext.ReadingEntries.Add(new ReadingEntry
        {
            UserId = userId,
            BookId = bookId,
            Status = status,
            Notes = notes.Trim()
        });
        dbContext.SaveChanges();
        return true;
    }

    public bool Update(int userId, int entryId, string status, string notes)
    {
        if (!IsValidStatus(status))
        {
            return false;
        }

        var entry = dbContext.ReadingEntries
            .SingleOrDefault(item => item.Id == entryId && item.UserId == userId);
        if (entry is null)
        {
            return false;
        }

        entry.Status = status;
        entry.Notes = notes.Trim();
        dbContext.SaveChanges();
        return true;
    }

    public bool Delete(int userId, int entryId)
    {
        var entry = dbContext.ReadingEntries
            .SingleOrDefault(item => item.Id == entryId && item.UserId == userId);
        if (entry is null)
        {
            return false;
        }

        dbContext.ReadingEntries.Remove(entry);
        dbContext.SaveChanges();
        return true;
    }

    public static bool IsValidStatus(string status) =>
        Statuses.Contains(status, StringComparer.Ordinal);

    public static IReadOnlyList<string> Statuses { get; } =
        ["To Read", "Reading", "Read"];
}
