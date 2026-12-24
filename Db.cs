using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRentalManagement.Data;

/// <summary>
/// The only place the project talks to SQL Server. Every screen and repo goes
/// through here, so swapping the server name is a one line change in App.config.
/// </summary>
internal static class Db
{
    public const string DatabaseName = "CarRentalDB";
    public const string DefaultServer = @"(local)\SQLEXPRESS";

    /// <summary>Local SQL Server names this PC might be using, best guess first.</summary>
    private static readonly string[] Instances =
    {
        @"(local)\SQLEXPRESS",
        @".\SQLEXPRESS",
        @"localhost\SQLEXPRESS",
        @"localhost",
        @".",
        @"(localdb)\MSSQLLocalDB",
    };

    private static string? _connectionString;
    private static bool _searched;

    // two screens can ask for a connection at the same time (the login page builds
    // the database on a worker thread), so only one of them may repair it
    private static readonly object Gate = new();

    private static IEnumerable<string> Candidates
    {
        get
        {
            string? configured = null;
            try { configured = new SqlConnectionStringBuilder(_connectionString ?? string.Empty).DataSource; }
            catch { }

            if (!string.IsNullOrWhiteSpace(configured)) yield return configured;

            foreach (var instance in Instances) yield return instance;
        }
    }

    /// <summary>The server the app is actually talking to.</summary>
    public static string ActiveServer
    {
        get
        {
            try { return new SqlConnectionStringBuilder(ConnectionString).DataSource; }
            catch { return DefaultServer; }
        }
    }

