using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace CarRentalManagement.Data;

/// <summary>
/// The Users table. Passwords are stored as a SHA-256 hash, so the plain text
/// never sits in the database (database.sql seeds the same hash with HASHBYTES).
/// If SQL Server is not reachable the app falls back to the seeded
/// <see cref="Accounts"/> list, so the screens still open during a demo.
/// </summary>
internal static class Users
{
    private const string Columns = "UserId, FullName, Email, Mobile, Role, IsActive";

    /// <summary>Last database error, or null when the last call worked.</summary>
    public static string? LastError { get; private set; }

    /// <summary>False once a call has failed, meaning we are running on the seed list.</summary>
    public static bool DatabaseReady { get; private set; } = true;

    public static IReadOnlyList<Account> All()
    {
        try
        {
            var table = Db.Table($"SELECT {Columns} FROM Users ORDER BY UserId");
            var list = table.Rows.Cast<DataRow>().Select(Map).ToList();
            DatabaseReady = true;
            LastError = null;
            return list;
        }
        catch (Exception ex)
        {
            DatabaseReady = false;
            LastError = Db.DescribeError(ex);
            return Accounts.All;
        }
    }

    public static Account? SignIn(string identifier, string password)
    {
        string id = identifier.Trim();

        try
        {
            string hash = Hash(password);
            var table = Db.Table(
                $@"SELECT {Columns} FROM Users
                   WHERE IsActive = 1
                     AND PasswordHash = @hash
                     AND (Email = @id
                          OR REPLACE(REPLACE(Mobile, '-', ''), ' ', '') = @digits)",
                Db.P("@hash", hash),
                Db.P("@id", id),
                Db.P("@digits", OnlyDigits(id)));

            // Rows seeded before the brand change still carry @carrental.com, so a
            // typed @gmail.com address has to find them too: compare the part before
            // the @ and ignore the domain.
            if (table.Rows.Count == 0)
            {
                table = Db.Table(
                    $@"SELECT {Columns} FROM Users
                       WHERE IsActive = 1
                         AND PasswordHash = @hash
                         AND LOWER(LEFT(Email, CHARINDEX('@', Email + '@') - 1)) = @local",
                    Db.P("@hash", hash),
                    Db.P("@local", LocalPart(id)));
            }

            if (table.Rows.Count > 0)
            {
                DatabaseReady = true;
                LastError = null;
                return Map(table.Rows[0]);
            }

            // No match. If this is one of the demo logins that ship with the project
            // (the two Super Admins included) the row is missing from this database or
            // still carries an old hash - put it back, then sign the person in.
            var seeded = Accounts.SignIn(id, password);
            if (seeded is not null && RepairSeeded(seeded))
            {
                var repaired = Db.Table(
                    $"SELECT {Columns} FROM Users WHERE Email = @email",
                    Db.P("@email", seeded.Email));

                if (repaired.Rows.Count > 0)
                {
                    DatabaseReady = true;
                    LastError = null;
                    return Map(repaired.Rows[0]);
                }
            }

            // the database answered and there was no match: a wrong password is a wrong password
            DatabaseReady = true;
            LastError = null;
            return null;
        }
        catch (Exception ex)
        {
            DatabaseReady = false;
            LastError = Db.DescribeError(ex);
            return Accounts.SignIn(identifier, password);
        }
    }

    /// <summary>
    /// Makes sure both Super Admin logins exist in the database, so a database that was
    /// seeded before the second one was added still lets both of them in.
    /// </summary>
    public static void EnsureSuperAdmins()
    {
        foreach (var seed in Accounts.InRole(UserRole.SuperAdmin))
        {
            try { RepairSeeded(seed); }
            catch { /* login still works, the table just stays as it is */ }
        }
    }

