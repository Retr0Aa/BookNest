namespace BookNest.Data.Models;

public sealed class ReadingEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public required string Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}
