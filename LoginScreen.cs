using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text.RegularExpressions;

namespace CarRentalManagement.UI;

public enum LoginMode { Email, Mobile }

public sealed class LoginRequestedEventArgs : EventArgs
{
    public LoginRequestedEventArgs(LoginMode mode, string identifier, string password)
    {
        Mode = mode;
        Identifier = identifier;
        Password = password;
    }

    public LoginMode Mode { get; }
    public string Identifier { get; }
    public string Password { get; }
}

/// <summary>
/// The whole login screen: map background, the tall card with its violet ribbon,
/// the "Login" heading, two underline fields, the white pill button, the
/// "Log In via" row and Buffy doing his dumbbells on the ledge at the bottom.
/// Everything is custom painted so it looks the same at any DPI.
/// </summary>
public sealed class LoginScreen : Control, IPartScreen
{
    private const int HotNone = 0, HotMode = 1, HotEye = 2, HotLogin = 3, HotForgot = 4,
        HotHelp = 5, HotContact = 6, HotVia1 = 7, HotVia2 = 8, HotRegister = 9, HotRemember = 10;

    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);
    private static readonly Regex MobilePattern = new(@"^[0-9+\-\s]{6,20}$", RegexOptions.Compiled);

    private readonly FieldTextBox _idBox = new();
    private readonly FieldTextBox _passBox = new();
    private readonly MascotCar _car = new();
    private readonly System.Windows.Forms.Timer _tick = new() { Interval = 20 };
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

    private Font _fTitle = null!, _fBody = null!, _fSmall = null!, _fMode = null!,
        _fBtn = null!, _fLink = null!, _fPill = null!, _fBrand = null!, _fBrandSub = null!;
    private float _s = 1f, _lastTick, _max;

    private bool _mobile;
    private bool _reveal;
    private bool _rememberMe;
    private float _leaving = -1f;
    private LoginRequestedEventArgs? _pending;
    private int _hot = HotNone;
    private string? _error;

    private RectangleF _card, _titleRow, _mode, _idField, _passField, _eye, _remember, _forgot, _register, _login,
        _via, _via1, _via2, _robotRect, _help, _contact, _brand, _bottomZone;

    private static Image? _map;

    public event EventHandler<LoginRequestedEventArgs>? LoginRequested;

    /// <summary>The person clicked "Create account" on the login card.</summary>
    public event EventHandler? RegisterRequested;

    /// <summary>Raised after the layout is recalculated (the Designer boxes follow it).</summary>
    public event EventHandler? LayoutChanged;

    public LoginScreen()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Opaque(Theme.WashBottom);

        _idBox.Placeholder = "Email or Mobile";
        _passBox.Placeholder = "Password";
        _passBox.UseSystemPasswordChar = true;

        _idBox.TextChanged += (_, _) => ClearError();
        _passBox.TextChanged += (_, _) => ClearError();
        _idBox.GotFocus += (_, _) => Invalidate();
        _idBox.LostFocus += (_, _) => Invalidate();
        _passBox.GotFocus += (_, _) => Invalidate();
        _passBox.LostFocus += (_, _) => Invalidate();

        // mobile mode only accepts digits and dialling characters
        _idBox.KeyPress += (_, e) =>
        {
            if (!_mobile) return;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '-' && e.KeyChar != ' ')
                e.Handled = true;
        };

        Controls.Add(_idBox);
        Controls.Add(_passBox);

        _tick.Tick += OnTick;
        _tick.Start();

        // fonts at the default scale, so the page can paint before the first resize
        // (the Designer and a 100% display never change the scale)
        RebuildFonts();
    }

    /// <summary>The size the window should open at (phone shaped), scaled for the current DPI.</summary>
    public Size DesignSize => new((int)(400 * _s), (int)(800 * _s));

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutUi();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        LayoutUi();
        _idBox.Focus();
    }

    // ---------------------------------------------------------------- layout

    /// <summary>
    /// Picks the largest layout scale that still fits inside the desktop, then re-lays out.
    /// DPI alone is not enough: at 150% the phone shape would be 600x1200 and get cut off.
    /// </summary>
    public void FitTo(Size available)
    {
        float dpi = DeviceDpi / 96f;
        float fit = Math.Min((available.Height - 80f) / 800f, (available.Width - 80f) / 400f);
        _max = Math.Clamp(Math.Min(dpi, fit), 0.70f, 1.60f);
        LayoutUi();
    }

    private void LayoutUi()
    {
        float s = _max > 0f ? _max : DeviceDpi / 96f;
        if (Math.Abs(s - _s) > 0.001f || _fTitle is null)
        {
            _s = s;
            RebuildFonts();
        }

        float pad = 24 * s;
        float cardW = Math.Min(Width - 48 * s, 330 * s);
        float titleH = 44 * s, fieldH = 48 * s, gap = 16 * s, rememberH = 24 * s, forgotH = 22 * s,
            btnH = 52 * s, viaH = 28 * s, ledgeH = 34 * s, zoneH = 92 * s, brandH = 62 * s;

        float cardH = pad * 2 + brandH + 12 * s + titleH + 10 * s + fieldH + gap + fieldH + 6 * s +
                      rememberH + 4 * s + forgotH +
                      10 * s + btnH + 12 * s + viaH + (zoneH - ledgeH) + ledgeH - pad;

        float cardX = (Width - cardW) / 2f;
        float cardY = (Height - cardH) / 2f - 16 * s;
        _card = new RectangleF(cardX, cardY, cardW, cardH);

        float cx = cardX + pad;
        float cw = cardW - pad * 2;
        float y = cardY + pad;

        // app name, centred at the top of the card, above the Login heading
        _brand = new RectangleF(cx, y, cw, brandH);
        y += brandH + 12 * s;

        _titleRow = new RectangleF(cx, y, cw, titleH);
        _mode = new RectangleF(cx + cw * 0.42f, y, cw * 0.58f, titleH);
        y += titleH + 14 * s;

        _idField = new RectangleF(cx, y, cw, fieldH); y += fieldH + gap;
        _passField = new RectangleF(cx, y, cw, fieldH); y += fieldH + 6 * s;

        _remember = new RectangleF(cx, y, cw, rememberH); y += rememberH + 4 * s;

        _forgot = new RectangleF(cx, y, cw, forgotH);
        _register = new RectangleF(cx, y, cw * 0.58f, forgotH);
        y += forgotH + 10 * s;
        _login = new RectangleF(cx, y, cw, btnH); y += btnH + 12 * s;
        _via = new RectangleF(cx, y, cw, viaH);

        // Code mode: the whole bottom band of the card (Log In via row, car, ledge)
        // is one clickable box -> "login-car"
        _bottomZone = new RectangleF(_card.X, _login.Bottom + 4 * s, _card.Width, _card.Bottom - _login.Bottom - 4 * s);

        float sc = 28 * s;
        _via2 = new RectangleF(_via.Right - sc, _via.Y + (_via.Height - sc) / 2f, sc, sc);
        _via1 = new RectangleF(_via2.X - 10 * s - sc, _via2.Y, sc, sc);

        _robotRect = new RectangleF(cardX, cardY + cardH - zoneH, 150 * s, zoneH);
        _car.Bounds = _robotRect;

        _eye = new RectangleF(_passField.Right - 42 * s, _passField.Y + (_passField.Height - 19 * s) / 2f, 20 * s, 19 * s);

        float pillH = 40 * s;
        float pillY = Height - 30 * s - pillH;
        _help = new RectangleF(18 * s, pillY, 128 * s, pillH);
        _contact = new RectangleF(Width - 18 * s - 128 * s, pillY, 128 * s, pillH);

        PlaceBox(_idBox, _idField, 46 * s, 16 * s);
        PlaceBox(_passBox, _passField, 46 * s, 40 * s);

        Invalidate();
        LayoutChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The box of one clickable login part. The Design view puts a see-through
    /// PartHotspot over each box, so every part can be clicked in Visual Studio.
    /// </summary>
    public Rectangle PartRect(string part)
    {
        RectangleF r = part switch
        {
            "mode" => _mode,
            "email" => _idField,
            "password" => _passField,
            "remember" => _remember,
            "create" => new RectangleF(_forgot.X, _forgot.Y, _forgot.Width * 0.52f, _forgot.Height),
            "forgot" => new RectangleF(_forgot.X + _forgot.Width * 0.55f, _forgot.Y, _forgot.Width * 0.45f, _forgot.Height),
            "login" => _login,
            "google" => _via1,
            "facebook" => _via2,
            "car" => _bottomZone,
            "help" => _help,
            "contact" => _contact,
            _ => RectangleF.Empty
        };

        return r.IsEmpty ? Rectangle.Empty : Rectangle.Round(r);
    }

    private void PlaceBox(FieldTextBox box, RectangleF field, float leftPad, float rightPad)
    {
        box.Font = _fBody;
        box.Height = box.PreferredHeight;
        box.Left = (int)(field.X + leftPad);
        box.Top = (int)(field.Y + (field.Height - box.Height) / 2f);
        box.Width = Math.Max(20, (int)(field.Width - leftPad - rightPad));
    }

    private void RebuildFonts()
    {
        float s = _s;
        _fTitle = Theme.Make(Theme.FontFamily, 19f * s, FontStyle.Regular);
        _fBody = Theme.Make(Theme.FontFamily, 10.5f * s, FontStyle.Regular);
        _fSmall = Theme.Make(Theme.FontFamily, 9f * s, FontStyle.Regular);
        _fMode = Theme.Make(Theme.FontFamily, 8.5f * s, FontStyle.Bold);
        _fBtn = Theme.Make(Theme.FontFamily, 10f * s, FontStyle.Bold);
        _fLink = Theme.Make(Theme.FontFamily, 9f * s, FontStyle.Bold);
        _fPill = Theme.Make(Theme.FontFamily, 9.5f * s, FontStyle.Bold);
        _fBrand = Theme.Make(Theme.FontFamily, 15f * s, FontStyle.Bold);
        _fBrandSub = Theme.Make(Theme.FontFamily, 6.5f * s, FontStyle.Bold);
    }

    // ---------------------------------------------------------------- animation

    private void OnTick(object? sender, EventArgs e)
    {
        float now = (float)_clock.Elapsed.TotalSeconds;
        float dt = now - _lastTick;
        _lastTick = now;
        if (dt <= 0f || dt > 0.25f) dt = 0.02f;

        // parking spots: right when idle, a quarter in while the email/mobile
        // box is typed, another quarter left while the password is typed
        _car.SetHome(_passBox.Focused ? 0.28f : _idBox.Focused ? 0.55f : 0.85f);

        _robotRect.X = _card.X + (_card.Width - _robotRect.Width) * _car.Spot;
        _robotRect.Y = _card.Bottom - _robotRect.Height;
        _car.Bounds = _robotRect;

        _car.Update(dt);

        // while leaving, the whole screen is dirty (the card is not the only thing moving)
        if (_leaving >= 0f)
        {
            Invalidate();

            // the car is out of frame (or it is taking too long): now open the dashboard
            if (_car.Spot <= -0.5f || now - _leaving > 1.4f)
            {
                _leaving = -1f;
                var request = _pending;
                _pending = null;
                if (request is not null)
                    LoginRequested?.Invoke(this, request);
            }

            return;
        }

        Invalidate(Rectangle.Round(new RectangleF(
            _card.X - 4 * _s, _card.Bottom - _robotRect.Height - 6 * _s, _card.Width + 8 * _s, _robotRect.Height + 14 * _s)));
    }

    // ---------------------------------------------------------------- painting

    protected override void OnPaint(PaintEventArgs e) => PaintTo(e.Graphics);

    /// <summary>
    /// Draws the whole login page into a Graphics. OnPaint calls it, and the Design view
    /// boxes call it to paint the page under themselves.
    /// </summary>
    public void PaintTo(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        PaintBackground(g);
        PaintCard(g);
        PaintBrand(g);
        PaintTitle(g);
        PaintField(g, _idField, _mobile ? "phone" : "mail", _idBox.Focused);
        PaintField(g, _passField, "lock", _passBox.Focused);
        Ext.DrawIcon(g, _reveal ? "eye-off" : "eye", _eye,
            _hot == HotEye ? Theme.Accent : Theme.Icon, 1.6f * _s);
        PaintRemember(g);
        Ext.DrawTextAt(g, "Create account", _fLink, _register,
            _hot == HotRegister ? Theme.Pink : Theme.Accent, StringAlignment.Near);
        Ext.DrawTextAt(g, "Forgot Password?", _fLink, _forgot,
            _hot == HotForgot ? Theme.Pink : Theme.Accent, StringAlignment.Far);
        PaintLogin(g);
        PaintVia(g);
        PaintMascot(g);
        PaintPills(g);

        if (!string.IsNullOrEmpty(_error))
            Ext.DrawTextAt(g, _error, _fSmall,
                new RectangleF(_card.X - 10 * _s, _card.Bottom + 8 * _s, _card.Width + 20 * _s, 24 * _s), Theme.Error);
    }

    private void PaintBackground(Graphics g)
    {
        _map ??= LoadMap();
        if (_map != null)
        {
            float sc = Math.Max((float)Width / _map.Width, (float)Height / _map.Height);
            float dw = _map.Width * sc, dh = _map.Height * sc;
            g.DrawImage(_map, (Width - dw) / 2f, (Height - dh) / 2f, dw, dh);
        }

        using var wash = new LinearGradientBrush(
            new Rectangle(0, 0, Math.Max(Width, 1), Math.Max(Height, 1)), Theme.WashTop, Theme.WashBottom, 90f);
        g.FillRectangle(wash, ClientRectangle);
    }

    private static Image? LoadMap()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream("CarRentalManagement.Resources.map.jpg");
        if (stream == null) return null;
        using var temp = Image.FromStream(stream);
        return new Bitmap(temp);
    }

    private void PaintCard(Graphics g)
    {
        float radius = 22 * _s;
        for (int i = 6; i >= 1; i--)
        {
            var r = RectangleF.Inflate(_card, i * 2f * _s, i * 2f * _s);
            r.Offset(0, 3 * _s);
            using var path = Ext.Round(r, radius + i * 2f * _s);
            using var brush = new SolidBrush(Color.FromArgb(9, 24, 12, 50));
            g.FillPath(brush, path);
        }

        using var cardPath = Ext.Round(_card, radius);
        using (var brush = new LinearGradientBrush(_card, Theme.CardTop, Theme.CardBottom, 90f))
            g.FillPath(brush, cardPath);

        var clip = g.Save();
        g.SetClip(cardPath);
        PaintRibbon(g);
        g.Restore(clip);

        g.DrawRound(_card, radius, Theme.CardEdge, 1f * _s);
    }

    /// <summary>The angular violet ribbon running down the right edge of the card.</summary>
    private void PaintRibbon(Graphics g)
    {
        float s = _s;
        var zig = new[]
        {
            new PointF(_card.Right - 40 * s, _card.Y - 24 * s),
            new PointF(_card.Right - 96 * s, _card.Y + _card.Height * 0.26f),
            new PointF(_card.Right - 16 * s, _card.Y + _card.Height * 0.52f),
            new PointF(_card.Right - 96 * s, _card.Y + _card.Height * 0.78f),
            new PointF(_card.Right - 28 * s, _card.Bottom + 24 * s)
        };

        using (var pen = new Pen(Theme.Ribbon, 58 * s) { LineJoin = LineJoin.Miter, MiterLimit = 4f })
            g.DrawLines(pen, zig);

        var shine = new PointF[zig.Length];
        for (int i = 0; i < zig.Length; i++) shine[i] = new PointF(zig[i].X - 9 * s, zig[i].Y);
        using (var pen = new Pen(Color.FromArgb(18, 255, 255, 255), 14 * s) { LineJoin = LineJoin.Miter, MiterLimit = 4f })
            g.DrawLines(pen, shine);
    }

    private void PaintBrand(Graphics g)
    {
        float s = _s;
        const string first = "On The ";
        const string accent = "Go";

        // two-tone wordmark: "On The" in ink, "Go" in the brand violet
        float wordH = 30 * s;
        var line = new RectangleF(_brand.X, _brand.Y, _brand.Width, wordH);
        Ext.DrawTextAt(g, first, _fBrand, line, Theme.Ink, StringAlignment.Near);

        float x = _brand.X + g.MeasureString(first, _fBrand).Width;
        Ext.DrawTextAt(g, accent, _fBrand, new RectangleF(x, line.Y, _brand.Right - x, wordH),
            Theme.Accent, StringAlignment.Near);

        // caption under it, clear of the wordmark descenders
        Ext.DrawSpacedText(g, "CAR RENTAL SERVICE", _fBrandSub,
            new RectangleF(_brand.X, line.Bottom + 6 * s, _brand.Width, 14 * s),
            Theme.Muted, 1.4f * s, StringAlignment.Near);
    }

    private void PaintTitle(Graphics g)
    {
        // taller paint box than the layout row: GDI+ clips a font's descender (the "g")
        // when the box is only just as tall as the line height.
        Ext.DrawTextAt(g, "Login", _fTitle, RectangleF.Inflate(_titleRow, 0, 7 * _s),
            Theme.Ink, StringAlignment.Near);
        Ext.DrawTextAt(g, _mobile ? "Use email" : "Use mobile", _fMode, _mode,
            _hot == HotMode ? Theme.Pink : Theme.Accent, StringAlignment.Far);
    }

    private void PaintField(Graphics g, RectangleF field, string icon, bool focused)
    {
        g.FillRound(field, 10 * _s, Theme.FieldFill);

        float iconSize = 18 * _s;
        Ext.DrawIcon(g, icon, new RectangleF(field.X + 15 * _s, field.Y + (field.Height - iconSize) / 2f, iconSize, iconSize),
            focused ? Theme.AccentSoft : Theme.Icon, 1.6f * _s);

        var line = new RectangleF(field.X + 12 * _s, field.Bottom - 1.2f * _s, field.Width - 24 * _s, 1.2f * _s);
        using var brush = new SolidBrush(focused ? Theme.Accent : Theme.FieldEdge);
        g.FillRectangle(brush, line);
    }

    /// <summary>The "Remember me" tick box: email and password come back next time.</summary>
    private void PaintRemember(Graphics g)
    {
        float s = _s;
        float box = 16 * s;
        var r = new RectangleF(_remember.X, _remember.Y + (_remember.Height - box) / 2f, box, box);

        g.FillRound(r, 4 * s, _rememberMe ? Theme.Accent : Theme.FieldFill);
        g.DrawRound(r, 4 * s, _rememberMe ? Theme.Accent : Theme.FieldEdge, 1f * s);

        if (_rememberMe)
        {
            using var pen = new Pen(Color.White, 1.8f * s)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            g.DrawLines(pen, new[]
            {
                new PointF(r.X + box * 0.24f, r.Y + box * 0.54f),
                new PointF(r.X + box * 0.44f, r.Y + box * 0.74f),
                new PointF(r.X + box * 0.78f, r.Y + box * 0.28f)
            });
        }

        Ext.DrawTextAt(g, "Remember me", _fSmall,
            new RectangleF(r.Right + 8 * s, _remember.Y, _remember.Width - box - 8 * s, _remember.Height),
            _hot == HotRemember ? Theme.Pink : Theme.Muted, StringAlignment.Near);
    }

    private void PaintLogin(Graphics g)
    {
        var r = _login;
        if (_hot == HotLogin) r.Inflate(1f * _s, 1f * _s);
        float radius = r.Height / 2f;

        using (var shadow = new SolidBrush(Color.FromArgb(24, 48, 22, 96)))
            g.FillRound(new RectangleF(r.X, r.Y + 4 * _s, r.Width, r.Height), radius, Color.FromArgb(24, 48, 22, 96));

        g.FillRound(r, radius, Color.White);

        Ext.DrawSpacedText(g, "LOG IN HERE", _fBtn,
            new RectangleF(r.X + 24 * _s, r.Y, r.Width - 64 * _s, r.Height), Theme.Accent, 1.6f * _s, StringAlignment.Near);

        float a = 5.6f * _s;
        var c = new PointF(r.Right - 26 * _s, r.Y + r.Height / 2f);
        using var pen = new Pen(Theme.Accent, 2.1f * _s)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        g.DrawLines(pen, new[]
        {
            new PointF(c.X - a * 0.55f, c.Y - a),
            new PointF(c.X + a * 0.55f, c.Y),
            new PointF(c.X - a * 0.55f, c.Y + a)
        });
    }

    private void PaintVia(Graphics g)
    {
        Ext.DrawTextAt(g, "Log In via", _fMode, _via, Theme.Muted, StringAlignment.Near);
        PaintSocial(g, _via1, "G", HotVia1);
        PaintSocial(g, _via2, "f", HotVia2);
    }

    private void PaintSocial(Graphics g, RectangleF r, string glyph, int id)
    {
        g.FillRound(r, r.Width / 2f, _hot == id ? Theme.Accent : Color.White);
        g.DrawRound(r, r.Width / 2f, Theme.FieldEdge, 1f * _s);
        Ext.DrawTextAt(g, glyph, _fBtn, r, _hot == id ? Color.White : Theme.Accent);
    }

    private void PaintMascot(Graphics g)
    {
        float radius = 22 * _s;
        using var cardPath = Ext.Round(_card, radius);
        var clip = g.Save();
        g.SetClip(cardPath);

        PaintLedge(g);
        _car.Draw(g, _s);

        g.Restore(clip);
    }

    /// <summary>The violet shelf Buffy rests his arms on, at the bottom of the card.</summary>
    private void PaintLedge(Graphics g)
    {
        var ledge = new RectangleF(_card.X, _card.Bottom - 30 * _s, _card.Width, 30 * _s);
        using (var brush = new LinearGradientBrush(
                   new RectangleF(ledge.X, ledge.Y - 1, Math.Max(ledge.Width, 1f), Math.Max(ledge.Height, 1f)),
                   Theme.LedgeTop, Theme.LedgeBottom, 90f))
            g.FillRectangle(brush, ledge);

        using var line = new Pen(Color.FromArgb(90, 255, 255, 255), 1f * _s);
        g.DrawLine(line, ledge.X, ledge.Y, ledge.Right, ledge.Y);
    }

    private void PaintPills(Graphics g)
    {
        PaintPill(g, _help, "life", "Need Help?", HotHelp);
        PaintPill(g, _contact, "chat", "Contact Us", HotContact);
    }

    private void PaintPill(Graphics g, RectangleF r, string icon, string label, int id)
    {
        float radius = r.Height / 2f;
        g.FillRound(r, radius, Color.FromArgb(_hot == id ? 82 : 56, 255, 255, 255));
        g.DrawRound(r, radius, Color.FromArgb(74, 255, 255, 255), 1f * _s);

        float iconSize = 15 * _s;
        var font = _fPill;
        var size = g.MeasureString(label, font, PointF.Empty, StringFormat.GenericTypographic);
        float total = iconSize + 7 * _s + size.Width;
        float startX = r.X + (r.Width - total) / 2f;

        Ext.DrawIcon(g, icon, new RectangleF(startX, r.Y + (r.Height - iconSize) / 2f, iconSize, iconSize), Color.White, 1.5f * _s);
        Ext.DrawTextAt(g, label, font, new RectangleF(startX + iconSize + 7 * _s, r.Y, size.Width + 2, r.Height),
            Color.White, StringAlignment.Near);
    }

    // ---------------------------------------------------------------- input

    private int HitTest(Point p)
    {
        if (_mode.Contains(p)) return HotMode;
        if (_eye.Contains(p)) return HotEye;
        if (_login.Contains(p)) return HotLogin;
        if (_remember.Contains(p)) return HotRemember;
        if (_register.Contains(p)) return HotRegister;
        if (_forgot.Contains(p)) return HotForgot;
        if (_help.Contains(p)) return HotHelp;
        if (_contact.Contains(p)) return HotContact;
        if (_via1.Contains(p)) return HotVia1;
        if (_via2.Contains(p)) return HotVia2;
        return HotNone;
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

        if (_idField.Contains(e.Location) && !_eye.Contains(e.Location)) _idBox.Focus();
        else if (_passField.Contains(e.Location) && !_eye.Contains(e.Location)) _passBox.Focus();

        switch (HitTest(e.Location))
        {
            case HotMode:
                _mobile = !_mobile;
                _idBox.Clear();
                _idBox.Placeholder = _mobile ? "Mobile Number" : "Email or Mobile";
                _error = null;
                Invalidate();
                break;
            case HotEye:
                _reveal = !_reveal;
                _passBox.UseSystemPasswordChar = !_reveal;
                Invalidate();
                break;
            case HotLogin:
                Submit();
                break;
            case HotRemember:
                _rememberMe = !_rememberMe;
                Invalidate();
                break;
            case HotRegister:
                RegisterRequested?.Invoke(this, EventArgs.Empty);
                break;
            case HotForgot:
                ShowInfo("Reset password", "A reset link would be sent to your registered email.\n(Database connection comes next.)");
                break;
            case HotVia1:
            case HotVia2:
                ShowInfo("Social sign in", "Google / Facebook sign in plugs in after the database is wired up.");
                break;
            case HotHelp:
                ShowInfo("Need help?", "Call the rental desk: 01700-000000\nMail: support@onthego.com");
                break;
            case HotContact:
                ShowInfo("Contact us", "Head office: AIUB Campus, Kuril, Dhaka.\nOpen 9:00 AM - 9:00 PM.");
                break;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter)
        {
            if (_idBox.Focused)
            {
                _passBox.Focus();
                return true;
            }

            Submit();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Submit()
    {
        string identifier = _idBox.Text.Trim();
        string password = _passBox.Text;

        if (identifier.Length == 0)
        {
            Fail(_mobile ? "Please enter your mobile number." : "Please enter your email or mobile number.");
            return;
        }

        if (_mobile)
        {
            if (!MobilePattern.IsMatch(identifier))
            {
                Fail("That does not look like a mobile number.");
                return;
            }
        }
        else if (!EmailPattern.IsMatch(identifier) && !MobilePattern.IsMatch(identifier))
        {
            Fail("That does not look like an email or mobile number.");
            return;
        }

        if (password.Length < 4)
        {
            Fail("Password must be at least 4 characters.");
            return;
        }

        // the car drives out of the card first; the dashboard is only opened
        // once it has left the frame (see OnTick), so the move is actually seen
        _error = null;
        _car.DriveOff();
        _leaving = (float)_clock.Elapsed.TotalSeconds;
        var mode = _mobile || !identifier.Contains('@') ? LoginMode.Mobile : LoginMode.Email;
        _pending = new LoginRequestedEventArgs(mode, identifier, password);
        Invalidate();
    }

    private void Fail(string message)
    {
        _error = message;
        _leaving = -1f;
        _pending = null;
        Invalidate();
    }

    private void ClearError()
    {
        if (_error == null) return;
        _error = null;
        Invalidate();
    }

    private void ShowInfo(string title, string text) =>
        MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public void ClearPassword() => _passBox.Clear();

    /// <summary>Whether the "Remember me" box is ticked.</summary>
    public bool RememberMe => _rememberMe;

    /// <summary>Ticks the box, so the next save keeps the password too.</summary>
    public void SetRemember(bool on)
    {
        _rememberMe = on;
        Invalidate();
    }

    /// <summary>Fills the id box (and the password, when one was remembered).</summary>
    public void Prefill(string identifier, string? password = null)
    {
        if (string.IsNullOrWhiteSpace(identifier)) return;

        _idBox.Text = identifier;

        if (!string.IsNullOrEmpty(password))
        {
            _passBox.Text = password;
            _passBox.Focus();
            _passBox.SelectAll();
        }
        else
        {
            _passBox.Focus();
        }
    }

    /// <summary>Lets the form report a failed sign-in under the fields.</summary>
    public void ShowError(string message) => Fail(message);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tick.Stop();
            _tick.Dispose();
            _fTitle.Dispose();
            _fBody.Dispose();
            _fSmall.Dispose();
            _fMode.Dispose();
            _fBtn.Dispose();
            _fLink.Dispose();
            _fPill.Dispose();
            _fBrand.Dispose();
            _fBrandSub.Dispose();
        }

        base.Dispose(disposing);
    }
}
