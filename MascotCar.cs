using System.Drawing.Drawing2D;

namespace CarRentalManagement.UI;

/// <summary>
/// The little red rental car that drives along the ledge at the bottom of the card.
/// - It is always "running": a small engine tremble plus exhaust puffs from the
///   pipe under the rear, so it reads as switched on while standing.
/// - It parks on the right when nothing is focused, a quarter of the way in while
///   the email/mobile box is typed, and another quarter further left for the password.
/// - <see cref="DriveOff"/> sends it out of frame on the left, and it returns from
///   the right afterwards.
/// Drawn in a 150 x 104 design box and placed along its track by the screen.
/// </summary>
internal sealed class MascotCar
{
    private const float DesignW = 150f;
    private const float DesignH = 104f;

    public RectangleF Bounds { get; set; }

    private float _spot = 0.85f;       // where it is parked (0 = left, 1 = right)
    private float _targetSpot = 0.85f;
    private float _home = 0.85f;
    private bool _going;
    private float _time;

    public float Spot => _spot;

    /// <summary>The parking spot for the current field (0 left .. 1 right).</summary>
    public void SetHome(float home)
    {
        _home = Math.Clamp(home, 0f, 1f);
        if (!_going) _targetSpot = _home;
    }

    /// <summary>Floor it off the left edge, then come back in from the right.</summary>
    public void DriveOff()
    {
        _going = true;
        _targetSpot = -0.5f;
    }

    public void Update(float dt)
    {
        _time += dt;

        if (_going)
        {
            _spot -= dt * 1.9f;
            if (_spot <= -0.55f)
            {
                _going = false;
                _spot = 1.18f;          // back in from the right
                _targetSpot = _home;
            }
        }
        else
        {
            _spot += (_targetSpot - _spot) * Math.Min(1f, dt * 2.6f);
        }
    }

