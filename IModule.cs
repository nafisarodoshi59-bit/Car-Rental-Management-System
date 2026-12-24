namespace CarRentalManagement.Forms;

/// <summary>One record in a manager window: the database id plus the text of each column.</summary>
internal sealed record ManageItem(int Id, string[] Cells);

/// <summary>
/// What a module (users, cars, trips, payments) hands to <see cref="ManageForm"/>. The
/// window only knows how to list, add, edit and delete; every SQL call lives in the module.
/// </summary>
internal interface IModule
{
    string Title { get; }
    string Subtitle { get; }
    string[] Columns { get; }
    bool CanAdd { get; }
    bool CanEdit { get; }
    bool CanDelete { get; }
    bool HasSearch { get; }

    List<ManageItem> Load(string search);
    bool Add(IWin32Window owner);
    bool Edit(IWin32Window owner, int id);
    bool Delete(IWin32Window owner, int id);
}
