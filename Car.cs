namespace CarRentalManagement.Data;

/// <summary>The states a car can be in.</summary>
internal static class CarStatus
{
    public const string Available = "Available";
    public const string OnTrip = "On Trip";
    public const string Maintenance = "Maintenance";

    public static readonly string[] All = { Available, OnTrip, Maintenance };
}

internal static class CarCategory
{
    public const string Sedan = "Sedan";
    public const string Suv = "SUV";
    public const string Hatchback = "Hatchback";
    public const string Microbus = "Microbus";
    public const string Luxury = "Luxury";

    public static readonly string[] All = { Sedan, Suv, Hatchback, Microbus, Luxury };
}

/// <summary>One row of the Cars table.</summary>
internal sealed class Car
{
    public int Id { get; set; }
    public string PlateNo { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; } = DateTime.Today.Year;
    public string Category { get; set; } = CarCategory.Sedan;
    public int Seats { get; set; } = 4;
    public decimal DailyRate { get; set; }
    public string Status { get; set; } = CarStatus.Available;
    public int? OwnerId { get; set; }

    public string Name => $"{Make} {Model}".Trim();

    public string RateText => Money.Format(DailyRate) + " / day";

    public string Spec => $"{Category} · {Seats} seats · {Year}";
}
