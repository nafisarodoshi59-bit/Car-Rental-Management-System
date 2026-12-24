using System.ComponentModel;
using CarRentalManagement.Data;
using CarRentalManagement.UI;

namespace CarRentalManagement.Forms;

/// <summary>The window that opens after login and shows the dashboard for that role.</summary>
public sealed partial class DashboardForm : Form
{
    private readonly Account _account;
    private readonly bool _allowed;
    private readonly DashboardScreen _screen;

    /// <summary>Designer-only constructor: shows the Super Admin dashboard in Design view.</summary>
    public DashboardForm() : this(DesignAccounts.SuperAdmin)
    {
    }

    internal DashboardForm(Account account)
    {
        InitializeComponent();

        _account = account;

        // the session check: only a signed-in Super Admin or Admin may open this form.
        // A Customer (or nobody signed in) gets a message and the window closes.
        _allowed = Session.CanOpenDashboard(account);

        Text = $"On The Go - {account.RoleLabel}";

        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.ShellBottom;
        DoubleBuffered = true;
        MinimumSize = new Size(980, 640);
        ClientSize = new Size(1180, 740);

        // The Designer file holds the dashboard design as real controls (the rail with
        // its menu buttons, the stat card buttons, the logins table). In the running app
        // those parts stay hidden; DashboardScreen paints the page and handles the clicks.
        _screen = new DashboardScreen(account) { Dock = DockStyle.Fill };
        _screen.LogoutRequested += (_, _) => Close();
        _screen.ModuleRequested += (_, label) => OpenModule(_screen, label);
        Controls.Add(_screen);

        foreach (Control part in new Control[] { railPanel, mainPanel })
            part.Visible = false;
    }

    /// <summary>Opens the manager window behind a rail item, then refreshes the page so
    /// the totals on the cards match what was just added or deleted.</summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_allowed) return;

        MessageBox.Show(this, "Only a Super Admin or an Admin can open this page.",
            "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Close();
    }

