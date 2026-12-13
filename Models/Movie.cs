namespace CinemaManager.Models;

// Класс, описывающий фильм
public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int AgeRating { get; set; } // 0, 6, 12, 16, 18
    public int Year { get; set; }
}