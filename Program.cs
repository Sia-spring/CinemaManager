using System.Text;
using CinemaManager.Exceptions;
using CinemaManager.Services;
using CinemaManager.Storage;
using CinemaManager.UI;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8; // Включаем поддержку кириллицы и эмодзи

try
{
    // 1. Инициализация хранилища
    var storage = new JsonStorage("cinema-data.json");
    var context = new CinemaContext(storage.Load(), storage);

    // 2. Инициализация сервисов (внедрение зависимостей вручную)
    var movieService = new MovieService(context);
    var hallService = new HallService(context);
    var sessionService = new SessionService(context, movieService, hallService);
    var pricingService = new PricingService();
    var ticketService = new TicketService(context, sessionService, hallService, pricingService);

    // 3. Запуск приложения
    var app = new CinemaApp(movieService, hallService, sessionService, ticketService);
    app.Run();
}
catch (DataStorageException ex)
{
    AnsiConsole.MarkupLine($"[red]Критическая ошибка хранилища: {ex.Message}[/]");
}