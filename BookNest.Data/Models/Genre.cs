namespace BookNest.Data.Models;

public sealed class Genre
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<Book> Books { get; } = new List<Book>();
}
