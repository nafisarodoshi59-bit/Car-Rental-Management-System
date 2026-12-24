using System.ComponentModel;
using CarRentalManagement.Data;
using CarRentalManagement.UI;

namespace CarRentalManagement.Forms;

/// <summary>Phone-shaped window that hosts the login screen.</summary>
public sealed partial class LoginForm : Form
{
    private readonly LoginScreen _screen;

    public LoginForm()
    {
        InitializeComponent();

        // The Designer file holds the login design as real controls (card, fields,
        // buttons), so it shows and clicks in Visual Studio Design view. In the running
        // app those parts stay hidden; LoginScreen paints the page and handles the clicks.
        _screen = new LoginScreen();
        _screen.Dock = DockStyle.Fill;

        Text = "On The Go - Login";
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Opaque(Theme.WashBottom);
        DoubleBuffered = true;

        _screen.LoginRequested += OnLoginRequested;
        _screen.RegisterRequested += OnRegisterRequested;
        Controls.Add(_screen);

        // The design controls in the Designer file (panelCard with the fields and the
        // buttons, plus the two bottom pills) stay hidden in the running app.
        foreach (Control part in new Control[] { panelCard, btnHelp, btnContact })
            part.Visible = false;

        ClientSize = new Size(400, 800);
        MinimumSize = new Size(360, 560);

        // Both Super Admin logins are made to exist as soon as the window is up, on a
        // background thread so a slow SQL Server never delays the login page. A database
        // seeded before the second one was added gets her row put in automatically.
        Shown += (_, _) => Task.Run(Users.EnsureSuperAdmins);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // open as a phone shaped window. The screen decides the scale, not the DPI:
        // on a 150% display a DPI-scaled 400x800 would be 600x1200 and get cut off.
        var work = Screen.FromControl(this).WorkingArea;
        _screen.FitTo(work.Size);

        var size = _screen.DesignSize;
        int maxHeight = work.Height - 60;
        ClientSize = new Size(size.Width, Math.Min(size.Height, maxHeight));

        // "Remember me" put the id and the password here, so a returning person
        // only presses LOG IN HERE
        var saved = Remember.Load();
        _screen.SetRemember(saved.Password.Length > 0);
        _screen.Prefill(saved.Id, saved.Password);

        // keep it centred even when the height had to be trimmed
        Location = new Point(
            work.X + (work.Width - Width) / 2,
            work.Y + Math.Max(0, (work.Height - Height) / 2));
    }

