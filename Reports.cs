namespace CarRentalManagement.Data;

/// <summary>One driver as the customer sees them before booking.</summary>
internal sealed record DriverInfo(Account Driver, string Car, string Status, int Rides, decimal Earning);

/// <summary>
/// The money rules of the business in one place: of every ride the driver keeps
/// 75% and the app keeps 25%. The Super Admin sees the app's 25%, an Admin (who
/// is also a driver) sees his own 75%, and nobody sees a number that is not theirs.
/// </summary>
internal static class Reports
{
    /// <summary>Rides that actually happened: everything except cancelled and rejected.</summary>
    public static int RidesAll() =>
        Trips.All().Count(t => t.Status is not (TripStatus.Cancelled or TripStatus.Rejected));

    /// <summary>Every taka the riders have paid so far.</summary>
    public static decimal CollectedAll() =>
        Payments.All(status: PayStatus.Paid).Sum(p => p.Amount);

    /// <summary>The app's 25% of the money collected.</summary>
    public static decimal Commission(decimal money) => Money.AppCommission(money);

    /// <summary>How many rides a driver made and the fare he collected on them.</summary>
    public static (int Rides, decimal Gross) DriverStats(int driverId)
    {
        var paid = PaidTrips();
        var mine = Trips.All().Where(t => t.ApprovedById == driverId).ToList();

        return (mine.Count(Drove), mine.Where(t => Drove(t) && paid.Contains(t.Id)).Sum(t => t.TotalAmount));
    }

    /// <summary>A ride that happened: not cancelled and not refused.</summary>
    private static bool Drove(Trip trip) =>
        trip.Status is not (TripStatus.Cancelled or TripStatus.Rejected);

    /// <summary>The trips whose fare has really been paid.</summary>
    private static HashSet<int> PaidTrips() =>
        Payments.All(status: PayStatus.Paid).Select(p => p.TripId).ToHashSet();

    /// <summary>Every active Admin (a driver) with the car he last drove and whether he is free now.</summary>
    public static List<DriverInfo> Drivers()
    {
        var trips = Trips.All();
        var paid = PaidTrips();
        var list = new List<DriverInfo>();

        foreach (var driver in Users.All().Where(a => a.Role == UserRole.Admin && a.Active))
        {
            var mine = trips.Where(t => t.ApprovedById == driver.Id).ToList();
            bool busy = mine.Any(t => t.Status is TripStatus.Assigned or TripStatus.Ongoing);
            var last = mine.OrderByDescending(t => t.StartDate).FirstOrDefault();
            decimal gross = mine.Where(t => Drove(t) && paid.Contains(t.Id)).Sum(t => t.TotalAmount);

            list.Add(new DriverInfo(
                driver,
                last?.CarName ?? "Any car",
                busy ? "On a trip" : "Available",
                mine.Count(t => t.Status is not (TripStatus.Cancelled or TripStatus.Rejected)),
                Money.DriverEarning(gross)));
        }

        return list;
    }
}
