using System.ComponentModel;
using CarRentalManagement.Data;
using CarRentalManagement.UI;

namespace CarRentalManagement.Forms;

/// <summary>
/// The customer's page after login. It is the only page a customer can open:
/// a map of Dhaka, one CALL RIDE button and a log out. There is no rail, so
/// nobody signed in as a customer can reach the Super Admin page.
/// Accepting the ten second pop up writes the ride and its payment, which is
/// what the Super Admin then sees as a ride and as money.
/// </summary>
public sealed partial class CustomerForm : Form
{
    private const int WaitMs = 10_000;

    private readonly Account _account;
    private readonly bool _allowed;
    private readonly RideScreen _screen;
    private readonly System.Windows.Forms.Timer _wait = new() { Interval = WaitMs };

    /// <summary>Designer-only constructor: the designer needs a window with no arguments.</summary>
    public CustomerForm() : this(DesignAccounts.Customer)
    {
    }

    internal CustomerForm(Account account)
    {
        InitializeComponent();

        _account = account;

        // the session check: this page is for a signed-in Customer only
        _allowed = Session.CanOpenCustomerPage(account);

        Text = "On The Go - Call a ride";
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Opaque(Theme.ShellBottom);
        DoubleBuffered = true;

        // The Designer file holds the Call a Ride design as real controls (the search
        // boxes, the map button, the fare card, the CALL RIDE button). In the running app
        // those parts stay hidden; RideScreen paints the page and handles the clicks.
        _screen = new RideScreen(account) { Dock = DockStyle.Fill };
        _screen.CallRequested += (_, _) => LookForCar();
        _screen.LogoutRequested += (_, _) => Close();
        Controls.Add(_screen);

        foreach (Control part in new Control[]
                 {
                     lblTitle, lblSub, btnLogout, lblFrom, txtFrom, lblTo, txtTo,
                     btnFare, btnMap, lblStatus, btnCall
                 })
            part.Visible = false;

        ClientSize = new Size(400, 760);
        MinimumSize = new Size(360, 560);

        _wait.Tick += (_, _) => OfferRide();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        var work = Screen.FromControl(this).WorkingArea;
        ClientSize = new Size(400, Math.Min(760, work.Height - 60));
        Location = new Point(
            work.X + (work.Width - Width) / 2,
            work.Y + Math.Max(0, (work.Height - Height) / 2));
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_allowed) return;

        MessageBox.Show(this, "Please log in as a customer to call a ride.",
            "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Close();
    }

    /// <summary>The button starts the wait. The pop up comes ten seconds later.</summary>
    private void LookForCar()
    {
        _screen.SetBusy(true);
        _screen.SetLine($"Looking for a car near {_screen.FromName}…");
        _wait.Start();
    }

    private void OfferRide()
    {
        _wait.Stop();

        Car? car = FindCar();
        if (car is null)
        {
            _screen.SetBusy(false);
            _screen.SetLine("No car is free right now. Try again in a minute.");
            return;
        }

        // the car that answered sets the base fare, so the page and the pop up
        // show one and the same price. The fare comes from the two places.
        _screen.SetCar(car.DailyRate);
        decimal price = _screen.CurrentPrice;
        string route = $"{_screen.FromName}  →  {_screen.ToName}";

        bool accepted;
        using (var offer = new RideOfferForm(car.Name, car.PlateNo, price, route))
            accepted = offer.ShowDialog(this) == DialogResult.OK;

        _screen.SetBusy(false);

        if (!accepted)
        {
            _screen.SetLine("Ride rejected. Tap CALL RIDE to try again.");
            return;
        }

        try
        {
            int tripId = Book(car, price);
            _screen.SetLine($"Ride #{tripId} booked · {Money.Format(price)}. Your driver is on the way.");
        }
        catch (Exception ex)
        {
            _screen.SetLine("The ride could not be saved. Try again.");
            MessageBox.Show(this, Db.DescribeError(ex), "Database problem",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>A free car; if every car is busy, any car, so the demo still works.</summary>
    private static Car? FindCar()
    {
        try
        {
            var free = Cars.Available();
            if (free.Count > 0) return free[0];

            var all = Cars.All();
            return all.Count > 0 ? all[0] : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// The ride is written as Ongoing (the car is already on the way) and its fare
    /// as Paid, so the Super Admin sees one more ride and 25% more commission.
    /// </summary>
    private int Book(Car car, decimal price)
    {
        var trip = new Trip
        {
            CustomerId = _account.Id,
            CarId = car.Id,
            DriverName = string.Empty,
            PickupLocation = _screen.FromName,
            DropLocation = _screen.ToName,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(1),
            TotalAmount = price,
            Status = TripStatus.Ongoing
        };

        int tripId = Trips.Add(trip);

        Trips.SetStatus(tripId, TripStatus.Ongoing);

        Payments.Add(new Payment
        {
            TripId = tripId,
            Amount = price,
            Method = PayMethod.Cash,
            Status = PayStatus.Paid,
            PaidOn = DateTime.Now,
            Reference = $"BOOK-{tripId}"
        });

        return tripId;
    }

    // ---------------------------------------------------------------- Design view parts
    // Double-click a part on the Call a Ride page in Visual Studio Design view to land
    // here. The comment over each handler says where that part's real code is.

    // Map of Dhaka + the two search boxes. Real code:
    //   UI/RideScreen.cs - Spots[] and Dhaka[] (places), Spot() (picture spot), PaintMap(), Pin().
    private void hotMap_Click(object? sender, EventArgs e)
    {
    }

    // Fare card (route + price). Real code:
    //   UI/RideScreen.cs - CurrentPrice, Fare(), Distance(), PaintMap() (route card and fare text).
    //   Forms/CustomerForm.cs - OfferRide() (sets the car rate), Book().
    private void hotFare_Click(object? sender, EventArgs e)
    {
    }

    // "CALL RIDE" button. Real code:
    //   UI/RideScreen.cs - OnMouseUp(): _call contains the click -> CallRequested.
    //   Forms/CustomerForm.cs - LookForCar(), OfferRide() (RideOfferForm), FindCar(), Book().
    //   Data/Cars.cs - Available().
    private void hotCall_Click(object? sender, EventArgs e)
    {
    }

    // "Log out" chip. Real code:
    //   UI/RideScreen.cs - OnMouseUp(): _logout contains the click -> LogoutRequested.
    //   Forms/CustomerForm.cs - LogoutRequested += (_, _) => Close().
    //   Forms/LoginForm.cs - OpenDashboard(): finally { Session.End(); }.
    private void hotLogout_Click(object? sender, EventArgs e)
    {
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape && _wait.Enabled)
        {
            _wait.Stop();
            _screen.SetBusy(false);
            _screen.SetLine("Search stopped. Tap CALL RIDE to try again.");
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _wait.Dispose();
        base.Dispose(disposing);
    }
}
