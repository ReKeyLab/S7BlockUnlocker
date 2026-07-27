using System.Drawing.Drawing2D;

namespace S7BlockUnlocker.Gui;

/// <summary>
/// Centralized window styling: a flat light theme, rounded anti-aliased buttons,
/// neat field borders. Applied with a single <see cref="ApplyTheme"/> call after InitializeComponent.
/// </summary>
public partial class Form1
{
    private static readonly Color ThBg       = Color.FromArgb(244, 246, 249);
    private static readonly Color ThSurface  = Color.White;
    private static readonly Color ThText      = Color.FromArgb(33, 43, 54);
    private static readonly Color ThAccent    = Color.FromArgb(74, 150, 248);
    private static readonly Color ThAccentHi  = Color.FromArgb(53, 131, 232);
    private static readonly Color ThAccentDn  = Color.FromArgb(40, 112, 210);
    private static readonly Color ThAccentLt  = Color.FromArgb(238, 245, 255);
    private static readonly Color ThAccentTxt = Color.FromArgb(23, 86, 184);
    private static readonly Color ThBorder    = Color.FromArgb(208, 214, 222);
    // The unprotect button — a calm blue-steel tone (not an alarming red)
    private static readonly Color ThDanger    = Color.FromArgb(94, 124, 158);
    private static readonly Color ThDangerHi  = Color.FromArgb(80, 108, 140);
    private static readonly Color ThDisBg     = Color.FromArgb(236, 238, 241);
    private static readonly Color ThDisFg     = Color.FromArgb(163, 169, 176);
    private static readonly Color ThReadOnly  = Color.FromArgb(247, 248, 250);

    private enum BtnRole { Primary, Secondary, Danger }

    private HashSet<Button> _primaryBtns = new();
    private HashSet<Button> _dangerBtns = new();

    private void ApplyTheme()
    {
        BackColor = ThBg;

        _primaryBtns = new HashSet<Button>();
        _dangerBtns = new HashSet<Button> { btnUnprotect };

        menuStrip.BackColor = ThSurface;
        menuStrip.ForeColor = ThText;
        menuStrip.Renderer = new ToolStripProfessionalRenderer(new FlatMenuColors()) { RoundedEdges = false };
        hamburgerMenuItem.ForeColor = ThAccentTxt;

        panelBody.BackColor = ThBg;
        lblProj.ForeColor = ThText;

        StyleContainer(this);
    }

    private void StyleContainer(Control root)
    {
        foreach (Control c in root.Controls)
        {
            switch (c)
            {
                case Button b:
                    StyleButton(b, RoleFor(b));
                    break;
                case TextBox tb:
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = tb.ReadOnly ? ThReadOnly : ThSurface;
                    tb.ForeColor = ThText;
                    break;
                case Label lb:
                    lb.ForeColor = ThText;
                    break;
            }
            if (c.HasChildren) StyleContainer(c);
        }
    }

    private BtnRole RoleFor(Button b)
    {
        if (_dangerBtns.Contains(b)) return BtnRole.Danger;
        if (_primaryBtns.Contains(b)) return BtnRole.Primary;
        return BtnRole.Secondary;
    }

    private const int BtnRadius = 4;

    private readonly Dictionary<Button, (bool Hover, bool Pressed)> _btnState = new();

    private void StyleButton(Button b, BtnRole role)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.Tag = role;
        b.Region = null;
        var parentBg = b.Parent?.BackColor ?? ThSurface;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = parentBg;
        b.ForeColor = parentBg;
        b.FlatAppearance.MouseOverBackColor = parentBg;
        b.FlatAppearance.MouseDownBackColor = parentBg;
        _btnState[b] = (false, false);
        TrySetDoubleBuffered(b);

