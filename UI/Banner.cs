using Spectre.Console;

namespace CinemaManager.UI;

public static class Banner
{
    public const string TheaterName = "CINEMA STAR";

     public static void Show()
    {
        Console.Clear();
        
        // Создаем баннер
        var text = new FigletText(FigletFont.Default, TheaterName).Centered().Color(Color.Gold1);
            .Centered()
            .Color(Color.Gold1);

        // Оборачиваем его в красивую двойную рамку
        var panel = new Panel(text)
            .Border(BoxBorder.Double)
            .BorderColor(Color.Gold1)
            .Padding(1, 0, 1, 0); // Отступы внутри рамки

        AnsiConsole.Write(panel);

        AnsiConsole.Write(
            new Rule("[italic gold1]🎬  Добро пожаловать в наш кинотеатр!  🎬[/]")
                .RuleStyle("gold1")
                .Centered());

        AnsiConsole.WriteLine();
    }

    public static void ShowHeader(string section)
    {
        Console.Clear();
        AnsiConsole.Write(new Rule($"[bold gold1]🎬 CINEMA STAR  ▸  {section}[/]").RuleStyle("gold1").LeftJustified());
        AnsiConsole.WriteLine();
    }

    public static void ShowGoodbye()
    {
        Console.Clear();
        AnsiConsole.Write(new FigletText("BYE!").Centered().Color(Color.Gold1));
        AnsiConsole.Write(new Rule("[gold1]Спасибо за визит![/]").RuleStyle("gold1").Centered());
        AnsiConsole.MarkupLine("[grey]Ждём вас снова в [bold gold1]CINEMA STAR[/]!  🎬🍿[/]");
    }
}