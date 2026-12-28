using System.Data.Common;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using BookNest.Data;
using BookNest.Data.Models;
using BookNest.Services;
using Microsoft.EntityFrameworkCore;

namespace BookNest;

internal sealed class MainWindow : Window
{
    private readonly StackPanel _page = new() { Spacing = 18 };
    private readonly TextBlock _status = new()
    {
        Text = "Browse the collection or sign in to start your reading journal.",
        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
        Foreground = ColorBrush("#334155")
    };
    private readonly TextBlock _identity = new()
    {
        Foreground = ColorBrush("#FFFFFF"),
        TextWrapping = Avalonia.Media.TextWrapping.Wrap
    };
    private readonly Button _journalNavigation = new() { Content = "My journal", IsVisible = false };
    private readonly Button _loginNavigation = new() { Content = "Sign in" };
    private readonly Button _registerNavigation = new() { Content = "Create account" };
    private readonly Button _signOutNavigation = new() { Content = "Sign out", IsVisible = false };
    private readonly Button _adminNavigation = new() { Content = "Admin panel", IsVisible = false };
    private readonly AppDbContext? _dbContext;
    private readonly AuthService? _authService;
    private readonly CatalogService? _catalogService;
    private readonly ReadingJournalService? _journalService;
    private readonly AdminCatalogService? _adminCatalogService;
    private User? _currentUser;

    public MainWindow()
    {
        Title = "BookNest - Reading Journal";
        Width = 1000;
        Height = 760;
        MinWidth = 720;
        MinHeight = 560;

        try
        {
            var contextFactory = new AppDbContextFactory();
            var configuration = contextFactory.LoadConfiguration();
            _dbContext = contextFactory.CreateDbContext([]);
            _authService = new AuthService(_dbContext);
            _catalogService = new CatalogService(_dbContext);
            _journalService = new ReadingJournalService(_dbContext);
            _adminCatalogService = new AdminCatalogService(_dbContext);
            Closed += (_, _) => _dbContext.Dispose();
            if (new AdminAccountBootstrapper(_dbContext, configuration).EnsureConfiguredAdmin())
            {
                _status.Text = "Initial administrator account created from configured User Secrets.";
            }
        }
        catch (InvalidOperationException exception)
        {
            _status.Text = exception.Message;
        }
        catch (DbUpdateException exception)
        {
            _status.Text = $"Could not create the configured administrator: {exception.GetBaseException().Message}";
        }
        catch (DbException exception)
        {
            _status.Text = $"Database error during administrator setup: {exception.Message}";
        }

        Content = BuildLayout();
        UpdateNavigation();
        ShowCatalog();
    }

