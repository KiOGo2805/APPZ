namespace BookingApp.Strategies;

using BookingApp.Models;

/// <summary>
/// Визначає алгоритм розрахунку вартості бронювання.
/// </summary>
public interface IReservationPricingStrategy
{
    /// <summary>
    /// Обчислює вартість бронювання за вибраним алгоритмом.
    /// </summary>
    /// <param name="reservation">Бронювання для розрахунку.</param>
    /// <param name="hourlyRate">Погодинний тариф.</param>
    /// <returns>Розрахована вартість.</returns>
    decimal CalculatePrice(Reservation reservation, decimal hourlyRate);
}

/// <summary>
/// Розраховує вартість за стандартним погодинним тарифом.
/// </summary>
public sealed class StandardPricingStrategy : IReservationPricingStrategy
{
    /// <inheritdoc />
    public decimal CalculatePrice(Reservation reservation, decimal hourlyRate) =>
        (decimal)reservation.Duration.TotalHours * hourlyRate;
}

/// <summary>
/// Застосовує преміальний коефіцієнт до стандартного тарифу.
/// </summary>
public sealed class PremiumPricingStrategy : IReservationPricingStrategy
{
    /// <inheritdoc />
    public decimal CalculatePrice(Reservation reservation, decimal hourlyRate) =>
        (decimal)reservation.Duration.TotalHours * hourlyRate * 1.25m;
}

/// <summary>
/// Контекст для вибору алгоритму розрахунку вартості.
/// </summary>
public sealed class ReservationPricing
{
    private readonly IReservationPricingStrategy _strategy;

    /// <summary>
    /// Створює контекст з вибраною стратегією розрахунку.
    /// </summary>
    /// <param name="strategy">Алгоритм розрахунку вартості.</param>
    public ReservationPricing(IReservationPricingStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        _strategy = strategy;
    }

    /// <summary>
    /// Обчислює вартість, використовуючи поточну стратегію.
    /// </summary>
    /// <param name="reservation">Бронювання для розрахунку.</param>
    /// <param name="hourlyRate">Погодинний тариф, не менший за нуль.</param>
    /// <returns>Розрахована вартість.</returns>
    public decimal CalculatePrice(Reservation reservation, decimal hourlyRate)
    {
        ArgumentNullException.ThrowIfNull(reservation);
        ArgumentOutOfRangeException.ThrowIfNegative(hourlyRate);
        return _strategy.CalculatePrice(reservation, hourlyRate);
    }
}
