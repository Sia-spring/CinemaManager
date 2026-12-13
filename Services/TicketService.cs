using CinemaManager.Exceptions;
using CinemaManager.Models;
using CinemaManager.Storage;

namespace CinemaManager.Services;

public class TicketService
{
    private readonly CinemaContext _context;
    private readonly SessionService _sessionService;
    private readonly HallService _hallService;
    private readonly PricingService _pricingService;

    public TicketService(CinemaContext context, SessionService sessionService, HallService hallService, PricingService pricingService)
    {
        _context = context;
        _sessionService = sessionService;
        _hallService = hallService;
        _pricingService = pricingService;
    }

    public Ticket GetById(int id) => 
        _context.Data.Tickets.FirstOrDefault(t => t.Id == id) ?? throw new DomainException($"Билет Id={id} не найден.");

    // Получение списка занятых мест для сеанса
    public IReadOnlyCollection<(int Row, int Seat)> GetOccupiedSeats(int sessionId) =>
        _context.Data.Tickets.Where(t => t.SessionId == sessionId && t.Status != TicketStatus.Cancelled)
                             .Select(t => (t.Row, t.SeatNumber)).ToList();

    // Проверка, свободно ли конкретное место
    public bool IsSeatFree(int sessionId, int row, int seat) =>
        !_context.Data.Tickets.Any(t => t.SessionId == sessionId && t.Row == row && 
                                        t.SeatNumber == seat && t.Status != TicketStatus.Cancelled);

    // Бронирование билета
    public Ticket Book(int sessionId, int row, int seat, string buyerName)
    {
        var session = _sessionService.GetById(sessionId);
        var hall = _hallService.GetById(session.HallId);

        if (session.StartTime < DateTime.Now) throw new DomainException("Сеанс уже прошел.");
        if (row < 1 || row > hall.Rows) throw new DomainException("Некорректный ряд.");
        if (seat < 1 || seat > hall.SeatsPerRow) throw new DomainException("Некорректное место.");
        if (!IsSeatFree(sessionId, row, seat)) throw new DomainException("Место уже занято.");

        var ticket = new Ticket
        {
            Id = _context.Data.Tickets.Any() ? _context.Data.Tickets.Max(t => t.Id) + 1 : 1,
            SessionId = sessionId, Row = row, SeatNumber = seat,
            Price = _pricingService.Calculate(session, hall, row), // Расчет цены
            Status = TicketStatus.Booked, BuyerName = buyerName, CreatedAt = DateTime.Now
        };
        
        _context.Data.Tickets.Add(ticket);
        _context.Save();
        return ticket;
    }

    // Подтверждение продажи (перевод из брони в продажу)
    public void ConfirmSale(int ticketId)
    {
        var ticket = GetById(ticketId);
        if (ticket.Status != TicketStatus.Booked) throw new DomainException("Это не бронь.");
        
        ticket.Status = TicketStatus.Sold;
        _context.Save();
    }

    // Отмена билета
    public void Cancel(int ticketId)
    {
        var ticket = GetById(ticketId);
        if (ticket.Status == TicketStatus.Cancelled) throw new DomainException("Уже отменен.");
        
        ticket.Status = TicketStatus.Cancelled;
        _context.Save();
    }

    // Получение списка билетов с фильтрацией
    public IReadOnlyList<Ticket> GetTickets(DateTime? date = null, int? sessionId = null, TicketStatus? status = null)
    {
        var query = _context.Data.Tickets.AsEnumerable();
        if (date.HasValue) query = query.Where(t => _sessionService.GetById(t.SessionId).StartTime.Date == date.Value.Date);
        if (sessionId.HasValue) query = query.Where(t => t.SessionId == sessionId.Value);
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        return query.OrderBy(t => t.SessionId).ThenBy(t => t.Row).ThenBy(t => t.SeatNumber).ToList();
    }
}