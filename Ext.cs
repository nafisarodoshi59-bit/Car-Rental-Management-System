using System.Drawing.Drawing2D;

namespace CarRentalManagement.UI;

/// <summary>Small GDI+ helpers: rounded rectangles, gradients, letter-spaced text and line icons.</summary>
internal static class Ext
{
    public static GraphicsPath Round(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0.5f)
        {
            path.AddRectangle(r);
            return path;
        }

        radius = Math.Min(radius, Math.Min(r.Width, r.Height) / 2f);
        float d = radius * 2f;

        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void FillRound(this Graphics g, RectangleF r, float radius, Color color)
    {
        using var path = Round(r, radius);
        using var brush = new SolidBrush(color);
        g.FillPath(brush, path);
    }

    public static void DrawRound(this Graphics g, RectangleF r, float radius, Color color, float width)
    {
        using var path = Round(r, radius);
        using var pen = new Pen(color, width);
        g.DrawPath(pen, path);
    }

    public static void FillRoundGradient(this Graphics g, RectangleF r, float radius, Color from, Color to)
    {
        using var path = Round(r, radius);
        using var brush = new LinearGradientBrush(
            new RectangleF(r.X, r.Y, Math.Max(r.Width, 1f), Math.Max(r.Height, 1f)), from, to, 0f);
        g.FillPath(brush, path);
    }

    /// <summary>Draws text with extra space between letters (like "L O G  I N" on the button).</summary>
    public static void DrawSpacedText(Graphics g, string text, Font font, RectangleF area, Color color,
        float spacing, StringAlignment align = StringAlignment.Center)
    {
        using var brush = new SolidBrush(color);
        using var fmt = new StringFormat(StringFormat.GenericTypographic);
        float total = 0f;
        foreach (char c in text)
            total += g.MeasureString(c.ToString(), font, PointF.Empty, fmt).Width + spacing;
        total -= spacing;

        float x = align switch
        {
            StringAlignment.Near => area.X,
            StringAlignment.Far => area.Right - total,
            _ => area.X + (area.Width - total) / 2f
        };

        float y = area.Y + (area.Height - font.GetHeight(g)) / 2f;
        foreach (char c in text)
        {
            string s = c.ToString();
            g.DrawString(s, font, brush, x, y, fmt);
            x += g.MeasureString(s, font, PointF.Empty, fmt).Width + spacing;
        }
    }

    public static void DrawTextAt(Graphics g, string text, Font font, RectangleF area, Color color,
        StringAlignment align = StringAlignment.Center)
    {
        // One line only. Without NoWrap a long login row (email + mobile) wraps to a
        // second line that falls outside the row and looks like an empty cell.
        using var brush = new SolidBrush(color);
        using var fmt = new StringFormat(StringFormat.GenericTypographic)
        {
            Alignment = align,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.EllipsisCharacter
        };
        g.DrawString(text, font, brush, area, fmt);
    }

