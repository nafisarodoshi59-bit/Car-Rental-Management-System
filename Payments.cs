using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRentalManagement.Data;

internal static class PayMethod
{
    public const string Cash = "Cash";
    public const string Bkash = "bKash";
    public const string Nagad = "Nagad";
    public const string Card = "Card";

    public static readonly string[] All = { Cash, Bkash, Nagad, Card };
}

internal static class PayStatus
{
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Refunded = "Refunded";

    public static readonly string[] All = { Pending, Paid, Refunded };
}

/// <summary>One row of the Payments table.</summary>
internal sealed class Payment
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CarName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Method { get; set; } = PayMethod.Cash;
    public string Status { get; set; } = PayStatus.Pending;
    public DateTime? PaidOn { get; set; }
    public string Reference { get; set; } = string.Empty;

    public string AmountText => Money.Format(Amount);

    public string PaidText => PaidOn is null ? "-" : PaidOn.Value.ToString("dd MMM yyyy");
}

/// <summary>Full CRUD for the Payments table.</summary>
internal static class Payments
{
    private const string Select = @"
        SELECT p.PaymentId, p.TripId, u.FullName AS CustomerName,
               c.Make + ' ' + c.Model AS CarName, p.Amount, p.Method, p.Status,
               p.PaidOn, p.Reference
        FROM Payments p
        JOIN Trips t ON t.TripId = p.TripId
        JOIN Users u ON u.UserId = t.CustomerId
        JOIN Cars  c ON c.CarId  = t.CarId";

    public static List<Payment> All(string? status = null, int? customerId = null)
    {
        var sql = Select + " WHERE 1 = 1";
        var args = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(status))
        {
            sql += " AND p.Status = @status";
            args.Add(Db.P("@status", status));
        }

        if (customerId is not null)
        {
            sql += " AND t.CustomerId = @customer";
            args.Add(Db.P("@customer", customerId));
        }

        sql += " ORDER BY p.PaymentId DESC";

        var table = Db.Table(sql, args.ToArray());
        return table.Rows.Cast<DataRow>().Select(Map).ToList();
    }

    public static List<Payment> ForCustomer(int customerId) => All(customerId: customerId);

    public static int Add(Payment payment) =>
        Db.Insert(
            @"INSERT INTO Payments (TripId, Amount, Method, Status, PaidOn, Reference)
              VALUES (@trip, @amount, @method, @status, @paidOn, @ref)",
            Parameters(payment, includeId: false));

    public static void Update(Payment payment) =>
        Db.Exec(
            @"UPDATE Payments
              SET TripId = @trip, Amount = @amount, Method = @method, Status = @status,
                  PaidOn = @paidOn, Reference = @ref
              WHERE PaymentId = @id",
            Parameters(payment, includeId: true));

    public static void Delete(int id) =>
        Db.Exec("DELETE FROM Payments WHERE PaymentId = @id", Db.P("@id", id));

    /// <summary>Marks a payment as received today.</summary>
    public static void MarkPaid(int id) =>
        Db.Exec("UPDATE Payments SET Status = 'Paid', PaidOn = SYSDATETIME() WHERE PaymentId = @id",
            Db.P("@id", id));

    public static decimal CollectedThisMonth() =>
        Convert.ToDecimal(Db.Scalar(
            @"SELECT ISNULL(SUM(Amount), 0) FROM Payments
              WHERE Status = 'Paid'
                AND PaidOn >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)") ?? 0m);

    public static decimal DueTotal() =>
        Convert.ToDecimal(Db.Scalar("SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'Pending'") ?? 0m);

    private static SqlParameter[] Parameters(Payment payment, bool includeId)
    {
        var list = new List<SqlParameter>
        {
            Db.P("@trip", payment.TripId),
            Db.P("@amount", payment.Amount),
            Db.P("@method", payment.Method),
            Db.P("@status", payment.Status),
            Db.P("@paidOn", payment.PaidOn),
            Db.P("@ref", payment.Reference)
        };

        if (includeId) list.Add(Db.P("@id", payment.Id));
        return list.ToArray();
    }

    private static Payment Map(DataRow row) => new()
    {
        Id = Db.Int(row, "PaymentId") ?? 0,
        TripId = Db.Int(row, "TripId") ?? 0,
        CustomerName = Db.Text(row, "CustomerName"),
        CarName = Db.Text(row, "CarName"),
        Amount = Db.Money(row, "Amount"),
        Method = Db.Text(row, "Method"),
        Status = Db.Text(row, "Status"),
        PaidOn = Db.Date(row, "PaidOn"),
        Reference = Db.Text(row, "Reference")
    };
}
