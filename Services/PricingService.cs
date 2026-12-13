using CinemaManager.Models;

namespace CinemaManager.Services;

public class PricingService
{
    // Список активных правил
    private readonly IReadOnlyList<IPriceRule> _rules = new List<IPriceRule>
    {
        new MorningDiscountRule(),
        new WeekendSurchargeRule(),
        new PremiumRowRule()
    };

    public IReadOnlyList<IPriceRule> Rules => _rules;

    // Последовательное применение всех правил к базовой цене
    public decimal Calculate(Session session, Hall hall, int row)
    {
        var context = new PricingContext(session, hall, row);
        var price = session.BasePrice;

        foreach (var rule in _rules)
            price = rule.Apply(price, context);

        return Math.Round(price, 2);
    }
}