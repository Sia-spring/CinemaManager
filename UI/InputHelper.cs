using System.Globalization;
using Spectre.Console;

namespace CinemaManager.UI;

public static class InputHelper
{
    public static string ReadNonEmptyString(string prompt) =>
        AnsiConsole.Prompt(new TextPrompt<string>($"[yellow]{prompt}[/]").PromptStyle("white")
            .Validate(v => string.IsNullOrWhiteSpace(v) ? ValidationResult.Error("[red]Поле не может быть пустым[/]") : ValidationResult.Success()));

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue) =>
        AnsiConsole.Prompt(new TextPrompt<int>($"[yellow]{prompt}[/]").PromptStyle("white")
            .Validate(v => v >= min && v <= max ? ValidationResult.Success() : ValidationResult.Error($"[red]Допустимо от {min} до {max}[/]")));

    public static decimal ReadDecimal(string prompt, decimal min = 0m) =>
        AnsiConsole.Prompt(new TextPrompt<decimal>($"[yellow]{prompt}[/]").PromptStyle("white")
            .Validate(v => v >= min ? ValidationResult.Success() : ValidationResult.Error($"[red]Не меньше {min}[/]")));

    public static DateTime ReadDateTime(string prompt, string format = "dd.MM.yyyy HH:mm")
    {
        while (true)
        {
            var input = AnsiConsole.Ask<string>($"[yellow]{prompt}[/] [grey]({format})[/]:");
            if (DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)) return value;
            Notifications.Error($"Неверный формат. Ожидается {format}.");
        }
    }

    public static bool ReadYesNo(string prompt) => AnsiConsole.Confirm($"[yellow]{prompt}[/]", defaultValue: false);

    public static string Select(string title, IEnumerable<string> choices) =>
        AnsiConsole.Prompt(new SelectionPrompt<string>().Title($"[yellow]{title}[/]").PageSize(15)
            .HighlightStyle(new Style(foreground: Color.Black, background: Color.Gold1)).AddChoices(choices));

    public static T SelectObject<T>(string title, IEnumerable<T> items, Func<T, string> display) where T : notnull =>
        AnsiConsole.Prompt(new SelectionPrompt<T>().Title($"[yellow]{title}[/]").PageSize(15)
            .UseConverter(display).HighlightStyle(new Style(foreground: Color.Black, background: Color.Gold1)).AddChoices(items));
}