    private void OnLoginRequested(object? sender, LoginRequestedEventArgs e)
    {
        // Checked against the Users table in CarRentalDB (SHA-256 hash compare).
        // If SQL Server is not running, Users falls back to the seeded demo list.
        var account = Users.SignIn(e.Identifier, e.Password);
        if (account is null)
        {
            // While the database is down the app runs on the seed list, so say which
            // one answered: otherwise a wrong password and a dead SQL Server look alike.
            // A database problem is a full sentence with the fix in it, so it goes in
            // a message box; the thin line under the card only holds a short line.
            if (!Users.DatabaseReady)
                MessageBox.Show(this, Users.LastError ?? "The database did not answer. Try again.",
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                _screen.ShowError("Email / mobile or password is incorrect.");

            _screen.ClearPassword();
            return;
        }

        // the tick box decides whether the password is kept as well as the email
        if (_screen.RememberMe) Remember.Save(e.Identifier, e.Password);
        else Remember.Save(e.Identifier, string.Empty);

        OpenDashboard(account);
    }

    private void OnRegisterRequested(object? sender, EventArgs e)
    {
        using var form = new RegisterForm();
        if (form.ShowDialog(this) != DialogResult.OK || form.NewAccount is null) return;

        // a brand new account goes straight in, so the person does not type it again
        Remember.Save(form.NewAccount.Email, string.Empty);
        OpenDashboard(form.NewAccount);
    }

    private void OpenDashboard(Account account)
    {
        Hide();

        // The session lives only while the role window is open. Log out (the window
        // closing) ends it, so nothing stays signed in behind the login page.
        Session.Start(account);
        try
        {
            // a customer gets the map page with CALL RIDE, never the admin dashboard
            if (account.Role == UserRole.Customer)
            {
                using (var rides = new CustomerForm(account))
                    rides.ShowDialog(this);
            }
            else
            {
                using (var dashboard = new DashboardForm(account))
                    dashboard.ShowDialog(this);
            }
        }
        finally
        {
            Session.End();
        }

        _screen.ClearPassword();

        var saved = Remember.Load();
        _screen.SetRemember(saved.Password.Length > 0);
        _screen.Prefill(saved.Id, saved.Password);

        Show();
        Activate();
        _screen.Focus();
    }

    // ---------------------------------------------------------------- Design view parts
    // Double-click a part on the login page in Visual Studio Design view to land here.
    // The comment over each handler says where that part's real code is.

    // Mode switch: "Use mobile" / "Use email". Real code:
    //   UI/LoginScreen.cs - OnMouseUp (case HotMode): flips _mobile, clears the box, new placeholder.
    //   UI/LoginScreen.cs - PaintTitle(): the link text. Submit(): mobile number check.
    private void hotMode_Click(object? sender, EventArgs e)
    {
    }

    // "Email or Mobile" field. Real code:
    //   UI/LoginScreen.cs - PaintField(): the white rounded field.
    //   UI/LoginScreen.cs - Submit(): empty check, then EmailPattern / MobilePattern check.
    //   Forms/LoginForm.cs - OnLoginRequested(): Users.SignIn(...).
    private void hotEmail_Click(object? sender, EventArgs e)
    {
    }

    // Password field + eye. Real code:
    //   UI/LoginScreen.cs - PaintField(), OnMouseUp (case HotEye): dots or text, Submit() (4+ characters).
    //   Forms/LoginForm.cs - OnLoginRequested(): Users.SignIn(...).
    private void hotPassword_Click(object? sender, EventArgs e)
    {
    }

    // "Remember me" tick box. Real code:
    //   UI/LoginScreen.cs - PaintRemember(), OnMouseUp (case HotRemember).
    //   Forms/LoginForm.cs - OnLoad(): Remember.Load(), SetRemember(), Prefill().
    //   Data/Remember.cs - Load / Save.
    private void hotRemember_Click(object? sender, EventArgs e)
    {
    }

    // "Create account" link. Real code:
    //   UI/LoginScreen.cs - OnMouseUp (case HotRegister) -> RegisterRequested.
    //   Forms/LoginForm.cs - OnRegisterRequested(): RegisterForm.ShowDialog.
    //   Forms/RegisterForm.cs - Submit(). Data/Users.cs - Register().
    private void hotCreate_Click(object? sender, EventArgs e)
    {
    }

    // "Forgot Password?" link. Real code:
    //   UI/LoginScreen.cs - OnMouseUp (case HotForgot): ShowInfo("Reset password", ...).
    private void hotForgot_Click(object? sender, EventArgs e)
    {
    }

    // "LOG IN HERE" button. Real code:
    //   UI/LoginScreen.cs - Submit(): format checks, then _car.DriveOff() and LoginRequested.
    //   Forms/LoginForm.cs - OnLoginRequested(): Users.SignIn(...); right login -> OpenDashboard.
    //   Data/Users.cs - SignIn(): SHA-256 hash, SELECT from Users.
    private void hotLogin_Click(object? sender, EventArgs e)
    {
    }

    // Google circle (G). Real code:
    //   UI/LoginScreen.cs - PaintVia / PaintSocial, OnMouseUp (case HotVia1): ShowInfo("Social sign in", ...).
    private void hotGoogle_Click(object? sender, EventArgs e)
    {
    }

    // Facebook circle (f). Real code:
    //   UI/LoginScreen.cs - PaintVia / PaintSocial, OnMouseUp (case HotVia2): ShowInfo("Social sign in", ...).
    private void hotFacebook_Click(object? sender, EventArgs e)
    {
    }

    // Bottom band: "Log In via" row, the red car and the ledge. Real code:
    //   UI/MascotCar.cs - SetHome, DriveOff, Update (wheels, smoke, bounce).
    //   UI/LoginScreen.cs - PaintVia(), PaintMascot(), PaintLedge(), Submit() (_car.DriveOff()).
    //   Forms/LoginForm.cs - OnLoginRequested(): runs after the car leaves.
    private void hotCar_Click(object? sender, EventArgs e)
    {
    }

    // "Need Help?" pill. Real code:
    //   UI/LoginScreen.cs - PaintPills / PaintPill, OnMouseUp (case HotHelp): ShowInfo("Need help?", ...).
    private void hotHelp_Click(object? sender, EventArgs e)
    {
    }

    // "Contact Us" pill. Real code:
    //   UI/LoginScreen.cs - PaintPills / PaintPill, OnMouseUp (case HotContact): ShowInfo("Contact us", ...).
    private void hotContact_Click(object? sender, EventArgs e)
    {
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape && Visible)
        {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
