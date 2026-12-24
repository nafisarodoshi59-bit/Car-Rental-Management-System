using System.Drawing.Drawing2D;
using CarRentalManagement.Data;
using CarRentalManagement.Forms;

namespace CarRentalManagement.UI;

/// <summary>
/// The page a customer gets after login: the two search boxes on top, a small map
/// of Dhaka under them, and one big CALL RIDE button. The fare comes from the two
/// places: a longer ride costs more, so every location has its own price.
/// It has no rail and no module links, so a customer has no way to reach the
/// Super Admin page.
/// </summary>
public sealed class RideScreen : Control, IPartScreen
{
    /// <summary>The places that are printed on the map picture, with where they sit.</summary>
    private static readonly (string Name, float X, float Y)[] Spots =
    {
        ("Gulshan 1", 0.62f, 0.24f),
        ("Banani",    0.62f, 0.34f),
        ("Uttara",    0.26f, 0.10f),
        ("Mirpur",    0.12f, 0.30f),
        ("Dhanmondi", 0.16f, 0.58f),
        ("Motijheel", 0.62f, 0.80f),
        ("Sadarghat", 0.26f, 0.88f),
    };

    /// <summary>
    /// Places in Dhaka. They are only suggestions while typing - any place of
    /// Dhaka can be typed into the two boxes.
    /// </summary>
    private static readonly string[] Dhaka =
    {
        "Gulshan 1", "Gulshan 2", "Banani", "Baridhara", "Bashundhara", "Uttara",
        "Airport", "Cantonment", "Mirpur", "Mirpur DOHS", "Kazipara", "Shewrapara",
        "Agargaon", "Sher-e-Bangla Nagar", "Shyamoli", "Kalyanpur", "Mohammadpur",
        "Dhanmondi", "Lalmatia", "Kalabagan", "Panthapath", "Farmgate", "Tejgaon",
        "Green Road", "Newmarket", "Azimpur", "Shahbagh", "Ramna", "Motijheel",
        "Paltan", "Malibagh", "Moghbazar", "Khilgaon", "Rampura", "Badda",
        "Aftabnagar", "Banasree", "Jatrabari", "Demra", "Kadamtali", "Postogola",
        "Shonir Akhra", "Sadarghat", "Keraniganj",
    };

    private readonly Account _user;

    private string _line = "Type a place, then tap CALL RIDE.";
    private bool _busy;

    private Font _fBrand = null!, _fBrandSub = null!, _fH1 = null!, _fSub = null!,
        _fArea = null!, _fPin = null!, _fBtn = null!, _fChip = null!, _fPlace = null!, _fPrice = null!;

    private float _s = 1f;

    private RectangleF _h1, _sub, _logout, _map, _status, _call, _fareCard;
    private static Image? _mapImage;
    private bool _hotCall, _hotLogout;

    private readonly TextBox _fromBox = new();
    private readonly TextBox _toBox = new();

    private string _fromName = "Gulshan 1";
    private string _toName = "Dhanmondi";
    private decimal _baseRate = 3200m;

    /// <summary>The CALL RIDE button was pressed and no ride is being found.</summary>
    public event EventHandler? CallRequested;

    public event EventHandler? LogoutRequested;

    /// <summary>Raised after the layout is recalculated (the Designer boxes follow it).</summary>
    public event EventHandler? LayoutChanged;

    /// <summary>Designer-only: the customer page with the demo customer, no SQL Server.</summary>
    public RideScreen() : this(DesignAccounts.Customer)
    {
    }

    internal RideScreen(Account user)
    {
        _user = user;

        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.ShellBottom;

        SearchBox(_fromBox, _fromName);
        SearchBox(_toBox, _toName);

        Controls.Add(_fromBox);
        Controls.Add(_toBox);

        RebuildFonts();
        LayoutUi();
    }

    /// <summary>The place the car comes to.</summary>
    public string FromName => Clean(_fromBox.Text, _fromName);

    /// <summary>The place the ride ends.</summary>
    public string ToName => Clean(_toBox.Text, _toName);

    /// <summary>The fare of this route: a longer ride costs more.</summary>
    public decimal CurrentPrice => Fare(_baseRate, Spot(FromName), Spot(ToName));

    public void SetLine(string text)
    {
        _line = text;
        Invalidate();
    }

    /// <summary>While true the button shows FINDING A CAR and ignores clicks.</summary>
    public void SetBusy(bool busy)
    {
        _busy = busy;
        _fromBox.Enabled = !busy;
        _toBox.Enabled = !busy;
        Invalidate();
    }

