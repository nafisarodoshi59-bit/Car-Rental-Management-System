using System.Drawing.Drawing2D;
using CarRentalManagement.Data;
using CarRentalManagement.Forms;

namespace CarRentalManagement.UI;

/// <summary>
/// The page that opens after a successful login: a dark violet shell with a left
/// rail (the modules for that role), the signed-in person at the bottom of the
/// rail, four summary cards and, for the Super Admin, the list of every login in
/// the system. Admin and Customer get the same shell with their own cards.
/// </summary>
public sealed class DashboardScreen : Control, IPartScreen
{
    private const int HotNone = -1, HotLogout = -100;

    private readonly Account _user;
    private List<Account> _logins;

    // one snapshot of CarRentalDB, read once when the page opens
    private bool _db;
    private int _fleet, _fleetFree, _fleetBusy, _ongoing, _requests, _pendingPayments;
    private decimal _revenue;
    private int _rides;
    private decimal _collected, _commission;
    private List<Trip> _myTrips = new();
    private List<Trip> _onTheRoad = new();

    private Font _fBrand = null!, _fBrandSub = null!, _fNav = null!, _fH1 = null!, _fSub = null!,
        _fChip = null!, _fLabel = null!, _fValue = null!, _fNote = null!, _fPanel = null!,
        _fHead = null!, _fCell = null!, _fCellBold = null!, _fPill = null!, _fAvatar = null!,
        _fModule = null!, _fModuleSub = null!;

    private float _s = 1f;
    private int _active;
    private int _hot = HotNone;

    private RectangleF _rail, _brand, _userCard, _userAvatar, _logout, _h1, _sub, _chip,
        _stats, _panel, _table, _panelChip, _moduleIcon;

    private RectangleF[] _navRects = Array.Empty<RectangleF>();
    private RectangleF[] _statRects = Array.Empty<RectangleF>();

    private Nav[] _nav = Array.Empty<Nav>();

    public event EventHandler? LogoutRequested;

    /// <summary>Raised with the module name when a rail item that manages records is
    /// clicked; the dashboard window opens the matching manager on top of this page.</summary>
    public event EventHandler<string>? ModuleRequested;

    /// <summary>Raised after the layout is recalculated (the Designer boxes follow it).</summary>
    public event EventHandler? LayoutChanged;

    /// <summary>Designer-only: the Super Admin dashboard with demo rows, no SQL Server.</summary>
    public DashboardScreen() : this(DesignAccounts.SuperAdmin, live: false)
    {
    }

    internal DashboardScreen(Account user) : this(user, live: true)
    {
    }

    private DashboardScreen(Account user, bool live)
    {
        _user = user;

        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.ShellBottom;

        // fonts at the default scale, so the page can paint before the first resize
        // (the Designer and a 100% display never change the scale)
        RebuildFonts();

        _nav = user.Role switch
        {
            UserRole.SuperAdmin => new[]
            {
                new Nav("Dashboard", "grid"),
                new Nav("Users & Logins", "users"),
                new Nav("Cars", "car"),
                new Nav("Trips", "trip"),
                new Nav("Payments", "money"),
                new Nav("Reports", "chart"),
                new Nav("Settings", "gear")
            },
            // the Admin is the driver: one page only, the rides that are on the road now
            UserRole.Admin => new[]
            {
                new Nav("Ongoing Rides", "trip")
            },
            _ => new[]
            {
                new Nav("Dashboard", "grid"),
                new Nav("Find a Driver", "users"),
                new Nav("Book a Car", "car"),
                new Nav("My Trips", "trip"),
                new Nav("Payments", "money"),
                new Nav("Profile", "user")
            }
        };

        // the Visual Studio Designer runs this constructor too: no SQL Server there
        bool design = System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
        if (!live || design)
        {
            _logins = DesignAccounts.All.ToList();
            return;
        }

        _logins = Users.All().ToList();
        LoadSnapshot();
    }

    /// <summary>Re-reads the table and the totals after a manager window has changed
    /// something, so the cards on the dashboard are never stale.</summary>
    public void Reload()
    {
        _logins = Users.All().ToList();
        LoadSnapshot();
        Invalidate();
    }

