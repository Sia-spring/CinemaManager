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
                AnsiConsole.WriteLine();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold gold1]👉 Выберите раздел:[/]")
                        .PageSize(10)
                        .AddChoices(new[] { "🎬 Фильмы", "🏛 Залы", "📅 Сеансы", "🎫 Билеты", "🚪 Выход" }) 
                        .HighlightStyle(new Style(foreground: Color.Black, background: Color.Orange1))
                );

                switch (choice)
                {
                    case "🎬 Фильмы": MoviesMenu(); break;
                    case "🏛 Залы": HallsMenu(); break;
                    case "📅 Сеансы": SessionsMenu(); break;
                    case "🎫 Билеты": TicketsMenu(); break;
                    case "🚪 Выход": Banner.ShowGoodbye(); return;
                }
            }
            catch (DomainException ex) { Notifications.Error(ex.Message); Notifications.Pause(); }
            catch (Exception ex) { Notifications.Error("Ошибка: " + ex.Message); Notifications.Pause(); }
        }
    }

    // ================= ФИЛЬМЫ =================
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
                    _movies.Add(title, "Описание", genre, 120, 12, year); 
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

    // ================= ЗАЛЫ =================
    private void HallsMenu()
    {
        while (true)
        {
            Banner.ShowHeader("Залы");
            // Вывод таблицы залов
            var list = _halls.GetAll();
            if (list.Count == 0) Notifications.Info("Залов пока нет.");
            else
            {
                var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Gold1);
                table.AddColumn("Id"); table.AddColumn("Название"); table.AddColumn("Ряды"); table.AddColumn("Мест в ряду");
                foreach (var h in list) table.AddRow(h.Id.ToString(), h.Name, h.Rows.ToString(), h.SeatsPerRow.ToString());
                AnsiConsole.Write(table);
            }

            var choice = InputHelper.Select("Действие:", new[] { "➕ Добавить зал", "🗑️ Удалить зал", "⬅️ Назад" });
            if (choice == "⬅️ Назад") return;

            try
            {
                if (choice == "➕ Добавить зал")
                {
                    var name = InputHelper.ReadNonEmptyString("Название зала: ");
                    var rows = InputHelper.ReadInt("Рядов: ", 1, 50);
                    var seats = InputHelper.ReadInt("Мест в ряду: ", 1, 50);
                    _halls.Add(name, rows, seats);
                    Notifications.Success("Зал добавлен!");
                }
                else if (choice == "🗑️ Удалить зал")
                {
                    _halls.Delete(InputHelper.ReadInt("Id зала: "));
                    Notifications.Success("Зал удален!");
                }
            }
            catch (DomainException ex) { Notifications.Error(ex.Message); }
            Notifications.Pause();
        }
    }

    // ================= СЕАНСЫ =================
    private void SessionsMenu()
    {
        while (true)
        {
            Banner.ShowHeader("Расписание");
            var rows = _sessions.GetAll().Select(s => (s, _movies.GetById(s.MovieId).Title, _halls.GetById(s.HallId).Name));
            ConsoleHelper.PrintSessionsTable(rows);
            
            var choice = InputHelper.Select("Действие:", new[] { "➕ Создать сеанс", "🗑️ Удалить сеанс", "⬅️ Назад" });
            if (choice == "⬅️ Назад") return;

            try
            {
                if (choice == "➕ Создать сеанс")
                {
                    if (!_movies.GetAll().Any() || !_halls.GetAll().Any())
                    {
                        Notifications.Warning("Сначала добавьте хотя бы один фильм и один зал!");
                        Notifications.Pause();
                        continue;
                    }

                    var movieId = InputHelper.ReadInt("Id фильма: ");
                    var hallId = InputHelper.ReadInt("Id зала: ");
                    var date = InputHelper.ReadDateTime("Дата и время (dd.MM.yyyy HH:mm): ");
                    var price = InputHelper.ReadDecimal("Базовая цена билета: ");

                    _sessions.Create(movieId, hallId, date, price);
                    Notifications.Success("Сеанс успешно создан!");
                }
                else if (choice == "🗑️ Удалить сеанс")
                {
                    _sessions.Delete(InputHelper.ReadInt("Id сеанса: "));
                    Notifications.Success("Сеанс удален!");
                }
            }
            catch (DomainException ex) { Notifications.Error(ex.Message); }
            Notifications.Pause();
        }
    }

    // ================= БИЛЕТЫ =================
    private void TicketsMenu()
    {
        Banner.ShowHeader("Продажа билетов");
        var upcoming = _sessions.GetAll().Where(s => s.StartTime > DateTime.Now).ToList();
        
        if (!upcoming.Any()) 
        { 
            Notifications.Warning("Нет предстоящих сеансов. Сначала создайте сеанс в меню 'Сеансы'."); 
            Notifications.Pause(); 
            return; 
        }

        var session = InputHelper.SelectObject("Выберите сеанс:", upcoming, s => $"{s.StartTime:dd.MM HH:mm} - {_movies.GetById(s.MovieId).Title}");
        var hall = _halls.GetById(session.HallId);
        
        ConsoleHelper.PrintSeatMap(hall, _tickets.GetOccupiedSeats(session.Id).ToHashSet());
        
        try
        {
            var row = InputHelper.ReadInt($"Ряд (1-{hall.Rows}): ", 1, hall.Rows);
            var seat = InputHelper.ReadInt($"Место (1-{hall.SeatsPerRow}): ", 1, hall.SeatsPerRow);
            var buyer = InputHelper.ReadNonEmptyString("ФИО покупателя: ");
            
            _tickets.Book(session.Id, row, seat, buyer);
            Notifications.Success("Билет успешно забронирован!");
        }
        catch (DomainException ex) { Notifications.Error(ex.Message); }
        
        Notifications.Pause();
    }
}