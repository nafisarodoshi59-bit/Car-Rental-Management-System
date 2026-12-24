using System.Data;

namespace CarRentalManagement.Data;

/// <summary>Full CRUD for the Cars table.</summary>
internal static class Cars
{
    private const string Select = @"
        SELECT CarId, PlateNo, Make, Model, [Year], Category, Seats, DailyRate, Status, OwnerId
        FROM Cars";

    public static List<Car> All(string? search = null, string? status = null)
    {
        var sql = Select + " WHERE 1 = 1";
        var args = new List<Microsoft.Data.SqlClient.SqlParameter>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (PlateNo LIKE @q OR Make LIKE @q OR Model LIKE @q)";
            args.Add(Db.P("@q", "%" + search.Trim() + "%"));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            sql += " AND Status = @status";
            args.Add(Db.P("@status", status));
        }

        sql += " ORDER BY CarId";

        var table = Db.Table(sql, args.ToArray());
        return table.Rows.Cast<DataRow>().Select(Map).ToList();
    }

    public static List<Car> Available() => All(status: CarStatus.Available);

    public static Car? Get(int id)
    {
        var table = Db.Table(Select + " WHERE CarId = @id", Db.P("@id", id));
        return table.Rows.Count == 0 ? null : Map(table.Rows[0]);
    }

    public static int Add(Car car) =>
        Db.Insert(
            @"INSERT INTO Cars (PlateNo, Make, Model, [Year], Category, Seats, DailyRate, Status, OwnerId)
              VALUES (@plate, @make, @model, @year, @category, @seats, @rate, @status, @owner)",
            Parameters(car, includeId: false));

    public static void Update(Car car) =>
        Db.Exec(
            @"UPDATE Cars
              SET PlateNo = @plate, Make = @make, Model = @model, [Year] = @year,
                  Category = @category, Seats = @seats, DailyRate = @rate,
                  Status = @status, OwnerId = @owner
              WHERE CarId = @id",
            Parameters(car, includeId: true));

    public static void Delete(int id) =>
        Db.Exec("DELETE FROM Cars WHERE CarId = @id", Db.P("@id", id));

    public static void SetStatus(int id, string status) =>
        Db.Exec("UPDATE Cars SET Status = @status WHERE CarId = @id",
            Db.P("@status", status), Db.P("@id", id));

    public static int Count(string? status = null) =>
        status is null
            ? Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Cars") ?? 0)
            : Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Cars WHERE Status = @status", Db.P("@status", status)) ?? 0);

    private static Microsoft.Data.SqlClient.SqlParameter[] Parameters(Car car, bool includeId)
    {
        var list = new List<Microsoft.Data.SqlClient.SqlParameter>
        {
            Db.P("@plate", car.PlateNo),
            Db.P("@make", car.Make),
            Db.P("@model", car.Model),
            Db.P("@year", car.Year),
            Db.P("@category", car.Category),
            Db.P("@seats", car.Seats),
            Db.P("@rate", car.DailyRate),
            Db.P("@status", car.Status),
            Db.P("@owner", car.OwnerId)
        };

        if (includeId) list.Add(Db.P("@id", car.Id));
        return list.ToArray();
    }

    private static Car Map(DataRow row) => new()
    {
        Id = Db.Int(row, "CarId") ?? 0,
        PlateNo = Db.Text(row, "PlateNo"),
        Make = Db.Text(row, "Make"),
        Model = Db.Text(row, "Model"),
        Year = Db.Int(row, "Year") ?? 0,
        Category = Db.Text(row, "Category"),
        Seats = Db.Int(row, "Seats") ?? 0,
        DailyRate = Db.Money(row, "DailyRate"),
        Status = Db.Text(row, "Status"),
        OwnerId = Db.Int(row, "OwnerId")
    };
}
