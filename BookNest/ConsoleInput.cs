namespace BookNest;

internal static class ConsoleInput
{
    public static string ReadRequired(string prompt, int maximumLength)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine() ?? throw new EndOfStreamException();
            value = value.Trim();
            if (value.Length is > 0 && value.Length <= maximumLength)
            {
                return value;
            }

            Console.WriteLine($"Enter a value between 1 and {maximumLength} characters.");
        }
    }

    public static string ReadOptional(string prompt, int maximumLength)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine() ?? throw new EndOfStreamException();
            if (value.Length <= maximumLength)
            {
                return value.Trim();
            }

            Console.WriteLine($"Text must be no longer than {maximumLength} characters.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine() ?? throw new EndOfStreamException();
            if (int.TryParse(value, out var number))
            {
                return number;
            }

            Console.WriteLine("Enter a whole number.");
        }
    }

    public static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        if (Console.IsInputRedirected)
        {
            return Console.ReadLine() ?? throw new EndOfStreamException();
        }

        var password = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }
    }
}
