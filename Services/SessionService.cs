using CinemaManager.Exceptions;
using CinemaManager.Models;
using CinemaManager.Storage;

namespace CinemaManager.Services;

public class SessionService
{
    public const int BreakMinutes = 15; // Время на уборку между сеансами
    private readonly CinemaContext _context;
    private readonly MovieService _movieService;
    private readonly HallService _hallService;

    public SessionService(CinemaContext context, MovieService movieService, HallService hallService)
    {
        _context = context;
        _movieService = movieService;
        _hallService = hallService;
    }

    public IReadOnlyList<Session> GetAll() => _context.Data.Sessions;

    public Session GetById(int id) => 
        _context.Data.Sessions.FirstOrDefault(s => s.Id == id) ?? throw new DomainException($"Сеанс Id={id} не найден.");

    public Session Create(int movieId, int hallId, DateTime start, decimal basePrice)
    {
        var movie = _movieService.GetById(movieId);
        _hallService.GetById(hallId); // Проверка существования зала

        if (start < DateTime.Now) throw new DomainException("Нельзя создать сеанс в прошлом.");
        if (basePrice <= 0) throw new DomainException("Цена должна быть больше нуля.");

        var newEnd = start.AddMinutes(movie.DurationMinutes + BreakMinutes);

        // Проверка пересечения сеансов в одном зале
        foreach (var s in _context.Data.Sessions.Where(s => s.HallId == hallId))
        {
            var sMovie = _movieService.GetById(s.MovieId);
            var sEnd = s.StartTime.AddMinutes(sMovie.DurationMinutes + BreakMinutes);

            if (start < sEnd && s.StartTime < newEnd)
                throw new DomainException($"Пересечение с сеансом «{sMovie.Title}» ({s.StartTime:HH:mm}-{sEnd:HH:mm})");
        }

        var session = new Session
        {
            Id = _context.Data.Sessions.Any() ? _context.Data.Sessions.Max(s => s.Id) + 1 : 1,
            MovieId = movieId, HallId = hallId, StartTime = start, BasePrice = basePrice
        };
        _context.Data.Sessions.Add(session);
        _context.Save();
        return session;
    }

    public void Delete(int id)
    {
        if (_context.Data.Tickets.Any(t => t.SessionId == id && t.Status != TicketStatus.Cancelled))
            throw new DomainException("Нельзя удалить сеанс: есть проданные билеты.");

        _context.Data.Sessions.Remove(GetById(id));
        _context.Save();
    }
}