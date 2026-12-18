using System.Globalization;

partial class Program
{
    /// <summary>
    /// Configures the console for the specified culture.
    /// </summary>
    /// <param name="culture">The culture to use.</param>
    /// <param name="useComputerCulture">Indicates whether to use the computer's culture.</param>
    private static void ConfigureConsole(string culture = "en-US",
        bool useComputerCulture = false)
    {
        // To enable Unicode characters like Euro symbol in the console.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (!useComputerCulture)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        }
        Console.WriteLine($"CurrentCulture: {CultureInfo.CurrentCulture.DisplayName}");
    }

    private static void WriteLineInColor(string text, ConsoleColor color)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previousColor;
    }

    private static void SectionTitle(string title)
    {
        WriteLineInColor($"*** {title} ***", ConsoleColor.DarkYellow);
    }

    private static void Fail(string message)
    {
        WriteLineInColor($"*** FAIL: {message} ***", ConsoleColor.Red);
    }

    private static void Info(string message)
    {
        WriteLineInColor($"Info > {message}", ConsoleColor.Cyan);
    }


}