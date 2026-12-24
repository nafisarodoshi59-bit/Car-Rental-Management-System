namespace CarRentalManagement.Forms;

/// <summary>
/// The one window behind Cars, Users, Trips and Payments: a dark list on the left of a
/// toolbar with Add / Edit / Delete / Refresh. Add and Edit open <see cref="FieldForm"/>,
/// Delete asks first, and every database error is shown as a readable message instead of
/// closing the program. The labels, list, search box and buttons live in
/// ManageForm.Designer.cs, so they show in Design view and every button opens its code.
/// </summary>
public sealed partial class ManageForm : Form
{
    private readonly IModule _module;

    private List<ManageItem> _rows = new();

    /// <summary>Designer-only constructor: an empty module, so the Designer never touches SQL Server.</summary>
    public ManageForm() : this(new DesignModule())
    {
    }

    internal ManageForm(IModule module, bool startWithAdd = false)
    {
        InitializeComponent();
        _module = module;

        Text = "On The Go - " + module.Title;
        DoubleBuffered = true;

        // fill the Designer controls for this module (a module without search hides the box)
        _title.Text = module.Title;
        _subtitle.Text = module.Subtitle;
        _search.Visible = module.HasSearch;
        _add.Enabled = module.CanAdd;
        _edit.Enabled = false;
        _delete.Enabled = false;

        _list.Columns.Clear();
        foreach (var column in module.Columns)
            _list.Columns.Add(column, WidthFor(column.Length));

        Reload();

        // "Book a Car" should land straight on the booking form, not on an empty list
        if (startWithAdd) Shown += (_, _) => AddNew();
    }

    private static int WidthFor(int length) => Math.Max(110, 120 + length * 8);

    // ---------------------------------------------------------------- button clicks
    // Double-click a button in Visual Studio Design view to land on its handler.

    private void addButton_Click(object? sender, EventArgs e) => AddNew();

    private void editButton_Click(object? sender, EventArgs e) => EditSelected();

    private void deleteButton_Click(object? sender, EventArgs e) => DeleteSelected();

    private void refreshButton_Click(object? sender, EventArgs e) => Reload();

    private void closeButton_Click(object? sender, EventArgs e) => Close();

    private void searchBox_TextChanged(object? sender, EventArgs e) => Reload();

    private void list_DoubleClick(object? sender, EventArgs e) => EditSelected();

    private void list_SelectedIndexChanged(object? sender, EventArgs e) => UpdateButtons();

    private void OnListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete) DeleteSelected();
        if (e.KeyCode == Keys.Enter) EditSelected();
    }

    private void Reload()
    {
        if (_module is null) return;

        try
        {
            _rows = _module.Load(_search.Text);
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (var row in _rows)
            {
                var item = new ListViewItem(row.Cells.Length > 0 ? row.Cells[0] : string.Empty) { Tag = row.Id };
                for (int i = 1; i < row.Cells.Length; i++) item.SubItems.Add(row.Cells[i]);
                _list.Items.Add(item);
            }
            _list.EndUpdate();

            _status.Text = $"{_rows.Count} record{(_rows.Count == 1 ? "" : "s")}";
            UpdateButtons();
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    private void UpdateButtons()
    {
        if (_module is null) return;

        bool has = _list.SelectedItems.Count > 0;
        _edit.Enabled = has && _module.CanEdit;
        _delete.Enabled = has && _module.CanDelete;
    }

    private int SelectedId =>
        _list.SelectedItems.Count == 0 ? 0 : (int)(_list.SelectedItems[0].Tag ?? 0);

    private void AddNew()
    {
        if (_module is null || !_module.CanAdd) return;
        try
        {
            if (_module.Add(this)) Reload();
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    private void EditSelected()
    {
        if (_module is null || !_module.CanEdit) return;
        int id = SelectedId;
        if (id == 0) return;

        try
        {
            if (_module.Edit(this, id)) Reload();
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    private void DeleteSelected()
    {
        if (_module is null || !_module.CanDelete) return;
        int id = SelectedId;
        if (id == 0) return;

        string name = _list.SelectedItems[0].Text;
        if (MessageBox.Show(this, $"Delete \"{name}\"? This cannot be undone.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            if (_module.Delete(this, id)) Reload();
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    /// <summary>Shows the database's own words, so a rule the program cannot check
    /// (a car still used by a trip, a duplicate email) still explains itself.</summary>
    private void Fail(Exception ex)
    {
        string message = ex.Message;
        if (ex.InnerException is not null) message = ex.InnerException.Message;

        _status.Text = "Failed: " + message;
        MessageBox.Show(this, message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