    /// <summary>Reads the live numbers from SQL Server. If the database is not
    /// reachable the page keeps the demo numbers instead of breaking.</summary>
    private void LoadSnapshot()
    {
        try
        {
            _fleet = Cars.Count();
            _fleetFree = Cars.Count(CarStatus.Available);
            _fleetBusy = Cars.Count(CarStatus.OnTrip);
            _ongoing = Trips.Count(TripStatus.Ongoing);
            _requests = Trips.Count(TripStatus.Requested);
            _pendingPayments = Payments.All(status: PayStatus.Pending).Count;
            _revenue = Payments.CollectedThisMonth();

            // the 75 / 25 split: the app keeps 25% of every ride, the driver keeps 75%
            _rides = Reports.RidesAll();
            _collected = Reports.CollectedAll();
            _commission = Reports.Commission(_collected);

            // what the Admin page lists: every ride the road has right now
            _onTheRoad = Trips.All().Where(t =>
                t.Status is TripStatus.Ongoing or TripStatus.Assigned).ToList();

            _db = true;

            if (_user.Role == UserRole.Customer)
                _myTrips = Trips.ForCustomer(_user.Id);

            if (!Users.DatabaseReady) _db = false;
        }
        catch
        {
            _db = false;
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutUi();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        LayoutUi();
    }

    // ---------------------------------------------------------------- layout

    private void LayoutUi()
    {
        float s = DeviceDpi / 96f;
        if (Math.Abs(s - _s) > 0.001f || _fBrand is null)
        {
            _s = s;
            RebuildFonts();
        }

        float railW = 232 * s;
        _rail = new RectangleF(0, 0, railW, Height);
        _brand = new RectangleF(22 * s, 26 * s, railW - 44 * s, 44 * s);

        float navH = 44 * s, navGap = 6 * s, navTop = 108 * s;
        _navRects = new RectangleF[_nav.Length];
        for (int i = 0; i < _nav.Length; i++)
            _navRects[i] = new RectangleF(16 * s, navTop + i * (navH + navGap), railW - 32 * s, navH);

        float uh = 58 * s;
        _userCard = new RectangleF(16 * s, Height - 22 * s - uh, railW - 32 * s, uh);
        _userAvatar = new RectangleF(_userCard.X + 12 * s, _userCard.Y + (uh - 34 * s) / 2f, 34 * s, 34 * s);
        _logout = new RectangleF(16 * s, _userCard.Y - 10 * s - 40 * s, railW - 32 * s, 40 * s);

        float left = railW + 28 * s;
        float cw = Math.Max(300 * s, Width - 28 * s - left);

        _chip = new RectangleF(left + cw - 164 * s, 28 * s, 164 * s, 32 * s);
        _h1 = new RectangleF(left, 24 * s, cw - 180 * s, 36 * s);
        _sub = new RectangleF(left, 60 * s, cw - 180 * s, 20 * s);

        float statY = 102 * s, statH = 96 * s, gap = 14 * s;
        float statW = (cw - gap * 3) / 4f;
        _stats = new RectangleF(left, statY, cw, statH);
        _statRects = new RectangleF[4];
        for (int i = 0; i < 4; i++)
            _statRects[i] = new RectangleF(left + i * (statW + gap), statY, statW, statH);

        float panelY = statY + statH + 18 * s;
        _panel = new RectangleF(left, panelY, cw, Math.Max(150 * s, Height - panelY - 22 * s));
        _panelChip = new RectangleF(_panel.Right - 20 * s - 78 * s, _panel.Y + 18 * s, 78 * s, 24 * s);
        _table = new RectangleF(_panel.X + 20 * s, _panel.Y + 58 * s, _panel.Width - 40 * s, _panel.Height - 58 * s - 14 * s);
        _moduleIcon = new RectangleF(_panel.X + (_panel.Width - 62 * s) / 2f, _panel.Y + _panel.Height * 0.30f, 62 * s, 62 * s);

        Invalidate();
        LayoutChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The box of one clickable part. The Design view puts a see-through PartHotspot
    /// over each box, so every part can be clicked in Visual Studio.
    /// </summary>
    public Rectangle PartRect(string part)
    {
        RectangleF r = RectangleF.Empty;

        if (part.StartsWith("nav", StringComparison.Ordinal) && int.TryParse(part.AsSpan(3), out int n))
        {
            if (n >= 0 && n < _navRects.Length && n < _nav.Length && NavCodeId(_nav[n].Label) != null)
                r = _navRects[n];
        }
        else if (part.StartsWith("stat", StringComparison.Ordinal) && int.TryParse(part.AsSpan(4), out int k))
        {
            if (k >= 0 && k < _statRects.Length && StatCodeId(k) != null) r = _statRects[k];
        }
        else
        {
            r = part switch
            {
                "logout" => _logout,
                "session" => _userCard,
                "logins" => _user.Role == UserRole.SuperAdmin ? _panel : RectangleF.Empty,
                _ => RectangleF.Empty
            };
        }

        return r.IsEmpty ? Rectangle.Empty : Rectangle.Round(r);
    }

    private void RebuildFonts()
    {
        float s = _s;
        _fBrand = Theme.Make(Theme.FontFamily, 12f * s, FontStyle.Bold);
        _fBrandSub = Theme.Make(Theme.FontFamily, 8f * s, FontStyle.Regular);
        _fNav = Theme.Make(Theme.FontFamily, 10f * s, FontStyle.Regular);
        _fH1 = Theme.Make(Theme.FontFamily, 21f * s, FontStyle.Regular);
        _fSub = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Regular);
        _fChip = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Bold);
        _fLabel = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Bold);
        _fValue = Theme.Make(Theme.FontFamily, 18f * s, FontStyle.Bold);
        _fNote = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Regular);
        _fPanel = Theme.Make(Theme.FontFamily, 12f * s, FontStyle.Bold);
        _fHead = Theme.Make(Theme.FontFamily, 8f * s, FontStyle.Bold);
        _fCell = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Regular);
        _fCellBold = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Bold);
        _fPill = Theme.Make(Theme.FontFamily, 8f * s, FontStyle.Bold);
        _fAvatar = Theme.Make(Theme.FontFamily, 11f * s, FontStyle.Bold);
        _fModule = Theme.Make(Theme.FontFamily, 14f * s, FontStyle.Regular);
        _fModuleSub = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Regular);
    }

    // ---------------------------------------------------------------- views

    private sealed record Nav(string Label, string Icon);

    private sealed record Stat(string Label, string Value, string Note, Color Tint);

    private sealed record View(string Title, string Subtitle, Stat[] Stats,
        string PanelTitle, string PanelChip, string[] Columns, string[][] Rows);

    private View BuildView(int index)
    {
        if (index != 0)
            return new View(_nav[index].Label, $"{_user.RoleLabel} · {_nav[index].Label} module",
                Array.Empty<Stat>(), _nav[index].Label, "Next step", Array.Empty<string>(), Array.Empty<string[]>());

        switch (_user.Role)
        {
            case UserRole.SuperAdmin:
                return new View("Dashboard", $"Welcome back, {FirstName(_user.Name)}. Every ride, every taka and every login in one place.",
                    new[]
                    {
                        new Stat("Total Rides", Num(_rides, "17"), "all bookings, app wide", Theme.AccentSoft),
                        new Stat("Total Money", _db ? Money.Format(_collected) : "৳1,42,500",
                            _db ? $"{_pendingPayments} payments still due" : "collected from riders", Theme.Info),
                        new Stat("App Commission (25%)", _db ? Money.Format(_commission) : "৳35,625",
                            "the app's share of every ride", Theme.Ok),
                        new Stat("On Trip Now", _db ? _onTheRoad.Count.ToString() : "2",
                            $"{_logins.Count} logins · {_requests} waiting", Theme.Warn)
                    },
                    "All logins", $"{_logins.Count} accounts",
                    new[] { "Name", "Email / Mobile", "Role", "Status" },
                    _logins.Select(Row).ToArray());

            case UserRole.Admin:
            {
                // nothing else: no money, no logins, only the rides that are running
                var rows = _db
                    ? _onTheRoad.Select(t => new[] { t.CarName, t.CustomerName, t.Route, t.Status }).ToArray()
                    : new[]
                    {
                        new[] { "Toyota Noah", "Nusrat Jahan", "Gulshan 1 → Mirpur", "Ongoing" },
                        new[] { "Nissan X-Trail", "Tanvir Ahmed", "Dhanmondi → Uttara", "Ongoing" }
                    };

                return new View("Ongoing Rides", $"Welcome back, {FirstName(_user.Name)}. The rides that are on the road right now.",
                    new[]
                    {
                        new Stat("On the Road", _db ? _onTheRoad.Count.ToString() : "2",
                            "rides running now", Theme.Ok)
                    },
                    "Rides running now", $"{(_db ? _onTheRoad.Count : rows.Length)} rides",
                    new[] { "Car", "Customer", "Route", "Status" },
                    rows);
            }

            default:
            {
                if (_db && _myTrips.Count > 0)
                {
                    int upcoming = _myTrips.Count(t =>
                        t.Status is TripStatus.Requested or TripStatus.Assigned && t.StartDate.Date >= DateTime.Today);
                    int completed = _myTrips.Count(t => t.Status == TripStatus.Completed);
                    decimal spent = _myTrips
                        .Where(t => t.Status is not (TripStatus.Cancelled or TripStatus.Rejected))
                        .Sum(t => t.TotalAmount);

                    return new View("Dashboard", $"Welcome back, {FirstName(_user.Name)}. Here is your booking history.",
                        new[]
                        {
                            new Stat("My Trips", _myTrips.Count.ToString(), "all bookings", Theme.AccentSoft),
                            new Stat("Upcoming", upcoming.ToString(), upcoming == 1 ? "trip scheduled" : "trips scheduled", Theme.Info),
                            new Stat("Total Spent", Money.Format(spent), "paid when you booked", Theme.Ok),
                            new Stat("Completed", completed.ToString(), completed == 1 ? "ride finished" : "rides finished", Theme.Warn)
                        },
                        "My bookings", $"{_myTrips.Count} trips",
                        new[] { "Car", "Trip", "Status", "Amount" },
                        _myTrips.Select(t => new[] { t.CarName, t.DateText, t.Status, t.AmountText }).ToArray());
                }

                return new View("Dashboard", $"Welcome back, {FirstName(_user.Name)}. Here is your booking history.",
                    new[]
                    {
                        new Stat("My Trips", "3", "since Jul 2026", Theme.AccentSoft),
                        new Stat("Upcoming", "1", "starts 18 Dec", Theme.Info),
                        new Stat("Total Spent", "৳20,900", "3 completed trips", Theme.Ok),
                        new Stat("Loyalty", "240", "points · silver", Theme.Warn)
                    },
                    "My bookings", "3 trips",
                    new[] { "Car", "Trip", "Status", "Amount" },
                    new[]
                    {
                        new[] { "Toyota Corolla Axio", "12 Dec 2026 · 3 days", "Ongoing", "৳6,400" },
                        new[] { "Honda Vezel", "18 Dec 2026 · 2 days", "Confirmed", "৳5,200" },
                        new[] { "Toyota Noah", "02 Nov 2026 · 4 days", "Completed", "৳9,300" }
                    });
            }
        }
    }

    private string Num(int live, string demo) => _db ? live.ToString() : demo;

    private static string[] Row(Account a) => new[] { a.Name, a.LoginId, a.RoleLabel, a.Active ? "Active" : "Blocked" };

    private static string FirstName(string name)
    {
        int i = name.IndexOf(' ');
        return i < 0 ? name : name[..i];
    }

    // ---------------------------------------------------------------- painting

    protected override void OnPaint(PaintEventArgs e) => PaintTo(e.Graphics);

    /// <summary>Draws the whole page into a Graphics (OnPaint and the Design view boxes use it).</summary>
    public void PaintTo(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        PaintShell(g);
        PaintRail(g);

        var view = BuildView(_active);
        PaintHeader(g, view);

        if (view.Stats.Length == 0)
        {
            PaintModule(g, view);
            return;
        }

        PaintStats(g, view);
        PaintTable(g, view);
    }

    private void PaintShell(Graphics g)
    {
        using var brush = new LinearGradientBrush(
            new Rectangle(0, 0, Math.Max(Width, 1), Math.Max(Height, 1)), Theme.ShellTop, Theme.ShellBottom, 115f);
        g.FillRectangle(brush, ClientRectangle);

        // a soft violet bloom behind the top right, so the flat shell has depth
        using var glow = new GraphicsPath();
        float r = Math.Max(Width, 400) * 0.62f;
        glow.AddEllipse(Width - r * 0.75f, -r * 0.55f, r, r);
        using var path = new PathGradientBrush(glow)
        {
            CenterColor = Color.FromArgb(64, 124, 58, 237),
            SurroundColors = new[] { Color.FromArgb(0, 124, 58, 237) }
        };
        g.FillPath(path, glow);
    }

    private void PaintRail(Graphics g)
    {
        using (var brush = new LinearGradientBrush(_rail, Theme.RailTop, Theme.RailBottom, 90f))
            g.FillRectangle(brush, _rail);

        using (var pen = new Pen(Color.FromArgb(24, 255, 255, 255), 1f * _s))
            g.DrawLine(pen, _rail.Right - 0.5f * _s, 0, _rail.Right - 0.5f * _s, Height);

        // logo chip
        float d = _brand.Height;
        var logo = new RectangleF(_brand.X, _brand.Y, d, d);
        g.FillRoundGradient(logo, d * 0.30f, Theme.AccentSoft, Theme.Accent);
        float markSize = d * 0.56f;
        Ext.DrawIcon(g, "car",
            new RectangleF(logo.X + (d - markSize) / 2f, logo.Y + (d - markSize) / 2f, markSize, markSize),
            Color.White, 1.6f * _s);

        Ext.DrawTextAt(g, "On The Go", _fBrand,
            new RectangleF(logo.Right + 12 * _s, _brand.Y + 2 * _s, _brand.Width - d - 12 * _s, 22 * _s),
            Theme.GlassText, StringAlignment.Near);
        Ext.DrawTextAt(g, "Car Rental Service", _fBrandSub,
            new RectangleF(logo.Right + 12 * _s, _brand.Y + 22 * _s, _brand.Width - d - 12 * _s, 18 * _s),
            Theme.GlassMuted, StringAlignment.Near);

        for (int i = 0; i < _nav.Length; i++)
            PaintNav(g, _navRects[i], _nav[i], i == _active, _hot == i);

        PaintLogout(g);
        PaintSignedIn(g);
    }

    private void PaintNav(Graphics g, RectangleF r, Nav item, bool active, bool hot)
    {
        if (active)
        {
            g.FillRound(r, 11 * _s, Theme.GlassStrong);
            g.FillRound(new RectangleF(r.X, r.Y + r.Height * 0.26f, 3f * _s, r.Height * 0.48f), 1.5f * _s, Theme.AccentSoft);
        }
        else if (hot)
        {
            g.FillRound(r, 11 * _s, Theme.Glass);
        }

        float iconSize = 18 * _s;
        var icon = new RectangleF(r.X + 14 * _s, r.Y + (r.Height - iconSize) / 2f, iconSize, iconSize);
        Ext.DrawIcon(g, item.Icon, icon, active || hot ? Theme.GlassText : Theme.GlassMuted, 1.5f * _s);

        Ext.DrawTextAt(g, item.Label, _fNav,
            new RectangleF(icon.Right + 12 * _s, r.Y, r.Right - icon.Right - 20 * _s, r.Height),
            active ? Color.White : Theme.GlassMuted, StringAlignment.Near);
    }

    private void PaintLogout(Graphics g)
    {
        g.FillRound(_logout, 10 * _s, _hot == HotLogout ? Theme.GlassStrong : Theme.Glass);
        float iconSize = 15 * _s;
        float width = 15 * _s + 8 * _s + 50 * _s;
        float x = _logout.X + (_logout.Width - width) / 2f;
        Ext.DrawIcon(g, "logout", new RectangleF(x, _logout.Y + (_logout.Height - iconSize) / 2f, iconSize, iconSize),
            _hot == HotLogout ? Theme.Pink : Theme.GlassMuted, 1.5f * _s);
        Ext.DrawTextAt(g, "Log out", _fChip,
            new RectangleF(x + iconSize + 8 * _s, _logout.Y, 60 * _s, _logout.Height),
            _hot == HotLogout ? Theme.Pink : Theme.GlassMuted, StringAlignment.Near);
    }

    private void PaintSignedIn(Graphics g)
    {
        g.FillRound(_userCard, 12 * _s, Theme.Glass);
        g.DrawRound(_userCard, 12 * _s, Theme.GlassEdge, 1f * _s);

        g.FillRoundGradient(_userAvatar, _userAvatar.Width / 2f, Theme.AccentSoft, Theme.Accent);
        Ext.DrawTextAt(g, _user.Initials, _fAvatar, _userAvatar, Color.White);

        float tx = _userAvatar.Right + 10 * _s;
        Ext.DrawTextAt(g, _user.Name, _fCellBold,
            new RectangleF(tx, _userCard.Y + 11 * _s, _userCard.Right - tx - 10 * _s, 18 * _s),
            Theme.GlassText, StringAlignment.Near);
        Ext.DrawTextAt(g, _user.RoleLabel, _fBrandSub,
            new RectangleF(tx, _userCard.Y + 29 * _s, _userCard.Right - tx - 10 * _s, 18 * _s),
            Theme.GlassMuted, StringAlignment.Near);
    }

    private void PaintHeader(Graphics g, View view)
    {
        Ext.DrawTextAt(g, view.Title, _fH1, _h1, Color.White, StringAlignment.Near);
        Ext.DrawTextAt(g, view.Subtitle, _fSub, _sub, Theme.GlassMuted, StringAlignment.Near);

        // role chip
        g.FillRound(_chip, _chip.Height / 2f, Theme.Glass);
        g.DrawRound(_chip, _chip.Height / 2f, Theme.GlassEdge, 1f * _s);

        var tint = RoleTint(_user.RoleLabel);
        float dot = 7 * _s;
        var dotRect = new RectangleF(_chip.X + 16 * _s, _chip.Y + (_chip.Height - dot) / 2f, dot, dot);
        using (var b = new SolidBrush(tint))
            g.FillEllipse(b, dotRect);
        Ext.DrawTextAt(g, _user.RoleLabel, _fChip,
            new RectangleF(dotRect.Right + 8 * _s, _chip.Y, _chip.Width - 40 * _s, _chip.Height),
            Theme.GlassText, StringAlignment.Near);
    }

    private void PaintStats(Graphics g, View view)
    {
        for (int i = 0; i < view.Stats.Length && i < _statRects.Length; i++)
        {
            var r = _statRects[i];
            var stat = view.Stats[i];

            g.FillRound(r, 14 * _s, Theme.Glass);
            g.DrawRound(r, 14 * _s, Theme.GlassEdge, 1f * _s);

            // tinted spine on the left edge
            using var spine = Ext.Round(r, 14 * _s);
            var saved = g.Save();
            g.SetClip(spine);
            using (var b = new SolidBrush(Color.FromArgb(190, stat.Tint)))
                g.FillRectangle(b, new RectangleF(r.X, r.Y + 14 * _s, 3 * _s, r.Height - 28 * _s));
            g.Restore(saved);

            Ext.DrawTextAt(g, stat.Label, _fLabel,
                new RectangleF(r.X + 18 * _s, r.Y + 14 * _s, r.Width - 30 * _s, 18 * _s),
                Theme.GlassMuted, StringAlignment.Near);
            Ext.DrawTextAt(g, stat.Value, _fValue,
                new RectangleF(r.X + 18 * _s, r.Y + 34 * _s, r.Width - 30 * _s, 30 * _s),
                Color.White, StringAlignment.Near);
            Ext.DrawTextAt(g, stat.Note, _fNote,
                new RectangleF(r.X + 18 * _s, r.Y + 66 * _s, r.Width - 30 * _s, 18 * _s),
                stat.Tint, StringAlignment.Near);
        }
    }

    private void PaintTable(Graphics g, View view)
    {
        g.FillRound(_panel, 18 * _s, Theme.Glass);
        g.DrawRound(_panel, 18 * _s, Theme.GlassEdge, 1f * _s);

        Ext.DrawTextAt(g, view.PanelTitle, _fPanel,
            new RectangleF(_panel.X + 20 * _s, _panel.Y + 16 * _s, _panel.Width - 120 * _s, 26 * _s),
            Color.White, StringAlignment.Near);

        g.FillRound(_panelChip, _panelChip.Height / 2f, Theme.GlassStrong);
        Ext.DrawTextAt(g, view.PanelChip, _fPill, _panelChip, Theme.GlassMuted);

        // columns: the email column is the longest text, so it gets the widest slice
        float w = _table.Width;
        float[] col = { 0f, 0.34f, 0.72f, 0.86f };

        float headerY = _table.Y + 10 * _s;
        for (int c = 0; c < view.Columns.Length && c < col.Length; c++)
        {
            float x = _table.X + w * col[c];
            bool last = c == view.Columns.Length - 1;
            float cw = last ? w * (1f - col[c]) : w * (col[c + 1] - col[c]) - 10 * _s;
            Ext.DrawTextAt(g, view.Columns[c].ToUpperInvariant(), _fHead,
                new RectangleF(x, headerY, cw, 20 * _s), Theme.GlassMuted,
                last ? StringAlignment.Far : StringAlignment.Near);
        }

        using (var pen = new Pen(Color.FromArgb(22, 255, 255, 255), 1f * _s))
            g.DrawLine(pen, _table.X, _table.Y + 36 * _s, _table.Right, _table.Y + 36 * _s);

        float rowH = 44 * _s;
        float y = _table.Y + 40 * _s;
        int fit = Math.Max(1, (int)((_table.Bottom - y) / rowH));

        for (int i = 0; i < view.Rows.Length && i < fit; i++)
        {
            var row = view.Rows[i];
            float cy = y + i * rowH;

            if (i > 0)
                using (var pen = new Pen(Color.FromArgb(14, 255, 255, 255), 1f * _s))
                    g.DrawLine(pen, _table.X, cy, _table.Right, cy);

            float midY = cy + (rowH - 18 * _s) / 2f;

            for (int c = 0; c < row.Length && c < col.Length; c++)
            {
                float x = _table.X + w * col[c];
                bool last = c == row.Length - 1;
                float cw = last ? w * (1f - col[c]) : w * (col[c + 1] - col[c]) - 10 * _s;

                if (last)
                {
                    // money is right aligned plain; states (Active, Ongoing...) get the tag
                    if (row[c].StartsWith('৳'))
                        Ext.DrawTextAt(g, row[c], _fCellBold, new RectangleF(x, midY, cw, 18 * _s),
                            Theme.GlassText, StringAlignment.Far);
                    else
                        PaintPill(g, row[c], new RectangleF(x, midY - 2 * _s, cw, 22 * _s));
                    continue;
                }

                Ext.DrawTextAt(g, row[c], c == 0 ? _fCellBold : _fCell,
                    new RectangleF(x, midY, cw, 18 * _s),
                    c == 0 ? Theme.GlassText : Theme.GlassMuted, StringAlignment.Near);
            }
        }
    }

    private void PaintPill(Graphics g, string text, RectangleF area)
    {
        var tint = PillTint(text);
        var font = _fPill;
        float tw = g.MeasureString(text, font, PointF.Empty, StringFormat.GenericTypographic).Width;
        float pw = Math.Min(area.Width, tw + 22 * _s);
        var r = new RectangleF(area.Right - pw, area.Y + 1 * _s, pw, area.Height);

        g.FillRound(r, r.Height / 2f, Color.FromArgb(38, tint));
        Ext.DrawTextAt(g, text, _fPill, r, tint);
    }

    private void PaintModule(Graphics g, View view)
    {
        g.FillRound(_panel, 18 * _s, Theme.Glass);
        g.DrawRound(_panel, 18 * _s, Theme.GlassEdge, 1f * _s);

        Ext.DrawIcon(g, _nav[_active].Icon, _moduleIcon, Theme.AccentSoft, 2.2f * _s);

        Ext.DrawTextAt(g, view.Title, _fModule,
            new RectangleF(_panel.X, _moduleIcon.Bottom + 16 * _s, _panel.Width, 26 * _s),
            Color.White);
        Ext.DrawTextAt(g, "Click it again in the rail to open the manager window (add, edit, delete).",
            _fModuleSub,
            new RectangleF(_panel.X, _moduleIcon.Bottom + 44 * _s, _panel.Width, 22 * _s),
            Theme.GlassMuted);
    }

    private static Color RoleTint(string role) => role switch
    {
        "Super Admin" => Theme.Pink,
        "Admin" => Theme.AccentSoft,
        _ => Theme.Info
    };

    private static Color PillTint(string text) => text switch
    {
        "Super Admin" => Theme.Pink,
        "Admin" => Theme.AccentSoft,
        "Active" or "Completed" or "Confirmed" or "Ongoing" or "Available" or "Paid" => Theme.Ok,
        "Blocked" or "Rejected" or "Cancelled" => Theme.Bad,
        "Requested" or "Pending" or "Maintenance" => Theme.Warn,
        "Assigned" => Theme.Info,
        _ => Theme.GlassMuted
    };

    // ---------------------------------------------------------------- input

    private int HitTest(Point p)
    {
        if (_logout.Contains(p)) return HotLogout;
        for (int i = 0; i < _navRects.Length; i++)
            if (_navRects[i].Contains(p)) return i;
        return HotNone;
    }

    /// <summary>Part id for a rail item; null for items the Design view has no box for.</summary>
    private static string? NavCodeId(string label) => label switch
    {
        "Users & Logins" => "nav-users",
        "Cars" => "nav-cars",
        "Trips" or "Trip Requests" => "nav-trips",
        "Payments" => "nav-payments",
        "Reports" => "nav-reports",
        "Settings" => "nav-settings",
        "Ongoing Rides" => "nav-ongoing",
        _ => null
    };

    /// <summary>Part id for a summary card (Total Rides, Total Money, Commission, On Trip Now).</summary>
    private string? StatCodeId(int i)
    {
        if (i >= _statRects.Length) return null;
        if (_user.Role == UserRole.Admin) return "admin-stat";
        return i switch
        {
            0 => "stat-rides",
            1 => "stat-money",
            2 => "stat-commission",
            _ => "stat-ontrip"
        };
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        int hot = HitTest(e.Location);
        if (hot != _hot)
        {
            _hot = hot;
            Cursor = hot == HotNone ? Cursors.Default : Cursors.Hand;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hot != HotNone)
        {
            _hot = HotNone;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);

        int hit = HitTest(e.Location);
        if (hit == HotLogout)
        {
            LogoutRequested?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (hit >= 0)
        {
            if (hit != _active)
            {
                _active = hit;
                LayoutUi();
            }

            // every rail item except Dashboard opens that module's manager window
            if (hit > 0) ModuleRequested?.Invoke(this, _nav[hit].Label);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fBrand.Dispose(); _fBrandSub.Dispose(); _fNav.Dispose(); _fH1.Dispose(); _fSub.Dispose();
            _fChip.Dispose(); _fLabel.Dispose(); _fValue.Dispose(); _fNote.Dispose(); _fPanel.Dispose();
            _fHead.Dispose(); _fCell.Dispose(); _fCellBold.Dispose(); _fPill.Dispose(); _fAvatar.Dispose();
            _fModule.Dispose(); _fModuleSub.Dispose();
        }

        base.Dispose(disposing);
    }
}
