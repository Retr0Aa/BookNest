using BookNest.Data;

namespace BookNest;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            using var dbContext = new AppDbContextFactory().CreateDbContext(args);
            new ConsoleApplication(dbContext).Run();
            return 0;
        }
        catch (EndOfStreamException)
        {
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"BookNest could not start: {exception.Message}");
            return 1;
        }
    }
}
