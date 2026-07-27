using System.Drawing.Drawing2D;

namespace S7BlockUnlocker.Gui;

/// <summary>
/// The application's branded graphics, drawn as vectors in GDI+ (no binary resources):
/// an open padlock — the symbol of unlocking. Used in the About window and as the icon.
/// </summary>
internal static class Branding
{
    private static readonly Color BodyTop = Color.FromArgb(0x3B, 0x82, 0xE8);
    private static readonly Color BodyBot = Color.FromArgb(0x1E, 0x5A, 0xB8);
    private static readonly Color Shackle  = Color.FromArgb(0xF0, 0xC5, 0x4A);
    private static readonly Color ShackleDk = Color.FromArgb(0xC9, 0x9A, 0x22);

    /// <summary>Draws the logo fitted into the rectangle (scaled from the 256×256 reference).</summary>
    public static void DrawLogo(Graphics g, Rectangle bounds)
    {
        float scale = Math.Min(bounds.Width, bounds.Height) / 256f;
        var state = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TranslateTransform(
            bounds.X + (bounds.Width - 256 * scale) / 2f,
            bounds.Y + (bounds.Height - 256 * scale) / 2f);
        g.ScaleTransform(scale, scale);

        // --- open padlock shackle (raised and rotated — "unlatched") ---
        var sk = g.Save();
        g.TranslateTransform(150, 116);   // rotate around the base of the right (fixed) leg
        g.RotateTransform(-28);
        g.TranslateTransform(-150, -116);
        using (var pen = new Pen(ShackleDk, 24f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            DrawShackle(g, pen);
        using (var pen = new Pen(Shackle, 18f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            DrawShackle(g, pen);
        g.Restore(sk);

        // --- soft shadow under the body ---
        using (var shadow = Rounded(new RectangleF(74, 124, 108, 96), 16))
        using (var sb = new SolidBrush(Color.FromArgb(46, 0, 0, 0)))
        {
            var st = g.Save(); g.TranslateTransform(0, 6); g.FillPath(sb, shadow); g.Restore(st);
        }

        // --- padlock body ---
        var bodyRect = new RectangleF(74, 118, 108, 96);
        using (var body = Rounded(bodyRect, 16))
        {
            using (var grad = new LinearGradientBrush(bodyRect, BodyTop, BodyBot, LinearGradientMode.Vertical))
                g.FillPath(grad, body);
            using (var hi = new Pen(Color.FromArgb(70, 255, 255, 255), 2f))
                g.DrawPath(hi, body);
        }

        // --- keyhole (white) ---
        using (var keyhole = KeyholePath())
        using (var white = new SolidBrush(Color.FromArgb(238, 255, 255, 255)))
            g.FillPath(white, keyhole);

        g.Restore(state);
    }

    /// <summary>Hook-shaped shackle: the right leg enters the body, the left does not — the padlock is open.</summary>
    private static void DrawShackle(Graphics g, Pen pen)
    {
        g.DrawArc(pen, 112, 60, 76, 76, 180, 180); // top arc (∩), center (150,98)
        g.DrawLine(pen, 188, 98, 188, 122);         // right leg — into the body
        // the left end of the arc (112,98) stays in the air — an open hook
    }

    private static GraphicsPath KeyholePath()
    {
        var p = new GraphicsPath();
        p.AddEllipse(110, 150, 36, 36);
        p.AddPolygon(new[]
        {
            new PointF(122, 176),
            new PointF(134, 176),
            new PointF(140, 206),
            new PointF(116, 206),
        });
        return p;
    }

    private static GraphicsPath Rounded(RectangleF rc, float radius)
    {
        float d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(rc.X, rc.Y, d, d, 180, 90);
        p.AddArc(rc.Right - d, rc.Y, d, d, 270, 90);
        p.AddArc(rc.Right - d, rc.Bottom - d, d, d, 0, 90);
        p.AddArc(rc.X, rc.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static Bitmap CreateLogo(int size)
    {
        var bmp = new Bitmap(size, size);
        bmp.MakeTransparent();
        using var g = Graphics.FromImage(bmp);
        DrawLogo(g, new Rectangle(0, 0, size, size));
        return bmp;
    }

    public static Icon NewAppIcon()
    {
        using var bmp = CreateLogo(64);
        IntPtr h = bmp.GetHicon();
        try { using var tmp = Icon.FromHandle(h); return (Icon)tmp.Clone(); }
        finally { NativeMethods.DestroyIcon(h); }
    }

    /// <summary>Logo control with transparent-background support.</summary>
    public sealed class LogoBox : Control
    {
        public LogoBox()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
            => DrawLogo(e.Graphics, new Rectangle(0, 0, Width, Height));
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr handle);
    }
}

/// <summary>Double-buffered panel (no flicker when relaying out many checkboxes).</summary>
internal sealed class BufferedPanel : Panel
{
    public BufferedPanel() { DoubleBuffered = true; }
}
