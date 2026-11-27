namespace BookingApp.Templates;

using System.Text;
using System.Reflection;
using BookingApp.Iterators;
using BookingApp.Models;

/// <summary>
/// Визначає незмінний алгоритм формування звіту та точки його налаштування.
/// </summary>
public abstract class ReservationReportTemplate
{
    /// <summary>
    /// Формує звіт, виконуючи спільні кроки шаблонного алгоритму.
    /// </summary>
    /// <param name="reservations">Колекція бронювань для звіту.</param>
    /// <returns>Текст сформованого звіту.</returns>
    public string Generate(ReservationCollection reservations)
    {
        ArgumentNullException.ThrowIfNull(reservations);

        StringBuilder report = new();
        report.AppendLine(CreateHeader());

        int includedCount = 0;
        IReservationIterator iterator = reservations.CreateIterator();
        while (iterator.HasNext())
        {
            Reservation reservation = iterator.Next();
            if (!ShouldInclude(reservation))
            {
                continue;
            }

            report.AppendLine(FormatReservation(reservation));
            includedCount++;
        }

        report.Append(CreateFooter(includedCount));
        return report.ToString();
    }

    /// <summary>
    /// Створює заголовок звіту.
    /// </summary>
    /// <returns>Текст заголовка.</returns>
    protected abstract string CreateHeader();

    /// <summary>
    /// Визначає, чи потрібно включити бронювання до звіту.
    /// </summary>
    /// <param name="reservation">Бронювання для перевірки.</param>
    /// <returns><see langword="true"/>, якщо бронювання слід включити.</returns>
    protected abstract bool ShouldInclude(Reservation reservation);

    /// <summary>
    /// Форматує один рядок звіту.
    /// </summary>
    /// <param name="reservation">Бронювання для форматування.</param>
    /// <returns>Текстовий рядок звіту.</returns>
    protected abstract string FormatReservation(Reservation reservation);

    /// <summary>
    /// Створює підсумок звіту.
    /// </summary>
    /// <param name="includedCount">Кількість включених бронювань.</param>
    /// <returns>Текст підсумку.</returns>
    protected abstract string CreateFooter(int includedCount);
}

/// <summary>
/// Формує звіт про активні бронювання.
/// </summary>
public sealed class ActiveReservationsReport : ReservationReportTemplate
{
    /// <inheritdoc />
    protected override string CreateHeader() => "Звіт про активні бронювання:";

    /// <inheritdoc />
    protected override bool ShouldInclude(Reservation reservation) =>
        typeof(Reservation)
            .GetProperty("IsActive", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?
            .GetValue(reservation) is true;

    /// <inheritdoc />
    protected override string FormatReservation(Reservation reservation) =>
        $"№{reservation.Id}: {reservation.Client?.FullName}, столик №{reservation.ReservedTable?.Id}, " +
        $"{reservation.StartTime:g}";

    /// <inheritdoc />
    protected override string CreateFooter(int includedCount) =>
        $"Всього активних бронювань: {includedCount}";
}
