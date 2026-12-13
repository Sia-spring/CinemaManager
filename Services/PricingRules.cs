using CinemaManager.Models;

namespace CinemaManager.Services;

// Контекст для передачи данных в правила
public record PricingContext(Session Session, Hall Hall, int Row);

// Интерфейс правила наценки/скидки (демонстрация полиморфизма)
public interface IPriceRule
{
    string Name { get; }
    decimal Apply(decimal price, PricingContext context);
}

public class MorningDiscountRule : IPriceRule
{
    public string Name => "Скидка 20% на утренние сеансы (до 12:00)";
    public decimal Apply(decimal price, PricingContext ctx) => 
        ctx.Session.StartTime.Hour < 12 ? price * 0.8m : price;
}

public class WeekendSurchargeRule : IPriceRule
{
    public string Name => "Наценка 15% в выходные";
    public decimal Apply(decimal price, PricingContext ctx) => 
        ctx.Session.StartTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? price * 1.15m : price;
}

public class PremiumRowRule : IPriceRule
{
    public string Name => "Наценка 25% на последние 2 ряда";
    public decimal Apply(decimal price, PricingContext ctx) => 
        ctx.Row > ctx.Hall.Rows - 2 ? price * 1.25m : price;
}