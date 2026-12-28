namespace BookNest.Data.Models;

public sealed class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public bool IsAdmin { get; set; }
    public ICollection<ReadingEntry> ReadingEntries { get; } = new List<ReadingEntry>();
}