    private void OpenModule(DashboardScreen screen, string label)
    {
        try
        {
            // session check again: no session, a Customer session, or an Admin (a
            // driver only sees the ongoing rides) must not open any module window
            if (!_allowed || Session.Current is null || Session.IsCustomer) return;

            // an Admin is a driver: his page is the ongoing rides and nothing else
            if (_account.Role == UserRole.Admin) return;

            if (label == "Profile")
            {
                EditProfile();
                screen.Reload();
                return;
            }

            var mine = _account.Role == UserRole.Customer;

            // a customer's "who can drive me" page is its own window, not a table
            if (label == "Find a Driver")
            {
                using var finder = new DriversForm(_account);
                finder.ShowDialog(this);
                screen.Reload();
                return;
            }

            IModule? module = label switch
            {
                "Users & Logins" => new UsersModule(_account),
                "Customers" => new UsersModule(_account, customersOnly: true),
                "Cars" => new CarsModule(_account),
                "Book a Car" => new TripsModule(_account, mine: true),
                "My Trips" => new TripsModule(_account, mine: true),
                "My Rides" => new TripsModule(_account, driverId: _account.Id),
                "Trips" or "Trip Requests" => new TripsModule(_account),
                "Payments" => new PaymentsModule(_account, mine),
                _ => null
            };

            if (module is null) return;

            using var form = new ManageForm(module, startWithAdd: label == "Book a Car");
            form.ShowDialog(this);
            screen.Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void EditProfile()
    {
        var values = FieldForm.Ask(this, "My profile", "Your name and mobile. Leave the password blank to keep it.",
            new FieldForm.Field("Full name", _account.Name),
            new FieldForm.Field("Mobile", _account.Mobile),
            new FieldForm.Field("New password (blank = unchanged)", Options: null, Password: true));

        if (values is null) return;

        string name = values[0].Trim();
        if (name.Length == 0) throw new InvalidOperationException("Name cannot be empty.");

        Users.Update(_account.Id, name, _account.Email, values[1].Trim(), _account.Role);
        if (values[2].Length > 0) Users.ResetPassword(_account.Id, values[2]);

        MessageBox.Show(this, "Saved. Your new name shows the next time you log in.",
            "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------------------------------------------------------------- Design view parts
    // Double-click a part on the dashboard page in Visual Studio Design view to land here.
    // The comment over each handler says where that part's real code is.

    // Rail item "Dashboard" (the page itself). Real code:
    //   UI/DashboardScreen.cs - BuildView(0) builds the Dashboard view (cards + table).
    //   UI/DashboardScreen.cs - OnMouseUp(): clicking the active item only repaints.
    private void hotNavDashboard_Click(object? sender, EventArgs e)
    {
    }

    // Rail item "Users & Logins". Real code:
    //   UI/DashboardScreen.cs - OnMouseUp(): rail click -> ModuleRequested.
    //   Forms/DashboardForm.cs - OpenModule(): new UsersModule -> ManageForm.ShowDialog.
    //   Forms/Modules.cs - UsersModule. Data/Users.cs - Add, Update, Delete.
    private void hotNavUsers_Click(object? sender, EventArgs e)
    {
    }

    // Rail item "Cars". Real code:
    //   Forms/DashboardForm.cs - OpenModule(): new CarsModule.
    //   Forms/Modules.cs - CarsModule. Data/Cars.cs - Add, Update, Delete, SetStatus.
    private void hotNavCars_Click(object? sender, EventArgs e)
    {
    }

    // Rail item "Trips" / "Trip Requests". Real code:
    //   Forms/DashboardForm.cs - OpenModule(): new TripsModule.
    //   Forms/Modules.cs - TripsModule. Data/Trips.cs - Add, Update, Delete, SetStatus.
    private void hotNavTrips_Click(object? sender, EventArgs e)
    {
    }

    // Rail item "Payments". Real code:
    //   Forms/DashboardForm.cs - OpenModule(): new PaymentsModule.
    //   Forms/Modules.cs - PaymentsModule. Data/Payments.cs - Add, Update, Delete, MarkPaid.
    private void hotNavPayments_Click(object? sender, EventArgs e)
    {
    }

    // Rail item "Reports". Real code:
    //   UI/DashboardScreen.cs - the rail list, BuildView(index != 0): placeholder page.
    //   Forms/DashboardForm.cs - OpenModule(): Reports has no manager window (_ => null).
    private void hotNavReports_Click(object? sender, EventArgs e)
    {
    }

    // Rail item "Settings". Real code:
    //   UI/DashboardScreen.cs - the rail list, BuildView(index != 0): placeholder page.
    //   Forms/DashboardForm.cs - OpenModule(): Settings has no manager window (_ => null).
    private void hotNavSettings_Click(object? sender, EventArgs e)
    {
    }

    // Card "Total Rides". Real code:
    //   UI/DashboardScreen.cs - LoadSnapshot(): _rides, BuildView(), PaintStats().
    //   Data/Reports.cs - RidesAll(). Data/Trips.cs - Trips.All().
    private void hotStatRides_Click(object? sender, EventArgs e)
    {
    }

    // Card "Total Money". Real code:
    //   UI/DashboardScreen.cs - LoadSnapshot(): _collected, BuildView(), PaintStats().
    //   Data/Reports.cs - CollectedAll(). Data/Payments.cs - Payments.All().
    private void hotStatMoney_Click(object? sender, EventArgs e)
    {
    }

    // Card "App Commission (25%)". Real code:
    //   UI/DashboardScreen.cs - LoadSnapshot(): _commission, BuildView(), PaintStats().
    //   Data/Reports.cs - Commission(). Data/Money.cs - AppCut, AppCommission().
    private void hotStatCommission_Click(object? sender, EventArgs e)
    {
    }

    // Card "On Trip Now". Real code:
    //   UI/DashboardScreen.cs - LoadSnapshot(): _onTheRoad, BuildView(), PaintStats().
    //   Data/Trips.cs - Trips.All().
    private void hotStatOnTrip_Click(object? sender, EventArgs e)
    {
    }

    // "Log out" row in the rail. Real code:
    //   UI/DashboardScreen.cs - OnMouseUp(): hit == HotLogout -> LogoutRequested.
    //   Forms/DashboardForm.cs - LogoutRequested += (_, _) => Close().
    //   Forms/LoginForm.cs - OpenDashboard(): finally { Session.End(); }.
    private void hotLogout_Click(object? sender, EventArgs e)
    {
    }

    // Signed-in box at the bottom of the rail (the session). Real code:
    //   Data/Session.cs - Current, Start, End, CanOpenDashboard, CanOpenCustomerPage.
    //   Forms/LoginForm.cs - OpenDashboard(): Session.Start, ShowDialog, finally Session.End.
    //   Forms/DashboardForm.cs - the session guard (_allowed) and OpenModule().
    //   Forms/CustomerForm.cs - the session guard (_allowed) and OnShown().
    private void hotSession_Click(object? sender, EventArgs e)
    {
    }

    // "All logins" table (Super Admin): the grid, the title and the account chip. Real code:
    //   UI/DashboardScreen.cs - the _logins list, BuildView(), PaintTable().
    //   Data/Users.cs - Users.All(): SELECT ... FROM Users.
    private void hotLogins_Click(object? sender, EventArgs e)
    {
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
