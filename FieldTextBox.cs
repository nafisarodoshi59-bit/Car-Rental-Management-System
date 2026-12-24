namespace CarRentalManagement.UI;

/// <summary>
/// A border-less TextBox that paints its own placeholder text.
/// This is why the password hint never turns into dots - the placeholder is
/// drawn, not typed in, so UseSystemPasswordChar only masks real input.
/// </summary>
internal sealed class FieldTextBox : TextBox
{
    private const int WmPaint = 0x000F;

    public string Placeholder { get; set; } = string.Empty;

    public FieldTextBox()
    {
        BorderStyle = BorderStyle.None;
        AutoSize = false;
        BackColor = Theme.FieldFill;
        ForeColor = Theme.Ink;
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);

        if (m.Msg != WmPaint || !string.IsNullOrEmpty(Text) || string.IsNullOrEmpty(Placeholder))
            return;

        using var g = Graphics.FromHwnd(Handle);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        using var brush = new SolidBrush(Theme.Muted);
        var size = g.MeasureString(Placeholder, Font);
        g.DrawString(Placeholder, Font, brush, new PointF(1f, (Height - size.Height) / 2f));
    }
}
