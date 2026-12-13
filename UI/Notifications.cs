using Spectre.Console;

namespace CinemaManager.UI;

public static class Notifications
{
    public static void Success(string message) => AnsiConsole.MarkupLine($"[green]✅  {message.EscapeMarkup()}[/]");
    public static void Error(string message) => AnsiConsole.MarkupLine($"[red]❌  {message.EscapeMarkup()}[/]");
    public static void Warning(string message) => AnsiConsole.MarkupLine($"[yellow]⚠   {message.EscapeMarkup()}[/]");
    public static void Info(string message) => AnsiConsole.MarkupLine($"[blue]ℹ   {message.EscapeMarkup()}[/]");

    public static void Pause()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Markup("[grey]Нажмите любую клавишу для продолжения...[/]");
        Console.ReadKey();
    }
}