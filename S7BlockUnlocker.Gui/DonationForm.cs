using System.Drawing.Drawing2D;
using System.Reflection;

namespace S7BlockUnlocker.Gui;

/// <summary>
/// The "Donation" window: three QR codes for Trust Wallet wallets. On hover the QR
/// enlarges and the others blur; clicking copies the address to the clipboard.
/// </summary>
internal sealed class DonationForm : Form
{
    private const int Small = 90;    // QR width in the normal state
    private const int Big = 270;     // QR width when hovered
    private const int WinW = 400;
    private const int WinH = 380;
    private const int CellW = WinW / 3;
    private const int QrCy = WinH / 2;

    private static readonly Color ToastBg    = Color.FromArgb(50, 50, 50);

    // Three wallets: QR resource, caption, address to copy.
    private static readonly (string Res, string Caption, string Address)[] Wallets =
    {
        ("donation.gram.png",       "GRAM (TON)",   "UQDr_xchmhevxpWpxXJvvLCKkyPJmzhq2j6nz8oU2NgNmtq-"),
        ("donation.usdt_ton.png",   "USDT (TON)",   "UQDr_xchmhevxpWpxXJvvLCKkyPJmzhq2j6nz8oU2NgNmtq-"),
        ("donation.usdt_trc20.png", "USDT (TRC20)", "TGuU59DqEY8NCcfzDZG8yWNCTUbVVjpgZ5"),
    };

    private sealed class QrState
    {
        public required Image Normal;
        public required Image Blurred;
        public required Image BigImg;
        public required string Address;
        public required Point Center;
        public required PictureBox Box;
    }

    private readonly List<QrState> _qrs = new();
    private readonly Label _toast;
    private readonly System.Windows.Forms.Timer _toastTimer;

    public DonationForm()
    {
        Text = "Donation";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(WinW, WinH);
        Icon = Branding.NewAppIcon();

        for (int i = 0; i < Wallets.Length; i++)
        {
            var (res, _, address) = Wallets[i];
            using var srcImg = LoadImage(res);
            var normal = ScaleImage(srcImg, Small);
            var big = ScaleImage(srcImg, Big);
            var blurred = MakeBlurred(normal);

            var cx = CellW * i + CellW / 2;
            var box = new PictureBox
            {
                Image = normal, SizeMode = PictureBoxSizeMode.AutoSize,
                BackColor = Color.White, Cursor = Cursors.Hand,
            };
            box.Location = new Point(cx - normal.Width / 2, QrCy - normal.Height / 2);
            Controls.Add(box);

            var state = new QrState
            {
                Normal = normal, Blurred = blurred, BigImg = big,
                Address = address, Center = new Point(cx, QrCy), Box = box,
            };
            _qrs.Add(state);

            int idx = i;
            box.MouseEnter += (_, _) => OnEnter(idx);
            box.MouseLeave += (_, _) => OnLeave();
            box.Click += (_, _) => OnClick(idx);
        }

        _toast = new Label
        {
            AutoSize = false, Visible = false, Text = "",
            BackColor = ToastBg, ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 9F), Height = 26,
        };
        Controls.Add(_toast);

        _toastTimer = new System.Windows.Forms.Timer { Interval = 1800 };
        _toastTimer.Tick += (_, _) => { _toastTimer.Stop(); _toast.Visible = false; };
    }

    private void OnEnter(int idx)
    {
        for (int i = 0; i < _qrs.Count; i++)
        {
            var q = _qrs[i];
            if (i == idx)
            {
                // shift the center so the enlarged QR fits entirely within the window
                int half = Big / 2;
                int cx = Math.Max(half, Math.Min(WinW - half, q.Center.X));
                q.Box.Image = q.BigImg;
                q.Box.Location = new Point(cx - q.BigImg.Width / 2, QrCy - q.BigImg.Height / 2);
                q.Box.BringToFront();
            }
            else
            {
                q.Box.Image = q.Blurred;
            }
        }
    }

    private void OnLeave()
    {
        foreach (var q in _qrs)
        {
            q.Box.Image = q.Normal;
            q.Box.Location = new Point(q.Center.X - q.Normal.Width / 2, q.Center.Y - q.Normal.Height / 2);
        }
    }

    private void OnClick(int idx)
    {
        var addr = _qrs[idx].Address;
        if (string.IsNullOrEmpty(addr)) return;
        try { Clipboard.SetText(addr); }
        catch { /* the clipboard may be temporarily locked by another application */ }
        ShowToast("Address copied: " + (addr.Length > 16 ? addr[..16] + "…" : addr));
    }

    private void ShowToast(string text)
    {
        _toastTimer.Stop();
        _toast.Text = text;
        _toast.Width = WinW - 40;
        _toast.Location = new Point(20, WinH - _toast.Height - 8);
        _toast.Visible = true;
        _toast.BringToFront();
        _toastTimer.Start();
    }

    /// <summary>Loads the embedded QR image by its logical resource name.</summary>
    private static Image LoadImage(string logicalName)
    {
        var asm = Assembly.GetExecutingAssembly();
        using var s = asm.GetManifestResourceStream(logicalName)
            ?? throw new InvalidOperationException("Resource not found: " + logicalName);
        return Image.FromStream(s);
    }

    /// <summary>Scales the image to the given width, preserving the aspect ratio.</summary>
    private static Bitmap ScaleImage(Image src, int width)
    {
        int height = (int)Math.Round(src.Height * (double)width / src.Width);
        var bmp = new Bitmap(width, height);
        using var g = Graphics.FromImage(bmp);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(src, 0, 0, width, height);
        return bmp;
    }

    /// <summary>Blur via downscale and subsequent upscale (cheap and with no external libraries).</summary>
    private static Bitmap MakeBlurred(Image src)
    {
        int dw = Math.Max(1, src.Width / 10);
        int dh = Math.Max(1, src.Height / 10);
        using var small = new Bitmap(dw, dh);
        using (var g = Graphics.FromImage(small))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.DrawImage(src, 0, 0, dw, dh);
        }
        var big = new Bitmap(src.Width, src.Height);
        using (var g = Graphics.FromImage(big))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(small, 0, 0, src.Width, src.Height);
        }
        return big;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _toastTimer?.Dispose();
            foreach (var q in _qrs)
            {
                q.Normal.Dispose();
                q.Blurred.Dispose();
                q.BigImg.Dispose();
            }
        }
        base.Dispose(disposing);
    }
}