    /// <summary>
    /// Puts a shipped demo login back into the Users table: repairs the row when it is
    /// there (role, active flag, password hash) and inserts it when it is missing.
    /// </summary>
    private static bool RepairSeeded(Account seed)
    {
        string hash = Hash(seed.Password);
        string digits = OnlyDigits(seed.Mobile);

        int changed = Db.Exec(
            @"UPDATE Users
                 SET FullName = @name, Role = @role, IsActive = 1, PasswordHash = @hash
               WHERE Email = @email
                  OR REPLACE(REPLACE(Mobile, '-', ''), ' ', '') = @digits",
            Db.P("@name", seed.Name),
            Db.P("@role", seed.Role.ToString()),
            Db.P("@hash", hash),
            Db.P("@email", seed.Email),
            Db.P("@digits", digits));

        if (changed > 0) return true;

        Db.Insert(
            @"INSERT INTO Users (FullName, Email, Mobile, PasswordHash, Role, IsActive)
              VALUES (@name, @email, @mobile, @hash, @role, 1)",
            Db.P("@name", seed.Name),
            Db.P("@email", seed.Email),
            Db.P("@mobile", seed.Mobile),
            Db.P("@hash", hash),
            Db.P("@role", seed.Role.ToString()));

        return true;
    }

    public static bool SetActive(int userId, bool active)
    {
        return Db.Exec("UPDATE Users SET IsActive = @active WHERE UserId = @id",
            Db.P("@active", active), Db.P("@id", userId)) > 0;
    }

    public static bool ResetPassword(int userId, string newPassword)
    {
        return Db.Exec("UPDATE Users SET PasswordHash = @hash WHERE UserId = @id",
            Db.P("@hash", Hash(newPassword)), Db.P("@id", userId)) > 0;
    }

    /// <summary>
    /// A person making their own account from the login page. Always a Customer,
    /// always active, and the email and mobile must not already belong to someone.
    /// </summary>
    public static Account Register(string name, string email, string mobile, string password)
    {
        if (EmailTaken(email))
            throw new InvalidOperationException("That email already has an account. Log in instead.");

        if (MobileTaken(mobile))
            throw new InvalidOperationException("That mobile number already has an account. Log in instead.");

        int id = Add(name.Trim(), email.Trim(), mobile.Trim(), UserRole.Customer, password);
        return new Account(id, name.Trim(), email.Trim(), mobile.Trim(), UserRole.Customer, string.Empty);
    }

    public static bool EmailTaken(string email)
    {
        var table = Db.Table("SELECT COUNT(*) FROM Users WHERE Email = @email", Db.P("@email", email.Trim()));
        return Convert.ToInt32(table.Rows[0][0]) > 0;
    }

    public static bool MobileTaken(string mobile)
    {
        var table = Db.Table("SELECT COUNT(*) FROM Users WHERE Mobile = @mobile", Db.P("@mobile", mobile.Trim()));
        return Convert.ToInt32(table.Rows[0][0]) > 0;
    }

    public static int Add(string name, string email, string mobile, UserRole role, string password)
    {
        return Db.Insert(
            @"INSERT INTO Users (FullName, Email, Mobile, PasswordHash, Role, IsActive)
              VALUES (@name, @email, @mobile, @hash, @role, 1)",
            Db.P("@name", name),
            Db.P("@email", email),
            Db.P("@mobile", mobile),
            Db.P("@hash", Hash(password)),
            Db.P("@role", role.ToString()));
    }

    public static void Update(int userId, string name, string email, string mobile, UserRole role)
    {
        Db.Exec(
            @"UPDATE Users SET FullName = @name, Email = @email, Mobile = @mobile, Role = @role
              WHERE UserId = @id",
            Db.P("@name", name), Db.P("@email", email), Db.P("@mobile", mobile),
            Db.P("@role", role.ToString()), Db.P("@id", userId));
    }

    public static void Delete(int userId)
    {
        Db.Exec("DELETE FROM Users WHERE UserId = @id", Db.P("@id", userId));
    }

    public static int Count() =>
        Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Users") ?? 0);

    internal static string Hash(string password) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))).ToLowerInvariant();

    internal static string OnlyDigits(string value) => new(value.Where(char.IsDigit).ToArray());

    private static string LocalPart(string value)
    {
        int at = value.IndexOf('@');
        return (at >= 0 ? value[..at] : value).Trim().ToLowerInvariant();
    }

    private static Account Map(DataRow row)
    {
        var role = Db.Text(row, "Role") switch
        {
            "SuperAdmin" => UserRole.SuperAdmin,
            "Admin" => UserRole.Admin,
            _ => UserRole.Customer
        };

        return new Account(
            Db.Int(row, "UserId") ?? 0,
            Db.Text(row, "FullName"),
            Db.Text(row, "Email"),
            Db.Text(row, "Mobile"),
            role,
            password: string.Empty,
            active: Db.Int(row, "IsActive") == 1);
    }
}
