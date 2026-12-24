using CarRentalManagement.Data;

namespace CarRentalManagement.Forms;

/// <summary>
/// The pop up that comes after the ten second wait: the car that answered, the
/// price, and two buttons - Accept or Reject. Accept is the default, so Enter works.
/// The labels and the buttons live in RideOfferForm.Designer.cs, so they show in
/// Design view; this file fills them with the ride and handles the clicks.
/// </summary>
public sealed partial class RideOfferForm : Form
{
    /// <summary>Designer-only constructor: the designer needs a window with no arguments.</summary>
    public RideOfferForm() : this("Toyota Corolla Axio", "DHA-GA-11-2233", 2400m, "Gulshan 1  →  Dhanmondi")
    {
    }

    internal RideOfferForm(string car, string plate, decimal price, string route)
    {
        InitializeComponent();

        _car.Text = $"{car} · {plate}";
        _price.Text = Money.Format(price);
        _route.Text = route;

        AcceptButton = _accept;
        CancelButton = _reject;
    }

    private void rideAccept_Click(object? sender, EventArgs e) => DialogResult = DialogResult.OK;

    private void rideReject_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Cancel;
}
