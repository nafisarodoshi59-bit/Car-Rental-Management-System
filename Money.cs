using System.Globalization;

namespace CarRentalManagement.Data;

/// <summary>Money shown on screen, always with the taka sign and no decimals.</summary>
internal static class Money
{
    /// <summary>Of every ride the driver keeps 75% and the app keeps 25%.</summary>
    public const decimal AppCut = 0.25m;
    public const decimal DriverCut = 0.75m;

    /// <summary>The app's 25% of a ride.</summary>
    public static decimal AppCommission(decimal amount) =>
        Math.Round(amount * AppCut, 2, MidpointRounding.AwayFromZero);

    /// <summary>The driver's 75% of a ride.</summary>
    public static decimal DriverEarning(decimal amount) => amount - AppCommission(amount);

    public static string Format(decimal value) =>
        "৳" + value.ToString("N0", CultureInfo.InvariantCulture);

    public static string Format(decimal value, string empty) =>
        value <= 0 ? empty : Format(value);

    public static string Day(DateTime? date) =>
        date is null ? "-" : date.Value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
}
