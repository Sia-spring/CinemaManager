using CinemaManager.Models;
using Spectre.Console;

namespace CinemaManager.UI;

public static class ConsoleHelper
{
    // Вывод таблицы фильмов
    public static void PrintMoviesTable(IEnumerable<Movie> movies)
    {
        var list = movies.ToList();
        if (list.Count == 0) { Notifications.Info("Список фильмов пуст."); return; }

        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Gold1).Title("[bold gold1]🎬  Фильмы[/]");
        table.AddColumn(new TableColumn("[grey]Id[/]").Centered());
        table.AddColumn("[yellow]Название[/]");
        table.AddColumn("[yellow]Жанр[/]");
        table.AddColumn(new TableColumn("[yellow]Год[/]").Centered());

        foreach (var m in list)
            table.AddRow(m.Id.ToString(), m.Title.EscapeMarkup(), m.Genre.EscapeMarkup(), m.Year.ToString());
        AnsiConsole.Write(table);
    }

    // Вывод таблицы сеансов
    public static void PrintSessionsTable(IEnumerable<(Session Session, string MovieTitle, string HallName)> sessions)
    {
        var list = sessions.ToList();
        if (list.Count == 0) { Notifications.Info("Сеансов нет."); return; }

        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Gold1).Title("[bold gold1]📅  Расписание[/]");
        table.AddColumn(new TableColumn("[grey]Id[/]").Centered());
        table.AddColumn(new TableColumn("[yellow]Начало[/]").Centered());
        table.AddColumn("[yellow]Фильм[/]");
        table.AddColumn("[yellow]Зал[/]");
        table.AddColumn(new TableColumn("[yellow]Цена[/]").RightAligned());

        foreach (var (s, title, hall) in list.OrderBy(x => x.Session.StartTime))
            table.AddRow(s.Id.ToString(), $"{s.StartTime:dd.MM HH:mm}", title.EscapeMarkup(), hall.EscapeMarkup(), $"[gold1]{s.BasePrice:F2} ₽[/]");
        AnsiConsole.Write(table);
    }

    // Отрисовка цветной карты зала
    public static void PrintSeatMap(Hall hall, ISet<(int Row, int Seat)> occupied, int premiumRows = 2)
    {
        var premiumStart = hall.Rows - premiumRows + 1;
        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Gold1)
            .Title($"[bold gold1]Зал «{hall.Name.EscapeMarkup()}» ({hall.Rows}x{hall.SeatsPerRow})[/]");
        
        table.AddColumn(new TableColumn("[grey]Ряд[/]").Centered());
        for (var s = 1; s <= hall.SeatsPerRow; s++) table.AddColumn(new TableColumn($"[grey]{s}[/]").Centered());

        for (var row = 1; row <= hall.Rows; row++)
        {
            var isPremium = row >= premiumStart;
            var cells = new List<string> { isPremium ? $"[gold1]{row}★[/]" : $"[grey]{row}[/]" };

            for (var seat = 1; seat <= hall.SeatsPerRow; seat++)
            {
                if (occupied.Contains((row, seat))) cells.Add("[red]✖[/]");
                else if (isPremium) cells.Add("[gold1]★[/]");
                else cells.Add("[green]●[/]");
            }
            table.AddRow(cells.ToArray());
        }
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("[green]●[/] свободно    [red]✖[/] занято    [gold1]★[/] VIP");
    }
}