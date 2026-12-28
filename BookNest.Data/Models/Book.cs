namespace BookNest.Data.Models;

public sealed class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;
    public ICollection<ReadingEntry> ReadingEntries { get; } = new List<ReadingEntry>();
}
