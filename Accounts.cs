namespace CarRentalManagement.Data;

/// <summary>
/// The people who can log in. Right now this is the in-memory seed of the Users
/// table: when the SQL Server layer goes in, <see cref="All"/> and
/// <see cref="SignIn"/> are the only two things that change (they become a
/// SELECT on CarRentalDB), and every screen keeps working.
/// </summary>
internal static class Accounts
{
    public static IReadOnlyList<Account> All { get; } = new List<Account>
    {
        // ---- Super Admin: sees every login and every module ----
        new(1, "Sajib Ayan", "sajib@gmail.com", "01700-000001", UserRole.SuperAdmin, "admin123"),
        new(8, "Nafisa Tasnim Rodoshi", "nafisa@gmail.com", "01700-000008", UserRole.SuperAdmin, "admin123"),

        // ---- Admins: run the fleet, the trips and the payments ----
        new(2, "Rafiq Hasan", "rafiq@gmail.com", "01700-000002", UserRole.Admin, "admin123"),
        new(3, "Mehedi Karim", "mehedi@gmail.com", "01700-000003", UserRole.Admin, "admin123"),

        // ---- Customers: call a ride on the map page. One demo customer for now ----
        new(4, "Nusrat Jahan", "nusrat@gmail.com", "01800-000004", UserRole.Customer, "cust1234")
    };

    /// <summary>Returns the matching login, or null when the id / password is wrong.</summary>
    public static Account? SignIn(string identifier, string password)
    {
        string id = identifier.Trim();
        string digits = OnlyDigits(id);

        return All.FirstOrDefault(a =>
            a.Active &&
            a.Password == password &&
            (string.Equals(a.Email, id, StringComparison.OrdinalIgnoreCase) ||
             OnlyDigits(a.Mobile) == digits));
    }

    public static IEnumerable<Account> InRole(UserRole role) => All.Where(a => a.Role == role);

    private static string OnlyDigits(string value) =>
        new(value.Where(char.IsDigit).ToArray());
}
