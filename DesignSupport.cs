using CarRentalManagement.Data;

namespace CarRentalManagement.Forms;

/// <summary>
/// Demo accounts for the Visual Studio Designer only. The Designer calls a form's
/// public parameterless constructor (which runs the real constructor), so the real
/// constructor must never touch SQL Server while a form is open in Design view.
/// </summary>
internal static class DesignAccounts
{
    public static IReadOnlyList<Account> All { get; } = Accounts.All.ToArray();

    public static Account SuperAdmin => All.First(a => a.Role == UserRole.SuperAdmin);

    public static Account Customer => All.First(a => a.Role == UserRole.Customer);
}

/// <summary>
/// An empty module for ManageForm in the Designer: shows the form's layout
/// (search box, list, buttons) with no SQL Server connection.
/// </summary>
internal sealed class DesignModule : IModule
{
    public string Title => "Users & Logins";
    public string Subtitle => "Manage records (Design view preview)";
    public string[] Columns => new[] { "Name", "Email / Mobile", "Role", "Status" };
    public bool CanAdd => true;
    public bool CanEdit => true;
    public bool CanDelete => true;
    public bool HasSearch => true;

    public List<ManageItem> Load(string search) => new();
    public bool Add(IWin32Window owner) => false;
    public bool Edit(IWin32Window owner, int id) => false;
    public bool Delete(IWin32Window owner, int id) => false;
}