        b.Paint -= Button_Paint;             b.Paint += Button_Paint;
        b.MouseEnter -= Button_MouseEnter;   b.MouseEnter += Button_MouseEnter;
        b.MouseLeave -= Button_MouseLeave;   b.MouseLeave += Button_MouseLeave;
        b.MouseDown -= Button_MouseDown;     b.MouseDown += Button_MouseDown;
        b.MouseUp -= Button_MouseUp;         b.MouseUp += Button_MouseUp;
        b.EnabledChanged -= Button_Invalidate; b.EnabledChanged += Button_Invalidate;
    }

    private void Button_MouseEnter(object? s, EventArgs e) { if (s is Button b) { _btnState[b] = (true, _btnState.GetValueOrDefault(b).Pressed); b.Invalidate(); } }
    private void Button_MouseLeave(object? s, EventArgs e) { if (s is Button b) { _btnState[b] = (false, false); b.Invalidate(); } }
    private void Button_MouseDown(object? s, MouseEventArgs e) { if (s is Button b) { _btnState[b] = (_btnState.GetValueOrDefault(b).Hover, true); b.Invalidate(); } }
    private void Button_MouseUp(object? s, MouseEventArgs e) { if (s is Button b) { _btnState[b] = (_btnState.GetValueOrDefault(b).Hover, false); b.Invalidate(); } }
    private void Button_Invalidate(object? s, EventArgs e) { if (s is Button b) b.Invalidate(); }

    private void Button_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button b) return;
        var role = b.Tag is BtnRole r ? r : BtnRole.Secondary;
        var (hover, pressed) = _btnState.GetValueOrDefault(b);

        Color fill, fore; Color? border = null;
        if (!b.Enabled) { fill = ThDisBg; fore = ThDisFg; }
        else switch (role)
        {
            case BtnRole.Primary: fill = pressed ? ThAccentDn : hover ? ThAccentHi : ThAccent; fore = Color.White; break;
            case BtnRole.Danger:  fill = pressed || hover ? ThDangerHi : ThDanger;             fore = Color.White; break;
            default:              fill = hover ? ThAccentLt : ThSurface; fore = ThAccentTxt; border = ThBorder; break;
        }

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(b.Parent?.BackColor ?? ThSurface);

        using (var path = RoundedPath(new Rectangle(0, 0, b.Width - 1, b.Height - 1), BtnRadius))
        using (var brush = new SolidBrush(fill))
        {
            g.FillPath(brush, path);
            if (border is Color bc) { using var pen = new Pen(bc, 1.2f); g.DrawPath(pen, path); }
        }

        TextRenderer.DrawText(g, b.Text, b.Font, new Rectangle(0, 0, b.Width, b.Height), fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    private static void TrySetDoubleBuffered(Control c)
    {
        try
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(c, true);
        }
        catch { /* not critical */ }
    }

    private static GraphicsPath RoundedPath(Rectangle rc, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        if (d <= 0 || rc.Width < d || rc.Height < d) { path.AddRectangle(rc); return path; }
        path.AddArc(rc.X, rc.Y, d, d, 180, 90);
        path.AddArc(rc.Right - d, rc.Y, d, d, 270, 90);
        path.AddArc(rc.Right - d, rc.Bottom - d, d, d, 0, 90);
        path.AddArc(rc.X, rc.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private sealed class FlatMenuColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => ThSurface;
        public override Color ImageMarginGradientBegin => ThSurface;
        public override Color ImageMarginGradientMiddle => ThSurface;
        public override Color ImageMarginGradientEnd => ThSurface;
        public override Color MenuStripGradientBegin => ThSurface;
        public override Color MenuStripGradientEnd => ThSurface;
        public override Color MenuBorder => ThBorder;
        public override Color MenuItemBorder => ThAccent;
        public override Color MenuItemSelected => ThAccentLt;
        public override Color MenuItemSelectedGradientBegin => ThAccentLt;
        public override Color MenuItemSelectedGradientEnd => ThAccentLt;
        public override Color MenuItemPressedGradientBegin => ThSurface;
        public override Color MenuItemPressedGradientEnd => ThSurface;
    }
}
