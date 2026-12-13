namespace CinemaManager.Models;

// Класс, описывающий кинозал
public class Hall
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Rows { get; set; }
    public int SeatsPerRow { get; set; }

    // Вычисляемое свойство: общее количество мест в зале
    public int TotalSeats => Rows * SeatsPerRow;
}