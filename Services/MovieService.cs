using CinemaManager.Exceptions;
using CinemaManager.Models;
using CinemaManager.Storage;

namespace CinemaManager.Services;

public class MovieService
{
    private readonly CinemaContext _context;
    private List<Movie> Movies => _context.Data.Movies;

    public MovieService(CinemaContext context) => _context = context;

    public IReadOnlyList<Movie> GetAll() => Movies;

    public Movie GetById(int id) => 
        Movies.FirstOrDefault(m => m.Id == id) ?? throw new DomainException($"Фильм с Id={id} не найден.");

    public Movie Add(string title, string description, string genre, int duration, int age, int year)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Название обязательно.");
        if (duration < 1 || duration > 600) throw new DomainException("Длительность от 1 до 600 мин.");

        var movie = new Movie
        {
            Id = Movies.Any() ? Movies.Max(m => m.Id) + 1 : 1,
            Title = title, Description = description, Genre = genre,
            DurationMinutes = duration, AgeRating = age, Year = year
        };
        Movies.Add(movie);
        _context.Save();
        return movie;
    }

    public void Delete(int id)
    {
        // Проверка целостности: нельзя удалить фильм, если на него есть сеансы
        if (_context.Data.Sessions.Any(s => s.MovieId == id))
            throw new DomainException("Нельзя удалить фильм: для него существуют сеансы.");
        
        Movies.Remove(GetById(id));
        _context.Save();
    }

    public IEnumerable<Movie> Search(string? title = null, string? genre = null)
    {
        var query = Movies.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(title)) query = query.Where(m => m.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(genre)) query = query.Where(m => m.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase));
        return query.OrderBy(m => m.Title);
    }
}