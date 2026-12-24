using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Reflection;

namespace CarRentalManagement.UI;

/// <summary>A custom-painted page that can say where its clickable parts sit.</summary>
public interface IPartScreen
{
    /// <summary>Draws the whole page into a Graphics.</summary>
    void PaintTo(Graphics g);

    /// <summary>The box of one clickable part, or an empty rectangle when the part is not on this page.</summary>
    Rectangle PartRect(string part);
}

/// <summary>
/// One clickable part of a painted page (the email box, LOG IN HERE, a dashboard card,
/// CALL RIDE ...) as a real WinForms control, so it can be clicked in the Visual Studio
/// Design view: a single click selects the part, a double-click opens its handler in the
/// form's .cs file. The box is see-through: it paints the page under itself, then a
/// dashed violet outline and a name tag. In the running app it is hidden and the painted
/// page handles the clicks.
/// </summary>
public sealed class PartHotspot : Control
{
    private static readonly Lazy<bool> DesignerProcess = new(() =>
    {
        try
        {
            string name = Process.GetCurrentProcess().ProcessName;
            if (name.Contains("devenv", StringComparison.OrdinalIgnoreCase) ||
                name.Contains("DesignToolsServer", StringComparison.OrdinalIgnoreCase))
                return true;

            string? entry = Assembly.GetEntryAssembly()?.GetName().Name;
            return entry is not null &&
                   entry.Contains("DesignToolsServer", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    });

    private string _caption = string.Empty;
    private string _part = string.Empty;
    private bool _placing;

    [DefaultValue("")]
    public string Caption
    {
        get => _caption;
        set
        {
            _caption = value ?? string.Empty;
            Invalidate();
        }
    }

    /// <summary>The name the page's PartRect uses for this part ("login", "email", "nav1" ...).</summary>
    [DefaultValue("")]
    public string Part
    {
        get => _part;
        set
        {
            _part = value ?? string.Empty;
            AlignToPart();
            Invalidate();
        }
    }

    public PartHotspot()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        TabStop = false;
    }

    /// <summary>
    /// True inside the Visual Studio Designer. The out-of-process Designer runs the
    /// form's parts in DesignToolsServer.exe, so besides LicenseManager and DesignMode
    /// also ask the process and the entry assembly.
    /// </summary>
    public static bool IsDesignTime(Control c)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
        if (c.Site?.DesignMode == true) return true;
        return DesignerProcess.Value;
    }

    /// <summary>The form-level box that shows the page, or the painted page itself (as a parent).</summary>
    private Control? PageControl =>
        Parent is IPartScreen ? Parent :
        Parent?.Controls.OfType<Control>().FirstOrDefault(c => c is IPartScreen);

    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        if (Parent is Control host)
            host.Layout += (_, _) => AlignToPart();

        // the painted page re-lays out on resize and at another DPI: follow it
        if (PageControl is Control page && !ReferenceEquals(page, Parent))
            page.Layout += (_, _) => AlignToPart();

        AlignToPart();
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AlignToPart();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        AlignToPart();
    }

    /// <summary>
    /// Moves the box onto its part. The page recalculates its layout on resize and at
    /// another DPI, so the box follows the part instead of sitting on a fixed spot.
    /// </summary>
    private void AlignToPart()
    {
        if (_placing || string.IsNullOrEmpty(_part)) return;

        var host = Parent;
        var pageControl = PageControl;
        if (host is null || pageControl is not IPartScreen page) return;

        Rectangle r = page.PartRect(_part);
        if (r.IsEmpty) return;

        // child of the painted page: the part box is already in page coordinates.
        // brother of the painted page: move the part box by the page's own position.
        Rectangle want = host is IPartScreen
            ? r
            : new Rectangle(pageControl.Left + r.X, pageControl.Top + r.Y, r.Width, r.Height);

        if (Bounds == want) return;

        _placing = true;
        try { Bounds = want; }
        finally { _placing = false; }
    }

    /// <summary>
    /// Paints the page under the box, then a light violet tint. This runs every time the
    /// box paints, with no design-time test, so the box is always visible in Design view.
    /// In the running app the box is hidden, so it never paints.
    /// </summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        AlignToPart();

        var g = e.Graphics;
        var host = Parent;
        var pageControl = PageControl;

        if (host is not null && pageControl is IPartScreen page)
        {
            // the page's own (0, 0) in this box's coordinates
            int ox = host is IPartScreen ? 0 : pageControl.Left;
            int oy = host is IPartScreen ? 0 : pageControl.Top;

            var state = g.Save();
            try
            {
                g.TranslateTransform(ox - Left, oy - Top);
                page.PaintTo(g);
            }
            catch
            {
                // a half built page in the Designer must not hide the box
                g.Restore(state);
                using var fallback = new SolidBrush(Color.FromArgb(255, 44, 30, 82));
                g.FillRectangle(fallback, ClientRectangle);
                state = g.Save();
            }
            g.Restore(state);
        }
        else
        {
            using var fallback = new SolidBrush(Color.FromArgb(255, 44, 30, 82));
            g.FillRectangle(fallback, ClientRectangle);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var box = new RectangleF(1f, 1f, Width - 3f, Height - 3f);
        if (box.Width < 4f || box.Height < 4f) return;

        using (var path = Ext.Round(box, Math.Min(10f, box.Height / 2f)))
        {
            using (var tint = new SolidBrush(Color.FromArgb(34, 124, 58, 237)))
                g.FillPath(tint, path);

            using var pen = new Pen(Color.FromArgb(240, 124, 58, 237), 1.8f) { DashStyle = DashStyle.Dash };
            g.DrawPath(pen, path);
        }

        if (string.IsNullOrEmpty(_caption)) return;

        float fontSize = Math.Clamp(Math.Min(Width, Height) * 0.24f, 6.5f, 8.5f);
        using var font = new Font("Segoe UI", fontSize, FontStyle.Bold);
        var size = g.MeasureString(_caption, font);
        float tagWidth = Math.Min(size.Width + 10f, box.Width - 4f);
        if (tagWidth < 16f) return;

        var tag = new RectangleF(box.X + 3f, box.Y + 2f, tagWidth, size.Height + 3f);
        using var fill = new SolidBrush(Color.FromArgb(240, 92, 42, 190));
        g.FillRectangle(fill, tag);
        Ext.DrawTextAt(g, _caption, font, tag, Color.White, StringAlignment.Center);
    }
}
