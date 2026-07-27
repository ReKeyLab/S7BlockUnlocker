namespace S7BlockUnlocker.Gui;

/// <summary>The "About" window with the branded vector logo — styled like the other tools in the suite.</summary>
internal sealed class AboutForm : Form
{
    private static readonly Color Accent   = Color.FromArgb(48, 120, 225);
    private static readonly Color AccentTxt = Color.FromArgb(23, 86, 184);
    private static readonly Color TextCol  = Color.FromArgb(33, 43, 54);
    private static readonly Color Muted     = Color.FromArgb(120, 130, 140);

    public AboutForm()
    {
        Text = "About";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(486, 192);
        Icon = Branding.NewAppIcon();

        Controls.Add(new Branding.LogoBox { Size = new Size(112, 112), Location = new Point(24, 28) });

        int x = 160;
        Controls.Add(new Label
        {
            AutoSize = true, Text = "S7 Unblocker", ForeColor = TextCol,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold), Location = new Point(x, 30),
        });
        Controls.Add(new Label
        {
            AutoSize = true, Text = "Removes know-how block protection",
            ForeColor = Muted, Font = new Font("Segoe UI", 10F), Location = new Point(x + 2, 70),
        });
        Controls.Add(new Label
        {
            AutoSize = true, Text = "STEP 7 · Siemens S7-300 / S7-400",
            ForeColor = TextCol, Location = new Point(x + 2, 96),
        });
        Controls.Add(new TextBox
        {
            Text = "ReKeyLab@gmail.com", ForeColor = AccentTxt, BackColor = Color.White,
            ReadOnly = true, BorderStyle = BorderStyle.None, TabStop = false,
            Font = new Font("Segoe UI", 9F), Location = new Point(x + 2, 150), Width = 160, Cursor = Cursors.IBeam,
        });

        var ok = new Button
        {
            Text = "OK", Size = new Size(96, 30),
            Location = new Point(ClientSize.Width - 118, ClientSize.Height - 46),
            FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK, Cursor = Cursors.Hand,
            BackColor = Accent, ForeColor = Color.White,
        };
        ok.FlatAppearance.BorderSize = 0;
        ok.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 108, 214);
        Controls.Add(ok);
        AcceptButton = ok;
        CancelButton = ok;
    }
}