    /// <summary>Simple stroke icons so the project needs no external icon files.</summary>
    public static void DrawIcon(Graphics g, string name, RectangleF r, Color color, float weight)
    {
        var saved = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(color, weight)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        float x = r.X, y = r.Y, w = r.Width, h = r.Height;

        switch (name)
        {
            case "mail":
            {
                using var p = Round(new RectangleF(x, y + h * 0.16f, w, h * 0.68f), w * 0.16f);
                g.DrawPath(pen, p);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.10f, y + h * 0.26f),
                    new PointF(x + w * 0.5f, y + h * 0.58f),
                    new PointF(x + w * 0.90f, y + h * 0.26f)
                });
                break;
            }
            case "phone":
            {
                using var p = Round(new RectangleF(x + w * 0.24f, y + h * 0.04f, w * 0.52f, h * 0.92f), w * 0.15f);
                g.DrawPath(pen, p);
                g.DrawLine(pen, x + w * 0.42f, y + h * 0.18f, x + w * 0.58f, y + h * 0.18f);
                break;
            }
            case "lock":
            {
                g.DrawArc(pen, x + w * 0.24f, y + h * 0.02f, w * 0.52f, h * 0.62f, 180, 180);
                using var p = Round(new RectangleF(x + w * 0.10f, y + h * 0.44f, w * 0.80f, h * 0.54f), w * 0.18f);
                g.DrawPath(pen, p);
                break;
            }
            case "eye":
            case "eye-off":
            {
                using var p = new GraphicsPath();
                p.AddBezier(new PointF(x, y + h * 0.5f), new PointF(x + w * 0.3f, y + h * 0.06f),
                    new PointF(x + w * 0.7f, y + h * 0.06f), new PointF(x + w, y + h * 0.5f));
                p.AddBezier(new PointF(x + w, y + h * 0.5f), new PointF(x + w * 0.7f, y + h * 0.94f),
                    new PointF(x + w * 0.3f, y + h * 0.94f), new PointF(x, y + h * 0.5f));
                g.DrawPath(pen, p);
                using (var b = new SolidBrush(color))
                    g.FillEllipse(b, x + w * 0.38f, y + h * 0.36f, w * 0.24f, w * 0.24f);
                if (name == "eye-off")
                    g.DrawLine(pen, x + w * 0.10f, y + h * 0.92f, x + w * 0.90f, y + h * 0.10f);
                break;
            }
            case "life":
            {
                g.DrawEllipse(pen, x, y, w, h);
                g.DrawEllipse(pen, x + w * 0.31f, y + h * 0.31f, w * 0.38f, h * 0.38f);
                g.DrawLine(pen, x + w * 0.5f, y, x + w * 0.5f, y + h * 0.28f);
                g.DrawLine(pen, x + w * 0.5f, y + h * 0.72f, x + w * 0.5f, y + h);
                break;
            }
            case "grid":
            {
                float q = w * 0.38f, gap = w * 0.24f;
                g.DrawRound(new RectangleF(x, y, q, q), q * 0.32f, color, weight);
                g.DrawRound(new RectangleF(x + q + gap, y, q, q), q * 0.32f, color, weight);
                g.DrawRound(new RectangleF(x, y + q + gap, q, q), q * 0.32f, color, weight);
                g.DrawRound(new RectangleF(x + q + gap, y + q + gap, q, q), q * 0.32f, color, weight);
                break;
            }
            case "users":
            case "user":
            {
                g.DrawEllipse(pen, x + w * 0.30f, y + h * 0.04f, w * 0.40f, h * 0.36f);
                using var body = new GraphicsPath();
                body.AddArc(x + w * 0.08f, y + h * 0.50f, w * 0.84f, h * 0.86f, 180, 180);
                g.DrawPath(pen, body);
                if (name == "users")
                {
                    g.DrawEllipse(pen, x + w * 0.72f, y + h * 0.14f, w * 0.26f, h * 0.26f);
                    g.DrawArc(pen, x + w * 0.68f, y + h * 0.52f, w * 0.34f, h * 0.44f, 270, 90);
                }
                break;
            }
            case "car":
            {
                using var body = Round(new RectangleF(x + w * 0.02f, y + h * 0.42f, w * 0.96f, h * 0.30f), h * 0.12f);
                g.DrawPath(pen, body);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.22f, y + h * 0.44f),
                    new PointF(x + w * 0.34f, y + h * 0.22f),
                    new PointF(x + w * 0.66f, y + h * 0.22f),
                    new PointF(x + w * 0.78f, y + h * 0.44f)
                });
                g.DrawEllipse(pen, x + w * 0.16f, y + h * 0.66f, w * 0.18f, h * 0.18f);
                g.DrawEllipse(pen, x + w * 0.66f, y + h * 0.66f, w * 0.18f, h * 0.18f);
                break;
            }
            case "trip":
            {
                g.DrawEllipse(pen, x + w * 0.02f, y + h * 0.10f, w * 0.24f, h * 0.24f);
                g.DrawEllipse(pen, x + w * 0.74f, y + h * 0.66f, w * 0.24f, h * 0.24f);
                g.DrawBezier(pen, new PointF(x + w * 0.14f, y + h * 0.36f),
                    new PointF(x + w * 0.14f, y + h * 0.92f), new PointF(x + w * 0.86f, y + h * 0.06f),
                    new PointF(x + w * 0.86f, y + h * 0.64f));
                break;
            }
            case "money":
            {
                using var p = Round(new RectangleF(x, y + h * 0.14f, w, h * 0.72f), w * 0.18f);
                g.DrawPath(pen, p);
                g.DrawEllipse(pen, x + w * 0.36f, y + h * 0.36f, w * 0.28f, h * 0.28f);
                break;
            }
            case "chart":
            {
                g.DrawLine(pen, x, y + h * 0.92f, x + w, y + h * 0.92f);
                g.DrawLine(pen, x + w * 0.18f, y + h * 0.92f, x + w * 0.18f, y + h * 0.48f);
                g.DrawLine(pen, x + w * 0.47f, y + h * 0.92f, x + w * 0.47f, y + h * 0.22f);
                g.DrawLine(pen, x + w * 0.76f, y + h * 0.92f, x + w * 0.76f, y + h * 0.62f);
                break;
            }
            case "gear":
            {
                g.DrawEllipse(pen, x + w * 0.30f, y + h * 0.30f, w * 0.40f, h * 0.40f);
                g.DrawEllipse(pen, x, y, w, h);
                break;
            }
            case "logout":
            {
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.46f, y + h * 0.06f),
                    new PointF(x + w * 0.10f, y + h * 0.06f),
                    new PointF(x + w * 0.10f, y + h * 0.94f),
                    new PointF(x + w * 0.46f, y + h * 0.94f)
                });
                g.DrawLine(pen, x + w * 0.40f, y + h * 0.5f, x + w * 0.94f, y + h * 0.5f);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.72f, y + h * 0.28f),
                    new PointF(x + w * 0.94f, y + h * 0.5f),
                    new PointF(x + w * 0.72f, y + h * 0.72f)
                });
                break;
            }
            case "check":
            {
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.10f, y + h * 0.54f),
                    new PointF(x + w * 0.40f, y + h * 0.84f),
                    new PointF(x + w * 0.90f, y + h * 0.18f)
                });
                break;
            }
            case "chat":
            {
                using var p = Round(new RectangleF(x, y + h * 0.10f, w, h * 0.66f), w * 0.22f);
                g.DrawPath(pen, p);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.28f, y + h * 0.74f),
                    new PointF(x + w * 0.24f, y + h * 0.96f),
                    new PointF(x + w * 0.52f, y + h * 0.76f)
                });
                break;
            }
        }

        g.Restore(saved);
    }
}