    /// <summary>The car that answered sets the base fare for the pop up.</summary>
    public void SetCar(decimal dailyRate)
    {
        if (dailyRate > 0) _baseRate = dailyRate;
        Invalidate();
    }

    /// <summary>
    /// The price of a route. The car rate is the price of a day in town; a short ride
    /// inside one area costs about a quarter of it, a ride across the city about twice.
    /// Two different places therefore give two different prices.
    /// </summary>
    private static decimal Fare(decimal rate, PointF a, PointF b) =>
        Math.Round(rate * (0.25m + (decimal)Distance(a, b) * 1.55m) / 10m) * 10m;

    private static float Distance(PointF a, PointF b)
    {
        float dx = a.X - b.X, dy = a.Y - b.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    private static string Clean(string text, string fallback) =>
        string.IsNullOrWhiteSpace(text) ? fallback : text.Trim();

    /// <summary>
    /// Where a place sits on the map picture. A place that is not printed on the
    /// picture gets its own fixed spot, taken from its name, so it does not move
    /// when you type it again.
    /// </summary>
    private static PointF Spot(string name)
    {
        foreach (var (spot, x, y) in Spots)
            if (string.Equals(spot, name, StringComparison.OrdinalIgnoreCase))
                return new PointF(x, y);

        uint h = 2166136261;
        foreach (char c in name.ToLowerInvariant())
            h = (h ^ c) * 16777619;

        float fx = 0.12f + (h & 0x7FFF) / 32767f * 0.76f;
        float fy = 0.12f + ((h >> 16) & 0x7FFF) / 32767f * 0.76f;
        return new PointF(fx, fy);
    }

    // ---------------------------------------------------------------- search boxes

    /// <summary>A dark box where any place of Dhaka can be typed or picked from the list.</summary>
    private void SearchBox(TextBox box, string start)
    {
        var names = new AutoCompleteStringCollection();
        names.AddRange(Dhaka);

        box.Text = start;
        box.BackColor = Color.FromArgb(38, 30, 66);
        box.ForeColor = Color.White;
        box.BorderStyle = BorderStyle.FixedSingle;
        box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        box.AutoCompleteSource = AutoCompleteSource.CustomSource;
        box.AutoCompleteCustomSource = names;
        box.Margin = Padding.Empty;

        box.TextChanged += (_, _) =>
        {
            _fromName = Clean(_fromBox.Text, _fromName);
            _toName = Clean(_toBox.Text, _toName);
            Invalidate();
        };
    }

    // ---------------------------------------------------------------- layout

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

    private void LayoutUi()
    {
        float s = DeviceDpi / 96f;
        if (Math.Abs(s - _s) > 0.001f || _fPlace is null)
        {
            _s = s;
            RebuildFonts();
        }

        float pad = 20 * s;

        _h1 = new RectangleF(pad, 26 * s, Width - pad * 2 - 96 * s, 34 * s);
        _sub = new RectangleF(pad, 60 * s, Width - pad * 2, 20 * s);
        _logout = new RectangleF(Width - pad - 86 * s, 30 * s, 86 * s, 30 * s);

        _call = new RectangleF(pad, Height - pad - 58 * s, Width - pad * 2, 58 * s);
        _status = new RectangleF(pad, _call.Y - 26 * s, Width - pad * 2, 20 * s);

        // ---- the two search boxes sit on top, right under the title
        float rowH = 26 * s;
        float pickY = 92 * s;

        float labelW = 44 * s;
        float boxX = pad + labelW + 6 * s;
        float boxW = Width - boxX - pad;

        _fromBox.Bounds = new Rectangle((int)boxX, (int)pickY, (int)boxW, (int)rowH);
        _toBox.Bounds = new Rectangle((int)boxX, (int)(pickY + rowH + 10 * s), (int)boxW, (int)rowH);

        // ---- the map fills the space under the boxes, down to the status line
        float mapTop = pickY + rowH * 2 + 10 * s + 14 * s;
        _map = new RectangleF(pad, mapTop, Width - pad * 2,
            Math.Max(130 * s, _status.Y - 12 * s - mapTop));

        // the fare card sits on the bottom edge of the map (route and price)
        _fareCard = new RectangleF(_map.X + 14 * s, _map.Bottom - 14 * s - 54 * s, _map.Width - 28 * s, 54 * s);

        if (_fromBox.Font != _fPlace) _fromBox.Font = _fPlace;
        if (_toBox.Font != _fPlace) _toBox.Font = _fPlace;

        Invalidate();
        LayoutChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The box of one clickable part. The Design view puts a see-through PartHotspot
    /// over each box, so every part can be clicked in Visual Studio.
    /// </summary>
    public Rectangle PartRect(string part)
    {
        RectangleF r = part switch
        {
            "logout" => _logout,
            "call" => _call,
            "fare" => _fareCard,
            "map" => _map,
            _ => RectangleF.Empty
        };

        return r.IsEmpty ? Rectangle.Empty : Rectangle.Round(r);
    }

    private void RebuildFonts()
    {
        float s = _s;
        _fBrand = Theme.Make(Theme.FontFamily, 11f * s, FontStyle.Bold);
        _fBrandSub = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Regular);
        _fH1 = Theme.Make(Theme.FontFamily, 17f * s, FontStyle.Bold);
        _fSub = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Regular);
        _fArea = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Regular);
        _fPin = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Bold);
        _fBtn = Theme.Make(Theme.FontFamily, 12f * s, FontStyle.Bold);
        _fChip = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Bold);
        _fPlace = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Regular);
        _fPrice = Theme.Make(Theme.FontFamily, 11f * s, FontStyle.Bold);

        if (_fromBox.Font != _fPlace) _fromBox.Font = _fPlace;
        if (_toBox.Font != _fPlace) _toBox.Font = _fPlace;
    }

    // ---------------------------------------------------------------- painting

    private PointF At(float fx, float fy) =>
        new(_map.X + _map.Width * fx, _map.Y + _map.Height * fy);

    protected override void OnPaint(PaintEventArgs e) => PaintTo(e.Graphics);

    /// <summary>Draws the whole page into a Graphics (OnPaint and the Design view boxes use it).</summary>
    public void PaintTo(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        PaintShell(g);
        PaintHeader(g);
        PaintPickers(g);
        PaintMap(g);
        PaintButton(g);
    }

    private void PaintShell(Graphics g)
    {
        using var brush = new LinearGradientBrush(
            new Rectangle(0, 0, Math.Max(Width, 1), Math.Max(Height, 1)),
            Theme.ShellTop, Theme.ShellBottom, 100f);
        g.FillRectangle(brush, ClientRectangle);

        using var glow = new GraphicsPath();
        float r = Math.Max(Width, 300) * 0.8f;
        glow.AddEllipse(Width - r * 0.8f, -r * 0.6f, r, r);
        using var path = new PathGradientBrush(glow)
        {
            CenterColor = Color.FromArgb(60, 124, 58, 237),
            SurroundColors = new[] { Color.FromArgb(0, 124, 58, 237) }
        };
        g.FillPath(path, glow);
    }

    private void PaintHeader(Graphics g)
    {
        // small logo mark + brand
        float d = 30 * _s;
        var logo = new RectangleF(20 * _s, 28 * _s, d, d);
        g.FillRoundGradient(logo, d * 0.32f, Theme.AccentSoft, Theme.Accent);
        Ext.DrawIcon(g, "car",
            new RectangleF(logo.X + d * 0.2f, logo.Y + d * 0.2f, d * 0.6f, d * 0.6f), Color.White, 1.5f * _s);

        Ext.DrawTextAt(g, "Call a ride", _fH1,
            new RectangleF(_h1.X + d + 10 * _s, _h1.Y, _h1.Width - d, _h1.Height),
            Color.White, StringAlignment.Near);
        Ext.DrawTextAt(g, $"{FirstName(_user.Name)}, your car comes to you.", _fSub,
            new RectangleF(_sub.X + d + 10 * _s, _sub.Y, _sub.Width - d, _sub.Height),
            Theme.GlassMuted, StringAlignment.Near);

        g.FillRound(_logout, _logout.Height / 2f, _hotLogout ? Theme.GlassStrong : Theme.Glass);
        float icon = 13 * _s;
        Ext.DrawIcon(g, "logout",
            new RectangleF(_logout.X + 12 * _s, _logout.Y + (_logout.Height - icon) / 2f, icon, icon),
            _hotLogout ? Theme.Pink : Theme.GlassMuted, 1.5f * _s);
        Ext.DrawTextAt(g, "Log out", _fChip,
            new RectangleF(_logout.X + 12 * _s + icon + 6 * _s, _logout.Y, 62 * _s, _logout.Height),
            _hotLogout ? Theme.Pink : Theme.GlassMuted, StringAlignment.Near);
    }

    private void PaintPickers(Graphics g)
    {
        Ext.DrawTextAt(g, "From", _fChip,
            new RectangleF(20 * _s, _fromBox.Top + 4 * _s, 44 * _s, 20 * _s),
            Theme.GlassMuted, StringAlignment.Near);
        Ext.DrawTextAt(g, "To", _fChip,
            new RectangleF(20 * _s, _toBox.Top + 4 * _s, 44 * _s, 20 * _s),
            Theme.GlassMuted, StringAlignment.Near);
    }

    private void PaintMap(Graphics g)
    {
        g.FillRound(_map, 20 * _s, Color.FromArgb(255, 20, 33, 43));
        g.DrawRound(_map, 20 * _s, Theme.GlassEdge, 1f * _s);

        var saved = g.Save();
        using (var clip = Ext.Round(_map, 20 * _s))
            g.SetClip(clip);

        // ---- the map picture that also sits behind the login card
        _mapImage ??= LoadMap();
        if (_mapImage != null)
        {
            float sc = Math.Max(_map.Width / _mapImage.Width, _map.Height / _mapImage.Height);
            float dw = _mapImage.Width * sc, dh = _mapImage.Height * sc;
            g.DrawImage(_mapImage, _map.X + (_map.Width - dw) / 2f, _map.Y + (_map.Height - dh) / 2f, dw, dh);
        }

        // a soft dark wash so the route and the names stay easy to read
        using (var shade = new SolidBrush(Color.FromArgb(96, 14, 10, 30)))
            g.FillRectangle(shade, _map);

        // ---- area names
        foreach (var (label, fx, fy) in new[]
        {
            ("Uttara", 0.24f, 0.06f), ("Mirpur", 0.06f, 0.30f), ("Gulshan", 0.62f, 0.18f),
            ("Banani", 0.62f, 0.34f), ("Dhanmondi", 0.10f, 0.56f), ("Motijheel", 0.62f, 0.80f),
            ("Sadarghat", 0.24f, 0.90f)
        })
        {
            Ext.DrawTextAt(g, label, _fArea,
                new RectangleF(At(fx, fy).X - 60 * _s, At(fx, fy).Y - 9 * _s, 120 * _s, 18 * _s),
                Color.FromArgb(190, 176, 164, 208));
        }

        // ---- the ride: the place typed in From -> the place typed in To
        var a = Spot(FromName);
        var b = Spot(ToName);
        var from = At(a.X, a.Y);
        var to = At(b.X, b.Y);

        using (var dashed = new Pen(Theme.AccentSoft, 3 * _s) { DashPattern = new[] { 4f, 4f }, DashCap = DashCap.Round })
            g.DrawBezier(dashed, from,
                new PointF(from.X + (to.X - from.X) * 0.25f, from.Y - _map.Height * 0.10f),
                new PointF(from.X + (to.X - from.X) * 0.65f, to.Y + _map.Height * 0.10f),
                to);

        // a car on the road
        var car = new RectangleF((from.X + to.X) / 2f - 14 * _s, (from.Y + to.Y) / 2f - 14 * _s, 30 * _s, 30 * _s);
        using (var dot = new SolidBrush(Color.FromArgb(210, 124, 58, 237)))
            g.FillEllipse(dot, car);
        Ext.DrawIcon(g, "car",
            new RectangleF(car.X + 7 * _s, car.Y + 7 * _s, 16 * _s, 16 * _s), Color.White, 1.6f * _s);

        Pin(g, to, ToName, Theme.AccentSoft, above: false);
        Pin(g, from, FromName, Theme.Ok, above: true);

        g.Restore(saved);

        // ---- city chip and the route card, drawn on the map
        var chip = new RectangleF(_map.X + 14 * _s, _map.Y + 14 * _s, 62 * _s, 24 * _s);
        g.FillRound(chip, 12 * _s, Theme.GlassStrong);
        Ext.DrawTextAt(g, "DHAKA", _fChip, chip, Theme.GlassText);

        var card = _fareCard;
        g.FillRound(card, 14 * _s, Color.FromArgb(220, 26, 20, 46));
        g.DrawRound(card, 14 * _s, Theme.GlassEdge, 1f * _s);

        float iconSz = 16 * _s;
        Ext.DrawIcon(g, "trip",
            new RectangleF(card.X + 14 * _s, card.Y + 10 * _s, iconSz, iconSz), Theme.AccentSoft, 1.6f * _s);
        Ext.DrawTextAt(g, $"{FromName}  →  {ToName}", _fPin,
            new RectangleF(card.X + 14 * _s + iconSz + 10 * _s, card.Y + 8 * _s, card.Width - 108 * _s, 18 * _s),
            Color.White, StringAlignment.Near);
        Ext.DrawTextAt(g, $"{Minutes(a, b)} minutes · {Km(a, b)} km", _fArea,
            new RectangleF(card.X + 14 * _s + iconSz + 10 * _s, card.Y + 28 * _s, card.Width - 108 * _s, 16 * _s),
            Theme.GlassMuted, StringAlignment.Near);

        // the fare for this route
        Ext.DrawTextAt(g, Money.Format(CurrentPrice), _fPrice,
            new RectangleF(card.Right - 96 * _s, card.Y + 8 * _s, 82 * _s, 20 * _s),
            _busy ? Theme.Warn : Color.White, StringAlignment.Far);
        Ext.DrawTextAt(g, _busy ? "please wait" : "fare", _fArea,
            new RectangleF(card.Right - 96 * _s, card.Y + 28 * _s, 82 * _s, 16 * _s),
            Theme.GlassMuted, StringAlignment.Far);
    }

    /// <summary>The map picture is about 22 km across, so this is a rough road distance.</summary>
    private static double Km(PointF a, PointF b) => Math.Round(Distance(a, b) * 22.0, 1);

    private static int Minutes(PointF a, PointF b) =>
        Math.Max(6, (int)Math.Round(Km(a, b) * 2.6 + 4));

    private void Pin(Graphics g, PointF p, string label, Color tint, bool above)
    {
        float r = 7 * _s;
        using (var ring = new SolidBrush(Color.FromArgb(70, tint)))
            g.FillEllipse(ring, p.X - r * 2.4f, p.Y - r * 2.4f, r * 4.8f, r * 4.8f);
        using (var dot = new SolidBrush(tint))
            g.FillEllipse(dot, p.X - r, p.Y - r, r * 2, r * 2);
        using (var white = new SolidBrush(Color.White))
            g.FillEllipse(white, p.X - r * 0.4f, p.Y - r * 0.4f, r * 0.8f, r * 0.8f);

        float w = 110 * _s, h = 18 * _s;
        float x = Math.Clamp(p.X - w / 2f, _map.X + 4 * _s, _map.Right - w - 4 * _s);
        float y = above ? p.Y - h - 16 * _s : p.Y + 14 * _s;
        Ext.DrawTextAt(g, label, _fPin, new RectangleF(x, y, w, h), Color.White);
    }

    private void PaintButton(Graphics g)
    {
        Ext.DrawTextAt(g, _line, _fSub, _status, Theme.GlassMuted, StringAlignment.Center);

        var from = _busy ? Theme.Accent : Theme.AccentSoft;
        var to = _busy ? Color.FromArgb(90, 70, 160) : Theme.Accent;
        g.FillRoundGradient(_call, _call.Height / 2f, from, to);

        if (!_busy && _hotCall)
            g.DrawRound(_call, _call.Height / 2f, Theme.GlassEdge, 1.5f * _s);

        float icon = 20 * _s;
        var carIcon = new RectangleF(_call.X + _call.Width / 2f - 92 * _s, _call.Y + (_call.Height - icon) / 2f, icon, icon);
        Ext.DrawIcon(g, "car", carIcon, Color.White, 1.7f * _s);

        Ext.DrawTextAt(g, _busy ? "FINDING A CAR…" : "CALL RIDE", _fBtn,
            new RectangleF(carIcon.Right + 10 * _s, _call.Y, _call.Width / 2f, _call.Height), Color.White);
    }

    private static Image? LoadMap()
    {
        using var stream = typeof(RideScreen).Assembly
            .GetManifestResourceStream("CarRentalManagement.Resources.map.jpg");
        if (stream == null) return null;

        using var temp = Image.FromStream(stream);
        return new Bitmap(temp);
    }

    private static string FirstName(string name)
    {
        int i = name.IndexOf(' ');
        return i < 0 ? name : name[..i];
    }

    // ---------------------------------------------------------------- input

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        bool call = _call.Contains(e.Location) && !_busy;
        bool log = _logout.Contains(e.Location);
        if (call == _hotCall && log == _hotLogout) return;

        _hotCall = call;
        _hotLogout = log;
        Cursor = call || log ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (!_hotCall && !_hotLogout) return;

        _hotCall = _hotLogout = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);

        if (_logout.Contains(e.Location))
        {
            LogoutRequested?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (_call.Contains(e.Location) && !_busy)
            CallRequested?.Invoke(this, EventArgs.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fBrand.Dispose(); _fBrandSub.Dispose(); _fH1.Dispose(); _fSub.Dispose();
            _fArea.Dispose(); _fPin.Dispose(); _fBtn.Dispose(); _fChip.Dispose();
            _fPlace.Dispose(); _fPrice.Dispose();
        }

        base.Dispose(disposing);
    }
}