    private Control BuildLayout()
    {
        var navigation = new StackPanel { Spacing = 8 };
        navigation.Children.Add(StyleNavigationButton(
            CreateNavigationButton("▤   Browse catalog", () => ShowCatalog())));
        _journalNavigation.Click += (_, _) => ShowJournal();
        navigation.Children.Add(StyleNavigationButton(_journalNavigation));
        _adminNavigation.Click += (_, _) => ShowAdminPanel();
        navigation.Children.Add(StyleNavigationButton(_adminNavigation));

        var accountNavigation = new StackPanel { Spacing = 8 };
        _loginNavigation.Click += (_, _) => ShowAuthentication(register: false);
        accountNavigation.Children.Add(StyleNavigationButton(_loginNavigation));
        _registerNavigation.Click += (_, _) => ShowAuthentication(register: true);
        accountNavigation.Children.Add(StyleNavigationButton(_registerNavigation));
        _signOutNavigation.Click += (_, _) => SignOut();
        accountNavigation.Children.Add(StyleNavigationButton(_signOutNavigation));

        var sidebarContent = new StackPanel { Spacing = 22 };
        sidebarContent.Children.Add(new StackPanel
        {
            Spacing = 4,
            Children =
            {
                new TextBlock
                {
                    Text = "BOOKNEST",
                    FontSize = 24,
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = ColorBrush("#FFFFFF")
                }
            }
        });
        sidebarContent.Children.Add(new TextBlock
        {
            Text = "LIBRARY",
            FontSize = 11,
            FontWeight = Avalonia.Media.FontWeight.Bold,
            Foreground = ColorBrush("#91A3C4")
        });
        sidebarContent.Children.Add(navigation);
        sidebarContent.Children.Add(new Border
        {
            Height = 1,
            Background = ColorBrush("#344563"),
            Margin = new Thickness(0, 4)
        });
        sidebarContent.Children.Add(new TextBlock
        {
            Text = "ACCOUNT",
            FontSize = 11,
            FontWeight = Avalonia.Media.FontWeight.Bold,
            Foreground = ColorBrush("#91A3C4")
        });
        sidebarContent.Children.Add(accountNavigation);
        sidebarContent.Children.Add(new Border
        {
            Margin = new Thickness(0, 12, 0, 0),
            Padding = new Thickness(12),
            CornerRadius = new CornerRadius(10),
            Background = ColorBrush("#243A5C"),
            Child = _identity
        });

        var sidebar = new Border
        {
            Width = 250,
            Padding = new Thickness(20, 26),
            Background = ColorBrush("#182844"),
            Child = sidebarContent
        };
        DockPanel.SetDock(sidebar, Dock.Left);

        var mainArea = new DockPanel();
        var topBar = new Border
        {
            Padding = new Thickness(30, 18),
            Background = ColorBrush("#FFFFFF"),
            BorderBrush = ColorBrush("#E6EAF1"),
            BorderThickness = new Thickness(0, 0, 0, 1),
            Child = new StackPanel
            {
                Spacing = 3,
                Children =
                {
                    new TextBlock
                    {
                        Text = "YOUR PERSONAL LIBRARY",
                        FontSize = 11,
                        FontWeight = Avalonia.Media.FontWeight.Bold,
                        Foreground = ColorBrush("#718096")
                    },
                    new TextBlock
                    {
                        Text = "Discover, collect, and remember",
                        FontSize = 18,
                        FontWeight = Avalonia.Media.FontWeight.SemiBold,
                        Foreground = ColorBrush("#1E293B")
                    }
                }
            }
        };
        DockPanel.SetDock(topBar, Dock.Top);
        mainArea.Children.Add(topBar);
        var statusPanel = new Border
        {
            Margin = new Thickness(28, 18, 28, 0),
            Padding = new Thickness(14, 10),
            CornerRadius = new CornerRadius(9),
            Background = ColorBrush("#EEF3FF"),
            Child = _status
        };
        DockPanel.SetDock(statusPanel, Dock.Top);
        mainArea.Children.Add(statusPanel);
        mainArea.Children.Add(new ScrollViewer
        {
            Content = _page,
            Margin = new Thickness(28)
        });

        var layout = new DockPanel { Background = ColorBrush("#F4F6FA") };
        layout.Children.Add(sidebar);
        layout.Children.Add(mainArea);
        return layout;
    }