    public void Draw(Graphics g, float scale)
    {
        var r = Bounds;
        if (r.Width <= 1f) return;

        var saved = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float u = r.Width / DesignW;

        // engine tick-over: a tiny tremble, a bigger one while it is driving off
        float tremble = _going
            ? MathF.Sin(_time * 34f) * 0.9f
            : MathF.Sin(_time * 26f) * 0.45f;
        r.Offset(0f, tremble + (r.Height - DesignH * u) * 0.5f);

        RectangleF Box(float x, float y, float w, float h) =>
            new(r.X + x * u, r.Y + y * u, w * u, h * u);

        // shadow on the ledge
        using (var shadow = new SolidBrush(Color.FromArgb(60, 22, 12, 44)))
            g.FillEllipse(shadow, Box(18f, 69f, 112f, 8f));

        // exhaust puffs from the pipe under the rear, drawn behind the body
        float puffClock = _time * (_going ? 2.2f : 0.6f);
        for (int i = 0; i < 4; i++)
        {
            float ph = (puffClock + i * 0.25f) % 1f;
            float px = 132f + ph * 26f;
            float py = 65f - ph * 13f;
            float rad = 2.6f + ph * 6.6f;
            int alpha = (int)(95 * (1f - ph));
            if (alpha <= 2) continue;
            using var puff = new SolidBrush(Color.FromArgb(alpha, 236, 236, 244));
            g.FillEllipse(puff, Box(px - rad, py - rad, rad * 2f, rad * 2f));
        }

        PointF P(float x, float y) => new(r.X + x * u, r.Y + y * u);

        // one continuous silhouette - curved hood, roofline and boot - so it reads
        // as a real car instead of a box with a wedge on top. It faces left.
        using var shell = new GraphicsPath();
        shell.AddLine(P(19f, 66f), P(17f, 58f));
        shell.AddBezier(P(17f, 58f), P(15.4f, 50f), P(16.4f, 46.4f), P(22f, 45f));
        shell.AddBezier(P(22f, 45f), P(30f, 43.6f), P(37f, 43.2f), P(45f, 42f));
        shell.AddLine(P(45f, 42f), P(52f, 41f));
        shell.AddBezier(P(52f, 41f), P(57f, 31f), P(62f, 26f), P(70f, 25f));
        shell.AddBezier(P(70f, 25f), P(75f, 23.4f), P(85f, 22.7f), P(93f, 24f));
        shell.AddBezier(P(93f, 24f), P(99.5f, 25.4f), P(104.5f, 30.4f), P(108f, 39f));
        shell.AddBezier(P(108f, 39f), P(116f, 39.4f), P(121f, 40f), P(124f, 42f));
        shell.AddBezier(P(124f, 42f), P(128.4f, 45.4f), P(129f, 49f), P(129f, 54f));
        shell.AddBezier(P(129f, 54f), P(129f, 60f), P(128.6f, 63.4f), P(127f, 66f));
        shell.AddLine(P(127f, 66f), P(19f, 66f));
        shell.CloseFigure();

        using (var paint = new LinearGradientBrush(
                   Box(20f, 20f, 1f, 47f), Theme.CarRed, Theme.CarRedDark, 90f))
            g.FillPath(paint, shell);

        var bodyClip = g.Save();
        g.SetClip(shell, CombineMode.Intersect);

        // sheen along the hood and roof
        using (var sheen = new LinearGradientBrush(
                   Box(0f, 22f, 1f, 15f), Color.FromArgb(66, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f))
            g.FillRectangle(sheen, Box(10f, 22f, 126f, 15f));

        // wheel arches, cut into the body
        using (var arch = new SolidBrush(Color.FromArgb(105, 40, 0, 6)))
        {
            g.FillEllipse(arch, Box(32.4f, 51.9f, 23.2f, 23.2f));
            g.FillEllipse(arch, Box(92.4f, 51.9f, 23.2f, 23.2f));
        }
        g.Restore(bodyClip);

        // windscreen and rear side window, with a sky reflection
        using (var front = new GraphicsPath())
        {
            front.AddLine(P(55.5f, 40f), P(71.5f, 40f));
            front.AddLine(P(71.5f, 40f), P(71.5f, 27.6f));
            front.AddLine(P(71.5f, 27.6f), P(66.6f, 27.6f));
            front.CloseFigure();
            using var glassPaint = new LinearGradientBrush(Box(0f, 26f, 1f, 16f),
                Color.FromArgb(255, 58, 71, 90), Color.FromArgb(255, 30, 37, 49), 90f);
            g.FillPath(glassPaint, front);
        }
        using (var rear = new GraphicsPath())
        {
            rear.AddLine(P(76f, 40f), P(76f, 27.6f));
            rear.AddLine(P(76f, 27.6f), P(91.5f, 27.6f));
            rear.AddLine(P(91.5f, 27.6f), P(99.5f, 40f));
            rear.CloseFigure();
            using var glassPaint = new LinearGradientBrush(Box(0f, 26f, 1f, 16f),
                Color.FromArgb(255, 58, 71, 90), Color.FromArgb(255, 30, 37, 49), 90f);
            g.FillPath(glassPaint, rear);
        }
        using (var glint = new Pen(Color.FromArgb(66, 255, 255, 255), Math.Max(1f, 1.4f * u)))
            g.DrawLine(glint, P(57.5f, 38.5f), P(68.5f, 29.6f));

        // chrome beltline under the windows
        using (var belt = new Pen(Color.FromArgb(120, 255, 255, 255), Math.Max(1f, 1.1f * u)))
            g.DrawLine(belt, P(54.5f, 41.2f), P(100f, 41.2f));

        // wing mirror, door seam and handle
        using (var mirror = new SolidBrush(Theme.CarRedDark))
        using (var mirrorPath = Ext.Round(Box(45.6f, 37.8f, 7f, 3.4f), 1.6f * u))
            g.FillPath(mirror, mirrorPath);
        using (var mirrorFace = new SolidBrush(Color.FromArgb(150, 226, 232, 242)))
        using (var mirrorFacePath = Ext.Round(Box(46.2f, 38.4f, 5.4f, 2f), 0.9f * u))
            g.FillPath(mirrorFace, mirrorFacePath);
        using (var seam = new Pen(Color.FromArgb(52, 40, 0, 6), Math.Max(1f, 1.2f * u)))
            g.DrawBezier(seam, P(74f, 42f), P(73.6f, 50f), P(73f, 58f), P(72.4f, 65f));
        using (var handle = new SolidBrush(Color.FromArgb(223, 228, 236)))
        using (var handlePath = Ext.Round(Box(58f, 48.5f, 7.5f, 2.4f), 1.2f * u))
            g.FillPath(handle, handlePath);

        // headlight, only at the front
        using (var glow = new SolidBrush(Color.FromArgb(34, 255, 208, 112)))
            g.FillEllipse(glow, Box(8.5f, 45.5f, 16f, 12f));
        using (var lamp = new GraphicsPath())
        {
            lamp.AddLine(P(18.2f, 48.6f), P(24.2f, 46.8f));
            lamp.AddLine(P(24.2f, 46.8f), P(24.2f, 52.6f));
            lamp.AddLine(P(24.2f, 52.6f), P(18.2f, 55f));
            lamp.CloseFigure();
            using var lampPaint = new LinearGradientBrush(Box(16f, 46f, 10f, 10f),
                Color.FromArgb(255, 255, 236, 168), Color.FromArgb(255, 246, 190, 78), 60f);
            g.FillPath(lampPaint, lamp);
        }
        using (var spot = new SolidBrush(Color.FromArgb(210, 255, 255, 240)))
            g.FillEllipse(spot, Box(19.8f, 49.6f, 3f, 2.2f));

        // chrome strip along the sill
        using (var sill = new Pen(Color.FromArgb(70, 255, 255, 255), Math.Max(1f, 1.3f * u)))
            g.DrawLine(sill, P(21f, 65.2f), P(126f, 65.2f));

        // tail light at the back
        using (var tail = new LinearGradientBrush(Box(120f, 43f, 1f, 13f),
                   Color.FromArgb(255, 255, 126, 130), Color.FromArgb(255, 214, 60, 74), 90f))
        using (var tailPath = Ext.Round(Box(123.4f, 43.6f, 4.6f, 11f), 2f * u))
            g.FillPath(tail, tailPath);
        using (var tailGlint = new SolidBrush(Color.FromArgb(150, 255, 244, 236)))
            g.FillEllipse(tailGlint, Box(124.2f, 45f, 1.8f, 2.6f));
        using (var reverse = new SolidBrush(Color.FromArgb(190, 245, 248, 252)))
        using (var reversePath = Ext.Round(Box(124f, 55.4f, 3.4f, 2.6f), 1.2f * u))
            g.FillPath(reverse, reversePath);

        // exhaust pipe under the rear
        using (var pipe = new SolidBrush(Theme.SteelDark))
            g.FillEllipse(pipe, Box(125.4f, 62.6f, 9f, 5f));

        // wheels last, sitting inside the arches
        using (var tyre = new SolidBrush(Color.FromArgb(255, 26, 30, 36)))
        using (var rimHub = new SolidBrush(Color.FromArgb(255, 58, 63, 74)))
        using (var rim = new LinearGradientBrush(Box(33f, 52f, 1f, 22f),
                   Color.FromArgb(255, 236, 241, 248), Color.FromArgb(255, 158, 166, 180), 90f))
        {
            foreach (float cx in new[] { 44f, 104f })
            {
                g.FillEllipse(tyre, Box(cx - 10.5f, 53f, 21f, 21f));
                g.FillEllipse(rim, Box(cx - 5.6f, 57.9f, 11.2f, 11.2f));
                using (var spoke = new Pen(Color.FromArgb(150, 120, 128, 142), Math.Max(1f, 1.2f * u)))
                {
                    float[,] off = { { 1.56f, -1.56f, 3.82f, -3.82f }, { -1.56f, -1.56f, -3.82f, -3.82f },
                                     { -1.56f, 1.56f, -3.82f, 3.82f }, { 1.56f, 1.56f, 3.82f, 3.82f } };
                    for (int k = 0; k < 4; k++)
                        g.DrawLine(spoke, P(cx + off[k, 0], 63.5f + off[k, 1]), P(cx + off[k, 2], 63.5f + off[k, 3]));
                }
                g.FillEllipse(rimHub, Box(cx - 2.2f, 61.3f, 4.4f, 4.4f));
                g.FillEllipse(rim, Box(cx - 1.1f, 62.4f, 2.2f, 2.2f));
            }
        }

        g.Restore(saved);
    }
}
