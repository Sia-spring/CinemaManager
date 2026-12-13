using CinemaManager.Exceptions;
using CinemaManager.Models;
using CinemaManager.Storage;

namespace CinemaManager.Services;

public class HallService
{
    private readonly CinemaContext _context;
    private List<Hall> Halls => _context.Data.Halls;

    public HallService(CinemaContext context) => _context = context;

    public IReadOnlyList<Hall> GetAll() => Halls;

    public Hall GetById(int id) => 
        Halls.FirstOrDefault(h => h.Id == id) ?? throw new DomainException($"Зал с Id={id} не найден.");

    public Hall Add(string name, int rows, int seats)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Название зала обязательно.");
        if (rows < 1 || rows > 50) throw new DomainException("Рядов от 1 до 50.");
        if (seats < 1 || seats > 50) throw new DomainException("Мест в ряду от 1 до 50.");

        var hall = new Hall
        {
            Id = Halls.Any() ? Halls.Max(h => h.Id) + 1 : 1,
            Name = name, Rows = rows, SeatsPerRow = seats
        };
        Halls.Add(hall);
        _context.Save();
        return hall;
    }

    public void Delete(int id)
    {
        if (_context.Data.Sessions.Any(s => s.HallId == id))
            throw new DomainException("Нельзя удалить зал: для него существуют сеансы.");
            
        Halls.Remove(GetById(id));
        _context.Save();
    }
}