    /// <summary>Opens a connection and closes it when disposed.</summary>
    public static SqlConnection Open()
    {
        var connection = new SqlConnection(ConnectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch (SqlException)
        {
            connection.Dispose();
            if (_searched) throw;

            // The configured server did not answer, or it answered but CarRentalDB
            // would not open. Look for (or build) the database on whichever local
            // instance this PC actually has, then retry once.
            lock (Gate)
            {
                if (!_searched)
                {
                    _searched = true;
                    if (!FindWorkingServer()) throw;
                }
            }

            connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }

    /// <summary>
    /// Walks the candidate servers and keeps the first one where CarRentalDB can be
    /// opened - or where it can be created, which is what a PC that never ran
    /// database.sql needs.
    /// </summary>
    private static bool FindWorkingServer()
    {
        foreach (var server in Candidates)
        {
            if (CanOpen(server))
            {
                _connectionString = ConnectionFor(server);
                return true;
            }

            if (TryBuild(server))
            {
                _connectionString = ConnectionFor(server);
                return true;
            }
        }

        return false;
    }

    private static string ConnectionFor(string server, int timeout = 5) =>
        $"Data Source={server};Initial Catalog={DatabaseName};Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout={timeout};";

    /// <summary>Does this server answer and does it already have the database?</summary>
    private static bool CanOpen(string server)
    {
        try
        {
            using var probe = new SqlConnection(ConnectionFor(server, 3));
            probe.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// The server answers, but the database is missing (or the Windows login has no
    /// access to it). Connect to master instead, create CarRentalDB when it is not
    /// there and run the tables, rules and demo rows from <see cref="Schema"/>. Every
    /// step checks before it writes, so a database that already holds real data is
    /// left alone.
    /// </summary>
    private static bool TryBuild(string server)
    {
        try
        {
            using var master = new SqlConnection(
                $"Data Source={server};Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=3;");
            master.Open();

            using (var exists = new SqlCommand($"SELECT DB_ID(N'{DatabaseName}')", master))
            {
                object? found = exists.ExecuteScalar();
                if (found is null or DBNull)
                {
                    using var create = new SqlCommand($"CREATE DATABASE [{DatabaseName}]", master)
                    {
                        CommandTimeout = 60
                    };
                    create.ExecuteNonQuery();
                }
            }

            using var build = new SqlCommand($"USE [{DatabaseName}];\r\n{Schema.Sql}", master)
            {
                CommandTimeout = 120
            };
            build.ExecuteNonQuery();
            return true;
        }
        catch
        {
            // not this server, or this Windows login may not touch the database
            return false;
        }
    }

    /// <summary>
    /// The sentence to show a person when a database call fails: what went wrong and
    /// what to do about it, instead of the raw SQL Server text.
    /// </summary>
    public static string DescribeError(Exception ex)
    {
        string message = ex.Message;
        if (ex is not SqlException sql) return message;

        if (sql.Number == 4060 || message.Contains("Cannot open database"))
            return $"SQL Server is running on {ActiveServer}, but it cannot open {DatabaseName}. " +
                   "Open database.sql in SSMS on that server and press Execute once, then try again.";

        if (sql.Number is 2 or 26 or 40 or 53 or -2 || message.Contains("network-related"))
            return "SQL Server is not running. Open services.msc, start SQL Server (SQLEXPRESS), then try again.";

        if (sql.Number == 18456 || message.Contains("Login failed"))
            return $"The Windows account {Environment.UserName} cannot log in to {ActiveServer}. " +
                   "Add it under Security - Logins in SSMS, then try again.";

        return message;
    }

    /// <summary>Connection string from App.config, or the local default if the file is missing.</summary>
    public static string ConnectionString
    {
        get
        {
            if (_connectionString is not null) return _connectionString;

            try
            {
                var entry = ConfigurationManager.ConnectionStrings["CarRentalDB"];
                if (entry is not null && !string.IsNullOrWhiteSpace(entry.ConnectionString))
                    return _connectionString = entry.ConnectionString;
            }
            catch
            {
                // no config file next to the exe: fall through to the default below
            }

            return _connectionString =
                $"Data Source={DefaultServer};Initial Catalog={DatabaseName};Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=5;";
        }
    }

    public static SqlParameter P(string name, object? value) => new(name, value ?? DBNull.Value);

    /// <summary>Runs a SELECT and returns the rows.</summary>
    public static DataTable Table(string sql, params SqlParameter[] args)
    {
        using var connection = Open();
        using var command = new SqlCommand(sql, connection);
        if (args.Length > 0) command.Parameters.AddRange(args);

        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    /// <summary>Runs a SELECT that returns a single value.</summary>
    public static object? Scalar(string sql, params SqlParameter[] args)
    {
        using var connection = Open();
        using var command = new SqlCommand(sql, connection);
        if (args.Length > 0) command.Parameters.AddRange(args);

        object? value = command.ExecuteScalar();
        return value == DBNull.Value ? null : value;
    }

    /// <summary>Runs INSERT / UPDATE / DELETE and returns how many rows changed.</summary>
    public static int Exec(string sql, params SqlParameter[] args)
    {
        using var connection = Open();
        using var command = new SqlCommand(sql, connection);
        if (args.Length > 0) command.Parameters.AddRange(args);

        return command.ExecuteNonQuery();
    }

    /// <summary>INSERT that hands back the new identity value.</summary>
    public static int Insert(string sql, params SqlParameter[] args)
    {
        object? value = Scalar(sql + "; SELECT CAST(SCOPE_IDENTITY() AS INT);", args);
        return value is null ? 0 : Convert.ToInt32(value);
    }

    public static int? Int(DataRow row, string column) =>
        row[column] is DBNull ? null : Convert.ToInt32(row[column]);

    public static string Text(DataRow row, string column) =>
        row[column] is DBNull ? string.Empty : Convert.ToString(row[column]) ?? string.Empty;

    public static decimal Money(DataRow row, string column) =>
        row[column] is DBNull ? 0m : Convert.ToDecimal(row[column]);

    public static DateTime? Date(DataRow row, string column) =>
        row[column] is DBNull ? null : Convert.ToDateTime(row[column]);

    /// <summary>Can the app actually reach CarRentalDB right now?</summary>
    public static bool Reachable(out string message)
    {
        try
        {
            object? count = Scalar("SELECT COUNT(*) FROM Users");
            message = $"Connected to {DatabaseName} on {ActiveServer}. {count} users in the table.";
            return true;
        }
        catch (Exception ex)
        {
            message = ex.Message;
            return false;
        }
    }
}