    private void ShowCatalog(string? search = null, int? genreId = null)
    {
        _page.Children.Clear();
        AddPageTitle(
            "Find your next favorite book",
            "Explore the collection and keep the stories you want to remember.");
        if (_catalogService is null)
        {
            _page.Children.Add(new TextBlock { Text = "Configure a database connection to browse the catalog." });
            return;
        }

        IReadOnlyList<Genre> genres = [];
        IReadOnlyList<Book> books = [];
        if (!RunDataAction(() =>
        {
            genres = Catalog.GetGenres();
            books = Catalog.GetBooks(search, genreId);
        }))
        {
            return;
        }

        var stats = new WrapPanel();
        stats.Children.Add(CreateMetric(books.Count.ToString(), "BOOKS SHOWN", "#4F46E5"));
        stats.Children.Add(CreateMetric(genres.Count.ToString(), "GENRES", "#0F766E"));
        stats.Children.Add(CreateMetric(_currentUser is null ? "Guest" : "Ready", "YOUR LIBRARY", "#C2410C"));
        _page.Children.Add(stats);

        var genreChoices = new List<GenreChoice> { new(null, "All genres") };
        genreChoices.AddRange(genres.Select(genre => new GenreChoice(genre.Id, genre.Name)));
        var genreFilter = new ComboBox
        {
            Width = 220,
            ItemsSource = genreChoices,
            SelectedItem = genreChoices.FirstOrDefault(choice => choice.GenreId == genreId),
            Margin = new Thickness(4)
        };
        var searchBox = new TextBox
        {
            Width = 300,
            PlaceholderText = "Search book titles",
            Text = search ?? string.Empty,
            Margin = new Thickness(4),
            Padding = new Thickness(12, 9)
        };
        var filterFields = new WrapPanel();
        filterFields.Children.Add(searchBox);
        filterFields.Children.Add(genreFilter);
        filterFields.Children.Add(CreatePrimaryButton("Search books", () =>
        {
            var selection = genreFilter.SelectedItem as GenreChoice;
            ShowCatalog(searchBox.Text, selection?.GenreId);
        }));
        var filterPanel = new StackPanel { Spacing = 10 };
        filterPanel.Children.Add(new TextBlock
        {
            Text = "Narrow your search",
            FontSize = 17,
            FontWeight = Avalonia.Media.FontWeight.SemiBold
        });
        filterPanel.Children.Add(filterFields);
        _page.Children.Add(CreateSurface(filterPanel));

        if (books.Count == 0)
        {
            _page.Children.Add(CreateSurface(new TextBlock
            {
                Text = "No books match those filters. Try another title or genre.",
                TextWrapping = Avalonia.Media.TextWrapping.Wrap
            }));
            return;
        }

        foreach (var book in books)
        {
            var details = new StackPanel { Spacing = 6 };
            var title = new TextBlock
            {
                Text = book.Title,
                FontSize = 19,
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = ColorBrush("#1E293B")
            };
            details.Children.Add(title);
            details.Children.Add(CreateBadge(book.Genre.Name));
            details.Children.Add(new TextBlock
            {
                Text = book.Description,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Foreground = ColorBrush("#64748B")
            });
            if (_currentUser is not null)
            {
                details.Children.Add(CreatePrimaryButton("Add to my journal", () => ShowEntryEditor(book.Id)));
            }

            var cover = new Border
            {
                Width = 70,
                Height = 96,
                CornerRadius = new CornerRadius(10),
                Background = ColorBrush("#E8EAFE"),
                Child = new TextBlock
                {
                    Text = book.Title[..1].ToUpperInvariant(),
                    FontSize = 36,
                    FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = ColorBrush("#4F46E5"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            var cardContent = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("88,*"),
                Children = { cover, details }
            };
            Grid.SetColumn(details, 1);
            _page.Children.Add(CreateSurface(cardContent));
        }
    }

    private void ShowAuthentication(bool register)
    {
        _page.Children.Clear();
        AddPageTitle(
            register ? "Create your account" : "Welcome back",
            register
                ? "A personal reading journal is just a few details away."
                : "Sign in to pick up where your reading left off.");

        var username = new TextBox
        {
            Width = 380,
            MaxLength = 40,
            PlaceholderText = "Username"
        };
        var password = new TextBox
        {
            Width = 380,
            PasswordChar = '*',
            PlaceholderText = "Password"
        };
        var confirmation = new TextBox
        {
            Width = 380,
            PasswordChar = '*',
            PlaceholderText = "Confirm password"
        };
        var form = new StackPanel { Spacing = 12 };
        form.Children.Add(new TextBlock { Text = "Your account", FontSize = 18, FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(username);
        form.Children.Add(password);
        if (register)
        {
            form.Children.Add(confirmation);
        }

        form.Children.Add(CreatePrimaryButton(register ? "Create account" : "Sign in", () =>
        {
            if (string.IsNullOrWhiteSpace(username.Text) ||
                string.IsNullOrWhiteSpace(password.Text) ||
                (register && password.Text != confirmation.Text))
            {
                SetStatus(register
                    ? "Enter a username and matching, non-empty passwords."
                    : "Enter both your username and password.");
                return;
            }

            RunDataAction(() =>
            {
                var user = register
                    ? Auth.Register(username.Text, password.Text)
                    : Auth.Login(username.Text, password.Text);
                if (user is null)
                {
                    SetStatus(register
                        ? "That username is already taken or invalid."
                        : "Invalid username or password.");
                    return;
                }

                _currentUser = user;
                UpdateNavigation();
                SetStatus(register ? "Account created." : "Signed in.");
                ShowCatalog();
            });
        }));
        _page.Children.Add(CreateSurface(form));
    }

    private void ShowJournal()
    {
        if (_currentUser is null)
        {
            ShowAuthentication(register: false);
            return;
        }

        _page.Children.Clear();
        AddPageTitle("Your reading journal", "Track what you plan to read, what you are reading, and what you have finished.");

        IReadOnlyList<ReadingEntry> entries = [];
        if (!RunDataAction(() => entries = Journal.GetEntries(CurrentUserId)))
        {
            return;
        }
        if (_journalService is null)
        {
            return;
        }

        var journalHeader = new WrapPanel();
        journalHeader.Children.Add(CreateMetric(entries.Count.ToString(), "ENTRIES", "#4F46E5"));
        journalHeader.Children.Add(CreateMetric(
            entries.Count(entry => entry.Status == "Read").ToString(),
            "FINISHED",
            "#0F766E"));
        journalHeader.Children.Add(CreatePrimaryButton("＋  New reading entry", () => ShowEntryEditor()));
        _page.Children.Add(journalHeader);

        if (entries.Count == 0)
        {
            _page.Children.Add(CreateSurface(new TextBlock
            {
                Text = "Your journal is empty. Add a book from the catalog to get started.",
                TextWrapping = Avalonia.Media.TextWrapping.Wrap
            }));
            return;
        }

        foreach (var entry in entries)
        {
            var card = new StackPanel { Spacing = 7 };
            card.Children.Add(new TextBlock
            {
                Text = entry.Book.Title,
                FontSize = 19,
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = ColorBrush("#1E293B")
            });
            card.Children.Add(CreateBadge(entry.Status));
            card.Children.Add(new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(entry.Notes) ? "No notes." : entry.Notes,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Foreground = ColorBrush("#64748B")
            });
            var actions = new WrapPanel();
            actions.Children.Add(CreateButton("Details", () => ShowEntryDetails(entry.Id)));
            actions.Children.Add(CreateButton("Edit", () => ShowEntryEditor(entryId: entry.Id)));
            actions.Children.Add(CreateButton("Delete", () => ConfirmDelete(entry.Id)));
            card.Children.Add(actions);
            _page.Children.Add(CreateSurface(card));
        }
    }

    private void ShowEntryDetails(int entryId)
    {
        ReadingEntry? entry = null;
        if (!RunDataAction(() => entry = Journal.GetEntry(CurrentUserId, entryId)))
        {
            return;
        }

        _page.Children.Clear();
        AddPageTitle("A moment in your reading journey", "Your note and the book details for this entry.");
        if (entry is null)
        {
            SetStatus("The entry does not exist or does not belong to your account.");
            return;
        }

        var details = new StackPanel { Spacing = 12 };
        details.Children.Add(new TextBlock
        {
            Text = entry.Book.Title,
            FontSize = 22,
            FontWeight = Avalonia.Media.FontWeight.SemiBold
        });
        details.Children.Add(CreateBadge($"{entry.Book.Genre.Name}  ·  {entry.Status}"));
        details.Children.Add(new TextBlock
        {
            Text = string.IsNullOrWhiteSpace(entry.Notes) ? "No notes." : entry.Notes,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        });
        details.Children.Add(new TextBlock
        {
            Text = entry.Book.Description,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        });
        _page.Children.Add(CreateSurface(details));
        _page.Children.Add(CreateButton("Back to my journal", ShowJournal));
    }

    private void ShowEntryEditor(int? bookId = null, int? entryId = null)
    {
        if (_currentUser is null)
        {
            ShowAuthentication(register: false);
            return;
        }

        ReadingEntry? entry = null;
        if (entryId.HasValue &&
            !RunDataAction(() => entry = Journal.GetEntry(CurrentUserId, entryId.Value)))
        {
            return;
        }

        if (entryId.HasValue && entry is null)
        {
            SetStatus("The entry does not exist or does not belong to your account.");
            ShowJournal();
            return;
        }

        IReadOnlyList<Book> books = [];
        if (!RunDataAction(() => books = Catalog.GetBooks()))
        {
            return;
        }
        var bookChoices = books.Select(book => new BookChoice(book)).ToList();
        _page.Children.Clear();
        AddPageTitle(
            entry is null ? "Add to your journal" : "Edit journal entry",
            "Choose a reading status and leave yourself a note for later.");

        var bookPicker = new ComboBox
        {
            Width = 420,
            ItemsSource = bookChoices,
            SelectedItem = bookChoices.FirstOrDefault(choice => choice.Book.Id == (entry?.BookId ?? bookId))
        };
        if (entry is not null)
        {
            bookPicker.IsEnabled = false;
        }

        var statusPicker = new ComboBox
        {
            Width = 240,
            ItemsSource = ReadingJournalService.Statuses,
            SelectedItem = entry?.Status ?? ReadingJournalService.Statuses[0]
        };
        var notes = new TextBox
        {
            Width = 520,
            Height = 120,
            MaxLength = 500,
            AcceptsReturn = true,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            PlaceholderText = "Notes (optional)",
            Text = entry?.Notes ?? string.Empty
        };
        var form = new StackPanel { Spacing = 10 };
        form.Children.Add(new TextBlock { Text = "Book", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(bookPicker);
        form.Children.Add(new TextBlock { Text = "Reading status", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(statusPicker);
        form.Children.Add(new TextBlock { Text = "Notes", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(notes);
        form.Children.Add(CreatePrimaryButton("Save entry", () =>
        {
            if (statusPicker.SelectedItem is not string status)
            {
                SetStatus("Select a reading status.");
                return;
            }

            RunDataAction(() =>
            {
                var saved = entry is null
                    ? bookPicker.SelectedItem is BookChoice choice &&
                      Journal.Create(CurrentUserId, choice.Book.Id, status, notes.Text ?? string.Empty)
                    : Journal.Update(CurrentUserId, entry.Id, status, notes.Text ?? string.Empty);
                if (!saved)
                {
                    SetStatus("Select a valid book and status.");
                    return;
                }

                SetStatus(entry is null ? "Reading entry created." : "Reading entry updated.");
                ShowJournal();
            });
        }));
        form.Children.Add(CreateButton("Cancel", ShowJournal));
        _page.Children.Add(CreateSurface(form));
    }

    private async void ConfirmDelete(int entryId)
    {
        if (!await ConfirmAction("Delete reading entry", "Delete this reading entry?"))
        {
            return;
        }

        RunDataAction(() =>
        {
            if (!Journal.Delete(CurrentUserId, entryId))
            {
                SetStatus("The entry does not exist or does not belong to your account.");
                return;
            }

            SetStatus("Reading entry deleted.");
            ShowJournal();
        });
    }

    private void ShowAdminPanel(int selectedTab = 0)
    {
        if (!RequireAdmin())
        {
            return;
        }

        _page.Children.Clear();
        AddPageTitle("Library management", "Keep the public catalog organized and up to date.");
        var tabs = new TabControl
        {
            MinHeight = 440,
            Items =
            {
                new TabItem
                {
                    Header = CreateTabHeader("Books"),
                    Content = BuildAdminBooksTab()
                },
                new TabItem
                {
                    Header = CreateTabHeader("Genres"),
                    Content = BuildAdminGenresTab()
                }
            },
            SelectedIndex = selectedTab
        };
        _page.Children.Add(tabs);
    }

    private Control BuildAdminBooksTab()
    {
        var content = new StackPanel { Spacing = 14, Margin = new Thickness(8, 16) };
        content.Children.Add(CreatePrimaryButton("＋  Add a book", () => ShowAdminBookEditor()));

        IReadOnlyList<Book> books = [];
        if (!RunDataAction(() => books = Catalog.GetBooks()))
        {
            return content;
        }

        content.Children.Add(CreateMetric(books.Count.ToString(), "BOOKS IN CATALOG", "#4F46E5"));
        foreach (var book in books)
        {
            var card = new StackPanel { Spacing = 6 };
            card.Children.Add(new TextBlock
            {
                Text = book.Title,
                FontSize = 19,
                FontWeight = Avalonia.Media.FontWeight.SemiBold
            });
            card.Children.Add(new TextBlock { Text = $"Genre: {book.Genre.Name}" });
            card.Children.Add(new TextBlock
            {
                Text = book.Description,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Foreground = ColorBrush("#64748B")
            });
            var actions = new WrapPanel();
            actions.Children.Add(CreateButton("Edit", () => ShowAdminBookEditor(book.Id)));
            actions.Children.Add(CreateButton("Delete", () => ConfirmDeleteBook(book.Id)));
            card.Children.Add(actions);
            content.Children.Add(CreateSurface(card));
        }

        return content;
    }

    private Control BuildAdminGenresTab()
    {
        var content = new StackPanel { Spacing = 14, Margin = new Thickness(8, 16) };
        content.Children.Add(CreatePrimaryButton("＋  Add a genre", () => ShowAdminGenreEditor()));

        IReadOnlyList<Genre> genres = [];
        IReadOnlyList<Book> books = [];
        if (!RunDataAction(() =>
        {
            genres = Catalog.GetGenres();
            books = Catalog.GetBooks();
        }))
        {
            return content;
        }

        content.Children.Add(CreateMetric(genres.Count.ToString(), "GENRES IN CATALOG", "#0F766E"));
        foreach (var genre in genres)
        {
            var card = new StackPanel { Spacing = 6 };
            card.Children.Add(new TextBlock
            {
                Text = genre.Name,
                FontSize = 19,
                FontWeight = Avalonia.Media.FontWeight.SemiBold
            });
            card.Children.Add(new TextBlock
            {
                Text = $"{books.Count(book => book.GenreId == genre.Id)} books"
            });
            var actions = new WrapPanel();
            actions.Children.Add(CreateButton("Edit", () => ShowAdminGenreEditor(genre.Id)));
            actions.Children.Add(CreateButton("Delete", () => ConfirmDeleteGenre(genre.Id)));
            card.Children.Add(actions);
            content.Children.Add(CreateSurface(card));
        }

        return content;
    }

    private void ShowAdminBooks() => ShowAdminPanel(0);

    private void ShowAdminGenres() => ShowAdminPanel(1);

    private void ShowAdminBookEditor(int? bookId = null)
    {
        if (!RequireAdmin())
        {
            return;
        }

        IReadOnlyList<Book> books = [];
        IReadOnlyList<Genre> genres = [];
        if (!RunDataAction(() =>
        {
            books = Catalog.GetBooks();
            genres = Catalog.GetGenres();
        }))
        {
            return;
        }

        var book = bookId.HasValue ? books.SingleOrDefault(item => item.Id == bookId.Value) : null;
        if (bookId.HasValue && book is null)
        {
            SetStatus("The selected book no longer exists.");
            ShowAdminBooks();
            return;
        }

        _page.Children.Clear();
        AddPageTitle(
            book is null ? "Add a book" : "Edit book details",
            "Curate a title, description, and genre for the shared catalog.");
        var title = new TextBox
        {
            MaxLength = 160,
            MaxWidth = 680,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            PlaceholderText = "Title",
            Text = book?.Title ?? string.Empty,
            Padding = new Thickness(12, 9)
        };
        var description = new TextBox
        {
            Height = 120,
            MaxLength = 1000,
            MaxWidth = 680,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            AcceptsReturn = true,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            PlaceholderText = "Description",
            Text = book?.Description ?? string.Empty,
            Padding = new Thickness(12, 9)
        };
        var choices = genres.Select(genre => new GenreChoice(genre.Id, genre.Name)).ToList();
        var genre = new ComboBox
        {
            MaxWidth = 420,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            ItemsSource = choices,
            SelectedItem = choices.FirstOrDefault(choice => choice.GenreId == book?.GenreId),
            Margin = new Thickness(4)
        };
        var form = new StackPanel { Spacing = 10 };
        form.Children.Add(new TextBlock { Text = "Title", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(title);
        form.Children.Add(new TextBlock { Text = "Description", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(description);
        form.Children.Add(new TextBlock { Text = "Genre", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(genre);
        form.Children.Add(CreatePrimaryButton("Save book", () =>
        {
            if (genre.SelectedItem is not GenreChoice selectedGenre)
            {
                SetStatus("Select a genre.");
                return;
            }

            RunDataAction(() =>
            {
                var saved = book is null
                    ? AdminCatalog.CreateBook(CurrentAdmin, title.Text ?? string.Empty, description.Text ?? string.Empty, selectedGenre.GenreId!.Value)
                    : AdminCatalog.UpdateBook(CurrentAdmin, book.Id, title.Text ?? string.Empty, description.Text ?? string.Empty, selectedGenre.GenreId!.Value);
                if (!saved)
                {
                    SetStatus("Enter a title and description and select a valid genre.");
                    return;
                }

                SetStatus(book is null ? "Book created." : "Book updated.");
                ShowAdminBooks();
            });
        }));
        form.Children.Add(CreateButton("Cancel", ShowAdminBooks));
        _page.Children.Add(CreateSurface(form));
    }

    private void ShowAdminGenreEditor(int? genreId = null)
    {
        if (!RequireAdmin())
        {
            return;
        }

        IReadOnlyList<Genre> genres = [];
        if (!RunDataAction(() => genres = Catalog.GetGenres()))
        {
            return;
        }

        var genre = genreId.HasValue ? genres.SingleOrDefault(item => item.Id == genreId.Value) : null;
        if (genreId.HasValue && genre is null)
        {
            SetStatus("The selected genre no longer exists.");
            ShowAdminGenres();
            return;
        }

        _page.Children.Clear();
        AddPageTitle(
            genre is null ? "Add a genre" : "Edit genre",
            "Genres make the catalog easier to browse.");
        var name = new TextBox
        {
            MaxLength = 80,
            MaxWidth = 520,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            PlaceholderText = "Genre name",
            Text = genre?.Name ?? string.Empty,
            Padding = new Thickness(12, 9)
        };
        var form = new StackPanel { Spacing = 10 };
        form.Children.Add(new TextBlock { Text = "Genre name", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        form.Children.Add(name);
        form.Children.Add(CreatePrimaryButton("Save genre", () =>
        {
            RunDataAction(() =>
            {
                var saved = genre is null
                    ? AdminCatalog.CreateGenre(CurrentAdmin, name.Text ?? string.Empty)
                    : AdminCatalog.UpdateGenre(CurrentAdmin, genre.Id, name.Text ?? string.Empty);
                if (!saved)
                {
                    SetStatus("Enter a genre name of up to 80 characters.");
                    return;
                }

                SetStatus(genre is null ? "Genre created." : "Genre updated.");
                ShowAdminGenres();
            });
        }));
        form.Children.Add(CreateButton("Cancel", ShowAdminGenres));
        _page.Children.Add(CreateSurface(form));
    }

    private async void ConfirmDeleteBook(int bookId)
    {
        if (!await ConfirmAction("Delete book", "Delete this book? Reading journal entries that reference it will prevent deletion."))
        {
            return;
        }

        RunDataAction(() =>
        {
            if (!AdminCatalog.DeleteBook(CurrentAdmin, bookId))
            {
                SetStatus("The book no longer exists.");
                return;
            }

            SetStatus("Book deleted.");
            ShowAdminBooks();
        });
    }

    private async void ConfirmDeleteGenre(int genreId)
    {
        if (!await ConfirmAction("Delete genre", "Delete this genre? Genres containing books cannot be deleted."))
        {
            return;
        }

        RunDataAction(() =>
        {
            if (!AdminCatalog.DeleteGenre(CurrentAdmin, genreId))
            {
                SetStatus("The genre no longer exists.");
                return;
            }

            SetStatus("Genre deleted.");
            ShowAdminGenres();
        });
    }

    private async Task<bool> ConfirmAction(string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 420,
            Height = 180,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var deleteButton = CreateButton("Confirm", () => dialog.Close(true));
        var cancelButton = CreateButton("Cancel", () => dialog.Close(false));
        dialog.Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 16,
            Children =
            {
                new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                new WrapPanel { Children = { deleteButton, cancelButton } }
            }
        };

        return await dialog.ShowDialog<bool>(this);
    }

    private bool RequireAdmin()
    {
        if (_currentUser?.IsAdmin == true)
        {
            return true;
        }

        SetStatus("Administrator access is required.");
        ShowCatalog();
        return false;
    }

    private void SignOut()
    {
        if (_currentUser is null)
        {
            return;
        }

        _currentUser = null;
        UpdateNavigation();
        SetStatus("Signed out.");
        ShowCatalog();
    }

    private void UpdateNavigation()
    {
        _identity.Text = _currentUser is null ? "Browsing as guest" : $"Signed in as {_currentUser.Username}";
        _journalNavigation.IsVisible = _currentUser is not null;
        _loginNavigation.IsVisible = _currentUser is null;
        _registerNavigation.IsVisible = _currentUser is null;
        _signOutNavigation.IsVisible = _currentUser is not null;
        _adminNavigation.IsVisible = _currentUser?.IsAdmin == true;
    }

    private void AddPageTitle(string title, string? subtitle = null)
    {
        var heading = new StackPanel { Spacing = 5 };
        heading.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 29,
            FontWeight = Avalonia.Media.FontWeight.Bold,
            Foreground = ColorBrush("#1E293B")
        });
        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            heading.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 14,
                Foreground = ColorBrush("#64748B"),
                TextWrapping = Avalonia.Media.TextWrapping.Wrap
            });
        }

        _page.Children.Add(heading);
    }

    private void SetStatus(string message) => _status.Text = message;

    private static Button CreateButton(string label, Action action, bool primary = false)
    {
        var background = ColorBrush(primary ? "#4F46E5" : "#F8FAFC");
        var foreground = ColorBrush(primary ? "#FFFFFF" : "#334155");
        var button = new Button
        {
            Content = label,
            Margin = new Thickness(4),
            Padding = new Thickness(14, 8),
            Background = background,
            Foreground = foreground,
            BorderBrush = ColorBrush(primary ? "#4F46E5" : "#DCE3EF"),
            BorderThickness = new Thickness(1)
        };
        button.PointerEntered += (_, _) =>
        {
            button.Background = ColorBrush(primary ? "#3730A3" : "#E8EDF5");
            button.Foreground = ColorBrush(primary ? "#FFFFFF" : "#1E293B");
        };
        button.PointerExited += (_, _) =>
        {
            button.Background = background;
            button.Foreground = foreground;
        };
        button.Click += (_, _) => action();
        return button;
    }

    private static Button CreatePrimaryButton(string label, Action action) =>
        CreateButton(label, action, primary: true);

    private static Button CreateNavigationButton(string label, Action action)
    {
        var button = new Button
        {
            Content = label,
            Padding = new Thickness(12, 10),
            Background = ColorBrush("#182844"),
            Foreground = ColorBrush("#E6EDF7"),
            BorderThickness = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Left,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        button.Click += (_, _) => action();
        return button;
    }

    private static Button StyleNavigationButton(Button button)
    {
        var normal = ColorBrush("#182844");
        button.Padding = new Thickness(12, 10);
        button.Background = normal;
        button.Foreground = ColorBrush("#E6EDF7");
        button.BorderThickness = new Thickness(0);
        button.HorizontalContentAlignment = HorizontalAlignment.Left;
        button.HorizontalAlignment = HorizontalAlignment.Stretch;
        button.PointerEntered += (_, _) => button.Background = ColorBrush("#2A3F60");
        button.PointerExited += (_, _) => button.Background = normal;
        return button;
    }

    private static TextBlock CreateTabHeader(string title) =>
        new()
        {
            Text = title,
            FontWeight = Avalonia.Media.FontWeight.SemiBold,
            Foreground = ColorBrush("#334155"),
            Margin = new Thickness(8, 2)
        };

    private static Border CreateSurface(Control content) =>
        new()
        {
            Padding = new Thickness(18),
            Background = ColorBrush("#FFFFFF"),
            BorderBrush = ColorBrush("#E3E8F0"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14),
            Child = content
        };

    private static Border CreateBadge(string text) =>
        new()
        {
            Padding = new Thickness(9, 4),
            CornerRadius = new CornerRadius(8),
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = ColorBrush("#EEF2FF"),
            Child = new TextBlock
            {
                Text = text,
                FontSize = 12,
                FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = ColorBrush("#4338CA")
            }
        };

    private static Border CreateMetric(string value, string label, string accent) =>
        new()
        {
            Width = 170,
            Margin = new Thickness(0, 0, 10, 4),
            Padding = new Thickness(16, 12),
            Background = ColorBrush("#FFFFFF"),
            BorderBrush = ColorBrush("#E3E8F0"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new TextBlock
                    {
                        Text = value,
                        FontSize = 22,
                        FontWeight = Avalonia.Media.FontWeight.Bold,
                        Foreground = ColorBrush(accent)
                    },
                    new TextBlock
                    {
                        Text = label,
                        FontSize = 10,
                        FontWeight = Avalonia.Media.FontWeight.Bold,
                        Foreground = ColorBrush("#718096")
                    }
                }
            }
        };

    private static SolidColorBrush ColorBrush(string value) =>
        new(Avalonia.Media.Color.Parse(value));

    private bool RunDataAction(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (DbUpdateException exception)
        {
            SetStatus($"The database could not save the change: {exception.GetBaseException().Message}");
        }
        catch (DbException exception)
        {
            SetStatus($"Database error: {exception.Message}");
        }
        catch (InvalidOperationException exception)
        {
            SetStatus(exception.Message);
        }
        catch (UnauthorizedAccessException exception)
        {
            SetStatus(exception.Message);
        }

        return false;
    }

    private AuthService Auth => _authService
        ?? throw new InvalidOperationException(_status.Text);

    private CatalogService Catalog => _catalogService
        ?? throw new InvalidOperationException(_status.Text);

    private ReadingJournalService Journal => _journalService
        ?? throw new InvalidOperationException(_status.Text);

    private AdminCatalogService AdminCatalog => _adminCatalogService
        ?? throw new InvalidOperationException(_status.Text);

    private User CurrentAdmin => _currentUser is { IsAdmin: true } user
        ? user
        : throw new UnauthorizedAccessException("Administrator access is required.");

    private int CurrentUserId => _currentUser?.Id
        ?? throw new InvalidOperationException("Sign in to use your reading journal.");

    private sealed record GenreChoice(int? GenreId, string Name)
    {
        public override string ToString() => Name;
    }

    private sealed record BookChoice(Book Book)
    {
        public override string ToString() => Book.Title;
    }
}
