namespace BookingApp.States;

using BookingApp.Models;

/// <summary>
/// Визначає поведінку бронювання залежно від його поточного стану.
/// </summary>
public interface IReservationState
{
    /// <summary>
    /// Вказує, чи є бронювання активним у цьому стані.
    /// </summary>
    bool IsActive { get; }

    /// <summary>
    /// Повертає локалізовану назву стану.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Скасовує бронювання відповідно до поточного стану.
    /// </summary>
    /// <param name="reservation">Бронювання, для якого виконується перехід.</param>
    void Cancel(Reservation reservation);
}

/// <summary>
/// Стан підтвердженого бронювання.
/// </summary>
public sealed class ConfirmedReservationState : IReservationState
{
    /// <summary>
    /// Спільний екземпляр незмінного стану підтвердженого бронювання.
    /// </summary>
    public static ConfirmedReservationState Instance { get; } = new();

    /// <inheritdoc />
    public bool IsActive => true;

    /// <inheritdoc />
    public string Name => "Підтверджене";

    /// <inheritdoc />
    public void Cancel(Reservation reservation)
    {
        reservation.SetState(CancelledReservationState.Instance);
        reservation.ReservedTable?.MarkAsAvailable();
    }
}

/// <summary>
/// Стан скасованого бронювання.
/// </summary>
public sealed class CancelledReservationState : IReservationState
{
    /// <summary>
    /// Спільний екземпляр незмінного стану скасованого бронювання.
    /// </summary>
    public static CancelledReservationState Instance { get; } = new();

    private CancelledReservationState()
    {
    }

    /// <inheritdoc />
    public bool IsActive => false;

    /// <inheritdoc />
    public string Name => "Скасоване";

    /// <inheritdoc />
    public void Cancel(Reservation reservation)
    {
        // A cancelled reservation cannot be cancelled again.
    }
}
