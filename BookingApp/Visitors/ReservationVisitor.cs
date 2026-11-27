namespace BookingApp.Visitors;

using System.Reflection;
using BookingApp.Models;

/// <summary>
/// Описує операції, які відвідувач може виконати для бронювання.
/// </summary>
public interface IReservationVisitor
{
    /// <summary>
    /// Виконує операцію відвідувача для переданого бронювання.
    /// </summary>
    /// <param name="reservation">Бронювання для обробки.</param>
    void Visit(Reservation reservation);
}

/// <summary>
/// Збирає статистику бронювань, не змінюючи їхні моделі.
/// </summary>
public sealed class ReservationStatisticsVisitor : IReservationVisitor
{
    /// <summary>
    /// Загальна кількість оброблених бронювань.
    /// </summary>
    public int TotalCount { get; private set; }

    /// <summary>
    /// Кількість активних бронювань.
    /// </summary>
    public int ActiveCount { get; private set; }

    /// <summary>
    /// Кількість скасованих бронювань.
    /// </summary>
    public int CancelledCount => TotalCount - ActiveCount;

    /// <inheritdoc />
    public void Visit(Reservation reservation)
    {
        ArgumentNullException.ThrowIfNull(reservation);
        TotalCount++;

        var isActive = reservation.GetType()
            .GetProperty("IsActive", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?
            .GetValue(reservation) as bool? ?? false;

        if (isActive)
        {
            ActiveCount++;
        }
    }
}
