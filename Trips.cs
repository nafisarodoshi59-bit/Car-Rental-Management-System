using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRentalManagement.Data;

/// <summary>Full CRUD for the Trips table, plus the booking flow.</summary>
internal static class Trips
{
    private const string Select = @"
        SELECT t.TripId, t.CustomerId, u.FullName AS CustomerName, t.CarId,
               c.Make + ' ' + c.Model AS CarName, t.DriverName,
               t.PickupLocation, t.DropLocation, t.StartDate, t.EndDate,
               t.TotalAmount, t.Status, t.ApprovedById
        FROM Trips t
        JOIN Users u ON u.UserId = t.CustomerId
        JOIN Cars  c ON c.CarId  = t.CarId";

    public static List<Trip> All(string? status = null, int? customerId = null)
    {
        var sql = Select + " WHERE 1 = 1";
        var args = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(status))
        {
            sql += " AND t.Status = @status";
            args.Add(Db.P("@status", status));
        }

        if (customerId is not null)
        {
            sql += " AND t.CustomerId = @customer";
            args.Add(Db.P("@customer", customerId));
        }

        sql += " ORDER BY t.StartDate DESC, t.TripId DESC";

        var table = Db.Table(sql, args.ToArray());
        return table.Rows.Cast<DataRow>().Select(Map).ToList();
    }

    public static List<Trip> ForCustomer(int customerId) => All(customerId: customerId);

    /// <summary>The trips a driver (an Admin) is assigned to, newest first.</summary>
    public static List<Trip> ForDriver(int driverId) =>
        All().Where(t => t.ApprovedById == driverId).ToList();

    public static List<Trip> Pending() => All(status: TripStatus.Requested);

    public static Trip? Get(int id)
    {
        var table = Db.Table(Select + " WHERE t.TripId = @id", Db.P("@id", id));
        return table.Rows.Count == 0 ? null : Map(table.Rows[0]);
    }

    public static int Add(Trip trip) =>
        Db.Insert(
            @"INSERT INTO Trips
                (CustomerId, CarId, DriverName, PickupLocation, DropLocation,
                 StartDate, EndDate, TotalAmount, Status, ApprovedById)
              VALUES (@customer, @car, @driver, @pickup, @drop,
                      @start, @end, @total, @status, @approved)",
            Parameters(trip, includeId: false));

    public static void Update(Trip trip) =>
        Db.Exec(
            @"UPDATE Trips
              SET CustomerId = @customer, CarId = @car, DriverName = @driver,
                  PickupLocation = @pickup, DropLocation = @drop,
                  StartDate = @start, EndDate = @end, TotalAmount = @total,
                  Status = @status, ApprovedById = @approved
              WHERE TripId = @id",
            Parameters(trip, includeId: true));

    public static void Delete(int id) =>
        Db.Exec("DELETE FROM Trips WHERE TripId = @id", Db.P("@id", id));

    /// <summary>Moves a trip to the next state and keeps the car busy or free.</summary>
    public static void SetStatus(int id, string status, int? approvedById = null)
    {
        Db.Exec("UPDATE Trips SET Status = @status, ApprovedById = @approved WHERE TripId = @id",
            Db.P("@status", status), Db.P("@approved", approvedById), Db.P("@id", id));

        if (status is TripStatus.Ongoing or TripStatus.Assigned)
            Db.Exec(@"UPDATE Cars SET Status = 'On Trip'
                      WHERE CarId = (SELECT CarId FROM Trips WHERE TripId = @id)",
                Db.P("@id", id));
        else if (status is TripStatus.Completed or TripStatus.Cancelled or TripStatus.Rejected)
            Db.Exec(@"UPDATE Cars SET Status = 'Available'
                      WHERE CarId = (SELECT CarId FROM Trips WHERE TripId = @id)
                        AND Status = 'On Trip'",
                Db.P("@id", id));
    }

    /// <summary>Price for a car over a date range.</summary>
    public static decimal Quote(int carId, DateTime start, DateTime end)
    {
        var car = Cars.Get(carId);
        if (car is null) return 0m;

        int days = Math.Max(1, (end.Date - start.Date).Days);
        return car.DailyRate * days;
    }

    public static int Count(string? status = null) =>
        status is null
            ? Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Trips") ?? 0)
            : Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Trips WHERE Status = @status", Db.P("@status", status)) ?? 0);

    public static decimal RevenueThisMonth() =>
        Convert.ToDecimal(Db.Scalar(
            @"SELECT ISNULL(SUM(Amount), 0) FROM Payments
              WHERE Status = 'Paid'
                AND PaidOn >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)") ?? 0m);

    private static SqlParameter[] Parameters(Trip trip, bool includeId)
    {
        var list = new List<SqlParameter>
        {
            Db.P("@customer", trip.CustomerId),
            Db.P("@car", trip.CarId),
            Db.P("@driver", trip.DriverName),
            Db.P("@pickup", trip.PickupLocation),
            Db.P("@drop", trip.DropLocation),
            Db.P("@start", trip.StartDate.Date),
            Db.P("@end", trip.EndDate.Date),
            Db.P("@total", trip.TotalAmount),
            Db.P("@status", trip.Status),
            Db.P("@approved", trip.ApprovedById)
        };

        if (includeId) list.Add(Db.P("@id", trip.Id));
        return list.ToArray();
    }

    private static Trip Map(DataRow row) => new()
    {
        Id = Db.Int(row, "TripId") ?? 0,
        CustomerId = Db.Int(row, "CustomerId") ?? 0,
        CustomerName = Db.Text(row, "CustomerName"),
        CarId = Db.Int(row, "CarId") ?? 0,
        CarName = Db.Text(row, "CarName"),
        DriverName = Db.Text(row, "DriverName"),
        PickupLocation = Db.Text(row, "PickupLocation"),
        DropLocation = Db.Text(row, "DropLocation"),
        StartDate = Db.Date(row, "StartDate") ?? DateTime.Today,
        EndDate = Db.Date(row, "EndDate") ?? DateTime.Today,
        TotalAmount = Db.Money(row, "TotalAmount"),
        Status = Db.Text(row, "Status"),
        ApprovedById = Db.Int(row, "ApprovedById")
    };
}
