namespace CarRentalManagement.Data;

/// <summary>The trip lifecycle: Requested -> Assigned -> Ongoing -> Completed, with Cancelled / Rejected exits.</summary>
internal static class TripStatus
{
    public const string Requested = "Requested";
    public const string Assigned = "Assigned";
    public const string Ongoing = "Ongoing";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string Rejected = "Rejected";

    public static readonly string[] All = { Requested, Assigned, Ongoing, Completed, Cancelled, Rejected };

    /// <summary>The statuses an admin moves a trip through, in order.</summary>
    public static string Next(string status) => status switch
    {
        Requested => Assigned,
        Assigned => Ongoing,
        Ongoing => Completed,
        _ => status
    };
}

/// <summary>One row of the Trips table, with the car and customer name joined in.</summary>
internal sealed class Trip
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public string DropLocation { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = TripStatus.Requested;
    public int? ApprovedById { get; set; }

    public int Days => Math.Max(1, (EndDate.Date - StartDate.Date).Days);

    public string DateText => $"{Money.Day(StartDate)} · {Days} day{(Days == 1 ? "" : "s")}";

    public string Route => $"{PickupLocation} → {DropLocation}";

    public string AmountText => Money.Format(TotalAmount);
}
