namespace CinemaManager.Models;

// Класс, описывающий билет на сеанс
public class Ticket
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int Row { get; set; }
    public int SeatNumber { get; set; }
    public decimal Price { get; set; }
    public TicketStatus Status { get; set; }
    public string BuyerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}