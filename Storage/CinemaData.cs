using CinemaManager.Models;

namespace CinemaManager.Storage;

// Класс, который объединяет все списки данных для сохранения в JSON
public class CinemaData
{
    public List<Movie> Movies { get; set; } = new();
    public List<Hall> Halls { get; set; } = new();
    public List<Session> Sessions { get; set; } = new();
    public List<Ticket> Tickets { get; set; } = new();
}