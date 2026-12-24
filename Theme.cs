namespace CarRentalManagement.UI;

/// <summary>
/// All colours, corner radii and font sizes used by the login screen live here,
/// so the whole look can be re-skinned from one file.
/// </summary>
internal static class Theme
{
    // ---- background (map + purple wash) ----
    public static readonly Color WashTop = Color.FromArgb(120, 92, 70, 175);
    public static readonly Color WashBottom = Color.FromArgb(195, 26, 16, 52);

    // ---- card (translucent lavender glass over the map) ----
    public static readonly Color CardTop = Color.FromArgb(250, 237, 225, 252);
    public static readonly Color CardBottom = Color.FromArgb(252, 229, 211, 250);
    public static readonly Color CardEdge = Color.FromArgb(130, 255, 255, 255);

    // ---- text ----
    public static readonly Color Ink = Color.FromArgb(36, 28, 58);
    public static readonly Color Muted = Color.FromArgb(148, 138, 172);
    public static readonly Color Icon = Color.FromArgb(132, 120, 164);

    // ---- fields ----
    public static readonly Color FieldFill = Color.FromArgb(255, 253, 252, 255);
    public static readonly Color FieldEdge = Color.FromArgb(226, 220, 242);
    public static readonly Color SwitchFill = Color.FromArgb(255, 252, 250, 255);
    public static readonly Color DividerLine = Color.FromArgb(206, 197, 232);
    public static readonly Color FieldEdgeFocus = Color.FromArgb(167, 139, 250);

    // ---- accent ----
    public static readonly Color Accent = Color.FromArgb(124, 58, 237);
    public static readonly Color AccentSoft = Color.FromArgb(167, 139, 250);
    public static readonly Color Pink = Color.FromArgb(236, 72, 153);
    public static readonly Color Error = Color.FromArgb(255, 196, 210);

    // ---- mascot ----
    // ---- Buffy, the little green mascot ----
    public static readonly Color BuffSkin = Color.FromArgb(124, 179, 92);
    public static readonly Color BuffDark = Color.FromArgb(32, 79, 0);
    public static readonly Color BuffInk = Color.FromArgb(35, 43, 38);
    public static readonly Color BuffHand = Color.FromArgb(243, 255, 231);

    // ---- card ledge Buffy leans on ----
    public static readonly Color LedgeTop = Color.FromArgb(238, 92, 66, 196);
    public static readonly Color LedgeBottom = Color.FromArgb(248, 52, 30, 124);
    public static readonly Color Ribbon = Color.FromArgb(40, 124, 58, 237);
    public static readonly Color CarRed = Color.FromArgb(214, 45, 45);
    public static readonly Color CarRedDark = Color.FromArgb(158, 26, 34);
    public static readonly Color CarGlass = Color.FromArgb(48, 58, 74);

    public static readonly Color Steel = Color.FromArgb(150, 156, 172);
    public static readonly Color SteelDark = Color.FromArgb(122, 128, 146);

    public static readonly Color RobotFace = Color.FromArgb(253, 252, 255);
    public static readonly Color RobotEdge = Color.FromArgb(230, 224, 243);
    public static readonly Color RobotEye = Color.FromArgb(38, 28, 60);
    public static readonly Color RobotBlush = Color.FromArgb(90, 255, 150, 190);

    // ---- dashboard (dark violet shell + glass cards) ----
    public static readonly Color ShellTop = Color.FromArgb(44, 30, 78);
    public static readonly Color ShellBottom = Color.FromArgb(20, 13, 40);
    public static readonly Color RailTop = Color.FromArgb(52, 36, 92);
    public static readonly Color RailBottom = Color.FromArgb(31, 21, 60);
    public static readonly Color Glass = Color.FromArgb(17, 255, 255, 255);
    public static readonly Color GlassStrong = Color.FromArgb(26, 255, 255, 255);
    public static readonly Color GlassEdge = Color.FromArgb(26, 255, 255, 255);
    public static readonly Color GlassText = Color.FromArgb(242, 238, 255);
    public static readonly Color GlassMuted = Color.FromArgb(176, 164, 208);
    public static readonly Color Ok = Color.FromArgb(52, 211, 153);
    public static readonly Color Warn = Color.FromArgb(251, 191, 36);
    public static readonly Color Info = Color.FromArgb(125, 211, 252);
    public static readonly Color Bad = Color.FromArgb(248, 113, 113);

    public const string FontFamily = "Segoe UI";

    /// <summary>WinForms refuses an alpha BackColor on a plain control, so flatten a
    /// translucent colour onto its own solid tone before using it as a background.</summary>
    public static Color Opaque(Color c) => Color.FromArgb(255, c.R, c.G, c.B);

    public static Font Make(string family, float size, FontStyle style) =>
        new(family, size, style, GraphicsUnit.Point);
}
