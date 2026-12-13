namespace CinemaManager.Models;

// Класс, описывающий сеанс (показ фильма)
public class Session
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime StartTime { get; set; }
    public decimal BasePrice { get; set; }
}