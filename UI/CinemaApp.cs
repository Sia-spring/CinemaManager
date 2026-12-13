using CinemaManager.Exceptions;
using CinemaManager.Models;
using CinemaManager.Services;
using Spectre.Console;

namespace CinemaManager.UI;

public class CinemaApp
{
    private readonly MovieService _movies;
    private readonly HallService _halls;
    private readonly SessionService _sessions;
    private readonly TicketService _tickets;

    public CinemaApp(MovieService movies, HallService halls, SessionService sessions, TicketService tickets)
    {
        _movies = movies; _halls = halls; _sessions = sessions; _tickets = tickets;
    }

     public void Run()
    {
        Banner.Show();
        
        while (true)
        {
            try
            {
                // стиль оформления
                AnsiConsole.WriteLine();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold gold1]👉 Выберите раздел:[/]")
                        .PageSize(10)
                        .AddChoices(new[] { "🎬 Фильмы", "📅 Сеансы", "🎫 Билеты", "🚪 Выход" })
                        .HighlightStyle(new Style(foreground: Color.Black, background: Color.Orange1)) //фон ярче
                );

                switch (choice)
                {
                    case "🎬 Фильмы": MoviesMenu(); break;
                    case "📅 Сеансы": SessionsMenu(); break;
                    case "🎫 Билеты": TicketsMenu(); break;
                    case "🚪 Выход": Banner.ShowGoodbye(); return;
                }
            }

    private void MoviesMenu()
    {
        while (true)
        {
            Banner.ShowHeader("Фильмы");
            ConsoleHelper.PrintMoviesTable(_movies.GetAll());
            
            var choice = InputHelper.Select("Действие:", new[] { "➕ Добавить", "🗑️ Удалить", "⬅️ Назад" });
            if (choice == "⬅️ Назад") return;

            try
            {
                if (choice == "➕ Добавить")
                {
                    var title = InputHelper.ReadNonEmptyString("Название: ");
                    var genre = InputHelper.ReadNonEmptyString("Жанр: ");
                    var year = InputHelper.ReadInt("Год: ", 1900, 2100);
                    _movies.Add(title, "Описание", genre, 120, 12, year); // Упрощенный ввод для примера
                    Notifications.Success("Фильм добавлен!");
                }
                else if (choice == "🗑️ Удалить")
                {
                    _movies.Delete(InputHelper.ReadInt("Id фильма: "));
                    Notifications.Success("Удалено!");
                }
            }
            catch (DomainException ex) { Notifications.Error(ex.Message); }
            Notifications.Pause();
        }
    }

    private void SessionsMenu()
    {
        Banner.ShowHeader("Расписание");
        var rows = _sessions.GetAll().Select(s => (s, _movies.GetById(s.MovieId).Title, _halls.GetById(s.HallId).Name));
        ConsoleHelper.PrintSessionsTable(rows);
        Notifications.Pause();
    }

    private void TicketsMenu()
    {
        Banner.ShowHeader("Продажа билетов");
        var upcoming = _sessions.GetAll().Where(s => s.StartTime > DateTime.Now).ToList();
        if (!upcoming.Any()) { Notifications.Warning("Нет сеансов."); Notifications.Pause(); return; }

        var session = InputHelper.SelectObject("Сеанс:", upcoming, s => $"{s.StartTime:dd.MM HH:mm} - {_movies.GetById(s.MovieId).Title}");
        var hall = _halls.GetById(session.HallId);
        
        ConsoleHelper.PrintSeatMap(hall, _tickets.GetOccupiedSeats(session.Id).ToHashSet());
        
        try
        {
            var row = InputHelper.ReadInt($"Ряд (1-{hall.Rows}): ", 1, hall.Rows);
            var seat = InputHelper.ReadInt($"Место (1-{hall.SeatsPerRow}): ", 1, hall.SeatsPerRow);
            var buyer = InputHelper.ReadNonEmptyString("ФИО: ");
            
            _tickets.Book(session.Id, row, seat, buyer);
            Notifications.Success("Билет забронирован!");
        }
        catch (DomainException ex) { Notifications.Error(ex.Message); }
        
        Notifications.Pause();
    }
}