namespace CarRentalManagement.Data;

/// <summary>
/// The signed-in person for as long as the app is open. LoginForm starts the
/// session after the password check and ends it when the window closes (log out).
/// The dashboard asks this class before it opens, so a Customer session can never
/// reach a Super Admin page even if a form is created by mistake.
/// </summary>
internal static class Session
{
    /// <summary>The account that is signed in right now, or null after log out.</summary>
    public static Account? Current { get; private set; }

    /// <summary>When the session started (shown nowhere, kept for the record).</summary>
    public static DateTime StartedAt { get; private set; }

    public static bool Active => Current is not null;

    public static bool IsCustomer => Current?.Role == UserRole.Customer;

    public static bool IsStaff => Current?.Role is UserRole.SuperAdmin or UserRole.Admin;

    /// <summary>Called by LoginForm once the Users table (or seed list) said yes.</summary>
    public static void Start(Account account)
    {
        Current = account;
        StartedAt = DateTime.Now;
    }

    /// <summary>Called by LoginForm when the dashboard or the customer page closes.</summary>
    public static void End()
    {
        Current = null;
        StartedAt = default;
    }

    /// <summary>Can this account open the admin dashboard? Only a Super Admin or an Admin.</summary>
    public static bool CanOpenDashboard(Account account) =>
        Current is not null
        && Current.Id == account.Id
        && account.Role is UserRole.SuperAdmin or UserRole.Admin;

    /// <summary>Can this account open the customer map page? Only a signed-in Customer.</summary>
    public static bool CanOpenCustomerPage(Account account) =>
        Current is not null
        && Current.Id == account.Id
        && account.Role == UserRole.Customer;
}
