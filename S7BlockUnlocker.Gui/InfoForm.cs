using System.Windows.Forms;

namespace S7BlockUnlocker.Gui;

/// <summary>
/// "Info" window — the English user manual rendered in a read-only, scrollable
/// RichTextBox, styled to match the rest of the application.
/// </summary>
internal sealed class InfoForm : Form
{
    private static readonly Color Blue  = Color.FromArgb(23, 86, 184);   // headings / accent text
    private static readonly Color Dark  = Color.FromArgb(33, 43, 54);    // body
    private static readonly Color Muted = Color.FromArgb(120, 130, 140); // subtitle

    private readonly Font _title = new("Segoe UI", 18F, FontStyle.Bold);
    private readonly Font _sub   = new("Segoe UI", 9.5F);
    private readonly Font _h1    = new("Segoe UI", 13F, FontStyle.Bold);
    private readonly Font _h2    = new("Segoe UI", 10.5F, FontStyle.Bold);
    private readonly Font _body  = new("Segoe UI", 9.5F);
    private readonly Font _small = new("Segoe UI", 4F);                  // thin spacer line

    public InfoForm()
    {
        Text = "Info — S7 Unblocker";
        StartPosition = FormStartPosition.CenterParent;
        Icon = Branding.NewAppIcon();
        BackColor = Color.White;
        Font = _body;
        ClientSize = new Size(800, 640);
        MinimumSize = new Size(540, 420);
        ShowInTaskbar = false;

        var rtb = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = Dark,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            Font = _body,
            TabStop = false,
        };
        var pad = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(26, 22, 14, 16) };
        pad.Controls.Add(rtb);
        Controls.Add(pad);

        Build(rtb);
        rtb.SelectionStart = 0;
        rtb.SelectionLength = 0;
        rtb.ScrollToCaret();

        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private void Line(RichTextBox r, string text, Font font, Color color, bool bullet = false)
    {
        r.SelectionStart = r.TextLength;
        r.SelectionColor = color;
        r.SelectionFont = font;
        if (bullet)
        {
            r.SelectionBullet = true;
            r.SelectionIndent = 14;
            r.SelectionHangingIndent = 8;
        }
        else
        {
            r.SelectionBullet = false;
            r.SelectionIndent = 0;
            r.SelectionHangingIndent = 0;
        }
        r.AppendText(text + "\n");
    }

    private void Gap(RichTextBox r)
    {
        r.SelectionStart = r.TextLength;
        r.SelectionBullet = false;
        r.SelectionFont = _small;
        r.AppendText("\n");
    }

    private void H1(RichTextBox r, string t) { Gap(r); Line(r, t, _h1, Blue); }
    private void H2(RichTextBox r, string t) { Gap(r); Line(r, t, _h2, Dark); }
    private void P(RichTextBox r, string t)  { Line(r, t, _body, Dark); }
    private void B(RichTextBox r, string t)  { Line(r, t, _body, Dark, bullet: true); }

    private void Build(RichTextBox r)
    {
        Line(r, "S7 Unblocker", _title, Dark);
        Line(r, "Removing know-how protection from STEP 7 blocks (SIMATIC S7-300 / S7-400)", _sub, Muted);
        Line(r, "User guide and description of how it works", _sub, Muted);

        H1(r, "1. Purpose");
        P(r, "S7 Unblocker removes know-how protection (KNOW_HOW_PROTECT) from program blocks (OB, FB, FC, DB) " +
             "in classic STEP 7 projects (SIMATIC Manager, S7-300 and S7-400 series). Once the protection is " +
             "removed, the blocks can be opened, viewed and edited in STEP 7. The program is a modern " +
             "counterpart of the s7CanOpener utility.");

        H1(r, "2. Features");
        B(r, "Automatic detection of all protected blocks in the project when it is selected.");
        B(r, "Blocks grouped by class: OB, FB, FC, DB — with the count of blocks in each group.");
        B(r, "Select individual blocks with checkboxes or the “Select all” button; selected blocks are " +
             "highlighted.");
        B(r, "Removes protection only from the selected blocks.");
        B(r, "Automatically creates a backup (.bak) of every modified file.");
        B(r, "Self-contained executable: no .NET installation required, runs on 32- and 64-bit Windows.");

        H1(r, "3. Requirements");
        B(r, "Windows 10 or 11 operating system (32- or 64-bit).");
        B(r, "A classic-format STEP 7 project (a folder containing the .s7p file and the ombstx subfolder).");
        B(r, "STEP 7 / SIMATIC Manager must be CLOSED while protection is being removed.");

        H1(r, "4. How to use");
        P(r, "1.  Run S7Unblocker.exe.");
        P(r, "2.  Click “Browse…” and select the project file .s7p (or the project folder).");
        P(r, "3.  The program automatically shows the list of protected blocks, grouped by class.");
        P(r, "4.  Check the blocks you want (or click “Select all” to select them all).");
        P(r, "5.  Click “Remove protection from selected (backup)”.");
        P(r, "6.  Confirm the action. The program removes the protection and creates .bak copies of the " +
             "changed files.");
        P(r, "7.  Open the project in STEP 7 — the selected blocks are now available for viewing and editing.");
        P(r, "The menu items ☰ → Info and ☰ → About open this manual and the program information window.");

        H1(r, "5. How protection removal works (technical)");
        H2(r, "Where blocks are stored");
        P(r, "In a classic STEP 7 project, blocks are stored in dBASE tables at the path " +
             "<project>\\ombstx\\offline\\<hex>\\SUBBLK.DBF. Each such folder is a separate “block " +
             "container”. A project may contain several of them (for example, for several programs or " +
             "stations), so the same block usually appears in multiple files.");
        H2(r, "The protection flag");
        P(r, "In the SUBBLK.DBF table every record has a numeric PASSWORD field. For an ordinary block it " +
             "equals 0, and for a block with know-how protection enabled it equals 3. This value is the " +
             "protection flag.");
        B(r, "PASSWORD field = 0 — no protection.");
        B(r, "PASSWORD field = 3 — know-how protection enabled.");
        H2(r, "What a “block” is in the list");
        P(r, "A single logical block may be represented by several records in the table (code, interface and " +
             "other parts). All records of one block share the same OBJECTID value. The program groups records " +
             "by OBJECTID — this is the “block” you see in the list.");
        H2(r, "The removal itself");
        P(r, "To remove protection from a selected block, the program finds all of its records (by OBJECTID " +
             "across all project files) and writes 0 into the PASSWORD field instead of 3. In effect a single " +
             "byte (“3” → “0”) changes in each record; the size and structure of the file remain " +
             "unchanged.");
        P(r, "No decryption is involved: the block code is not encrypted — the protection is merely a flag " +
             "that STEP 7 checks when opening the block. Once the flag is cleared, the block opens normally.");
        H2(r, "Backups");
        P(r, "Before each SUBBLK.DBF file is modified, a copy with the .bak extension is created (if .bak " +
             "already exists — .bak1, .bak2, and so on). The original data can always be restored.");

        H1(r, "6. Important warnings");
        B(r, "Close STEP 7 before removing protection — otherwise changes to the files may be lost or " +
             "corrupted.");
        B(r, "Work on a copy of the project, especially the first time.");
        B(r, "When protection is enabled, STEP 7 replaces the block name with “COM_FUNC”; the original " +
             "name cannot be restored — this is a limitation of the format, not of the program. The block " +
             "code itself is fully visible and available.");
        B(r, "The program is intended for use with your own projects and for legitimate equipment maintenance.");

        H1(r, "7. Restoring from a backup");
        P(r, "To return to the original state: close STEP 7, then in each modified " +
             "...\\ombstx\\offline\\<hex>\\ folder delete the SUBBLK.DBF file and rename SUBBLK.DBF.bak " +
             "back to SUBBLK.DBF.");

        H1(r, "8. Contact");
        P(r, "Author: ReKeyLab");
        P(r, "E-mail: ReKeyLab@gmail.com");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _title.Dispose(); _sub.Dispose(); _h1.Dispose();
            _h2.Dispose(); _body.Dispose(); _small.Dispose();
        }
        base.Dispose(disposing);
    }
}
