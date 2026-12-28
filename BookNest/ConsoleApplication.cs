using BookNest.Data;
using BookNest.Data.Models;
using BookNest.Services;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace BookNest;

internal sealed class ConsoleApplication
{
    private readonly AuthService _authService;
    private readonly CatalogService _catalogService;
    private readonly ReadingJournalService _journalService;
    private User? _currentUser;

    public ConsoleApplication(AppDbContext dbContext)
    {
        _authService = new AuthService(dbContext);
        _catalogService = new CatalogService(dbContext);
        _journalService = new ReadingJournalService(dbContext);
    }

    public void Run()
    {
        Console.WriteLine("Welcome to BookNest!");
        while (true)
        {
            var shouldContinue = true;
            try
            {
                shouldContinue = ShowMenu();
            }
            catch (DbUpdateException)
            {
                Console.WriteLine("The change could not be saved. Check the entered data and try again.");
            }
            catch (DbException)
            {
                Console.WriteLine("A database access error occurred.");
            }

            if (shouldContinue &&
                !Console.IsInputRedirected &&
                !Console.IsOutputRedirected)
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to continue.");
                Console.ReadKey(intercept: true);
            }

            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            if (!shouldContinue)
            {
                return;
            }
        }
    }

    private bool ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine(_currentUser is null
            ? "Mode: Guest"
            : $"Signed in as: {_currentUser.Username}");
        Console.WriteLine("1. Browse books");
        Console.WriteLine("2. Search by title");
        Console.WriteLine("3. Filter by genre");
        if (_currentUser is null)
        {
            Console.WriteLine("4. Register");
            Console.WriteLine("5. Log in");
            Console.WriteLine("0. Exit application");
        }
        else
        {
            Console.WriteLine("4. My reading entries");
            Console.WriteLine("5. View entry details");
            Console.WriteLine("6. Add a reading entry");
            Console.WriteLine("7. Edit my entry");
            Console.WriteLine("8. Delete my entry");
            Console.WriteLine("9. Log out");
            Console.WriteLine("0. Exit application");
        }

        switch (ConsoleInput.ReadInt("Select an option: "))
        {
            case 0:
                return false;
            case 1:
                ShowBooks(_catalogService.GetBooks());
                break;
            case 2:
                ShowBooks(_catalogService.GetBooks(ConsoleInput.ReadRequired("Title: ", 160)));
                break;
            case 3:
                FilterByGenre();
                break;
            case 4 when _currentUser is null:
                Register();
                break;
            case 5 when _currentUser is null:
                Login();
                break;
            case 4 when _currentUser is not null:
                ShowMyEntries();
                break;
            case 5 when _currentUser is not null:
                ShowEntryDetails();
                break;
            case 6 when _currentUser is not null:
                CreateEntry();
                break;
            case 7 when _currentUser is not null:
                UpdateEntry();
                break;
            case 8 when _currentUser is not null:
                DeleteEntry();
                break;
            case 9 when _currentUser is not null:
                _currentUser = null;
                Console.WriteLine("You have logged out.");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        return true;
    }

    private void FilterByGenre()
    {
        var genres = _catalogService.GetGenres();
        foreach (var genre in genres)
        {
            Console.WriteLine($"{genre.Id}. {genre.Name}");
        }

        var genreId = ConsoleInput.ReadInt("Genre ID: ");
        if (!genres.Any(genre => genre.Id == genreId))
        {
            Console.WriteLine("That genre does not exist.");
            return;
        }

        ShowBooks(_catalogService.GetBooks(genreId: genreId));
    }

    private static void ShowBooks(IReadOnlyList<Book> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        foreach (var book in books)
        {
            Console.WriteLine($"#{book.Id} | {book.Title} | Genre: {book.Genre.Name}");
            Console.WriteLine($"  {book.Description}");
        }
    }

    private void Register()
    {
        var username = ConsoleInput.ReadRequired("Username (3-40 characters): ", 40);
        var password = ConsoleInput.ReadPassword("Password: ");
        var confirmation = ConsoleInput.ReadPassword("Confirm password: ");
        if (password.Length == 0 || password != confirmation)
        {
            Console.WriteLine("Passwords cannot be empty and must match.");
            return;
        }

        _currentUser = _authService.Register(username, password);
        Console.WriteLine(_currentUser is null
            ? "The username is already taken or invalid."
            : $"Registration successful. Welcome, {_currentUser.Username}!");
    }

    private void Login()
    {
        var username = ConsoleInput.ReadRequired("Username: ", 40);
        var password = ConsoleInput.ReadPassword("Password: ");
        _currentUser = _authService.Login(username, password);
        Console.WriteLine(_currentUser is null
            ? "Invalid username or password."
            : $"Signed in successfully. Welcome, {_currentUser.Username}!");
    }

    private void ShowMyEntries()
    {
        var entries = _journalService.GetEntries(CurrentUserId);
        if (entries.Count == 0)
        {
            Console.WriteLine("You do not have any reading entries yet.");
            return;
        }

        foreach (var entry in entries)
        {
            PrintEntry(entry);
        }
    }

    private void ShowEntryDetails()
    {
        var entry = FindOwnedEntry();
        if (entry is null)
        {
            Console.WriteLine("The entry does not exist or does not belong to the signed-in user.");
            return;
        }

        PrintEntry(entry);
        Console.WriteLine($"Description: {entry.Book.Description}");
    }

    private void CreateEntry()
    {
        ShowBooks(_catalogService.GetBooks());
        var bookId = ConsoleInput.ReadInt("Book ID: ");
        var status = ReadStatus();
        var notes = ConsoleInput.ReadOptional("Notes (optional): ", 500);
        Console.WriteLine(_journalService.Create(CurrentUserId, bookId, status, notes)
            ? "Reading entry added."
            : "The book ID or status is invalid.");
    }

    private void UpdateEntry()
    {
        var entry = FindOwnedEntry();
        if (entry is null)
        {
            Console.WriteLine("The entry does not exist or does not belong to the signed-in user.");
            return;
        }

        var status = ReadStatus();
        var notes = ConsoleInput.ReadOptional("New notes: ", 500);
        Console.WriteLine(_journalService.Update(CurrentUserId, entry.Id, status, notes)
            ? "Reading entry updated."
            : "The entry or status is invalid.");
    }

    private void DeleteEntry()
    {
        var entry = FindOwnedEntry();
        if (entry is null)
        {
            Console.WriteLine("The entry does not exist or does not belong to the signed-in user.");
            return;
        }

        PrintEntry(entry);
        var confirmation = ConsoleInput.ReadOptional("Delete? (y/n): ", 10);
        if (confirmation.Equals("y", StringComparison.OrdinalIgnoreCase) ||
            confirmation.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine(_journalService.Delete(CurrentUserId, entry.Id)
                ? "Reading entry deleted."
                : "The entry no longer exists or does not belong to the signed-in user.");
        }
        else
        {
            Console.WriteLine("Deletion cancelled.");
        }
    }

    private ReadingEntry? FindOwnedEntry()
    {
        var entryId = ConsoleInput.ReadInt("Entry ID: ");
        return _journalService.GetEntry(CurrentUserId, entryId);
    }

    private static string ReadStatus()
    {
        for (var index = 0; index < ReadingJournalService.Statuses.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {ReadingJournalService.Statuses[index]}");
        }

        while (true)
        {
            var selection = ConsoleInput.ReadInt("Status: ");
            if (selection >= 1 && selection <= ReadingJournalService.Statuses.Count)
            {
                return ReadingJournalService.Statuses[selection - 1];
            }

            Console.WriteLine("Select one of the listed statuses.");
        }
    }

    private static void PrintEntry(ReadingEntry entry) =>
        Console.WriteLine($"#{entry.Id} | {entry.Book.Title} | Status: {entry.Status} | Notes: {entry.Notes}");

    private int CurrentUserId => _currentUser?.Id
        ?? throw new InvalidOperationException("You must be signed in to perform this action.");
}
