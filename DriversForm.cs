using CarRentalManagement.Data;
using CarRentalManagement.UI;

namespace CarRentalManagement.Forms;

/// <summary>
/// The customer's "who can drive me" page. It lists every Admin (a driver) that is
/// free right now, with the car he last drove, and books him in one click.
/// The title, list and buttons live in DriversForm.Designer.cs, so they show in
/// Design view and every button opens its code on double-click.
/// </summary>
public sealed partial class DriversForm : Form
{
    private readonly Account _actor;
    private List<DriverInfo> _rows = new();

    /// <summary>Designer-only constructor: the designer needs a window with no arguments.</summary>
    public DriversForm() : this(DesignAccounts.Customer)
    {
    }

    internal DriversForm(Account actor)
    {
        InitializeComponent();
        _actor = actor;
        DoubleBuffered = true;

        // the Visual Studio Designer must never touch SQL Server
        if (!PartHotspot.IsDesignTime(this)) Reload();
    }

    // ---------------------------------------------------------------- button clicks
    // Double-click a button in Visual Studio Design view to land on its handler.

    private void bookButton_Click(object? sender, EventArgs e) => BookSelected();

    private void refreshButton_Click(object? sender, EventArgs e) => Reload();

    private void closeButton_Click(object? sender, EventArgs e) => Close();

    private void driverList_DoubleClick(object? sender, EventArgs e) => BookSelected();

    private void driverList_SelectedIndexChanged(object? sender, EventArgs e) => UpdateButtons();

    private void Reload()
    {
        if (PartHotspot.IsDesignTime(this)) return;

        try
        {
            _rows = Reports.Drivers();

            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (var row in _rows)
            {
                var item = new ListViewItem(row.Driver.Name) { Tag = row.Driver.Id };
                item.SubItems.Add(row.Driver.Mobile);
                item.SubItems.Add(row.Car);
                item.SubItems.Add(row.Rides.ToString());
                item.SubItems.Add(Money.Format(row.Earning));
                item.SubItems.Add(row.Status);
                _list.Items.Add(item);
            }
            _list.EndUpdate();

            int free = _rows.Count(r => r.Status == "Available");
            _status.Text = $"{_rows.Count} driver{(_rows.Count == 1 ? "" : "s")} · {free} free now";
            UpdateButtons();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateButtons()
    {
        _book.Enabled = _list.SelectedItems.Count > 0;
    }

    private void BookSelected()
    {
        if (_list.SelectedItems.Count == 0) return;

        int id = (int)(_list.SelectedItems[0].Tag ?? 0);
        var driver = _rows.FirstOrDefault(r => r.Driver.Id == id);
        if (driver is null) return;

        if (driver.Status != "Available")
        {
            MessageBox.Show(this, $"{driver.Driver.Name} is already on a trip. Pick another driver.",
                "Driver busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (TripsModule.Book(this, _actor, selfOnly: true, presetDriver: id))
            {
                MessageBox.Show(this, $"Booked. {driver.Driver.Name} is your driver.", "Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Reload();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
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
