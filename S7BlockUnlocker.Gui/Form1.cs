using S7BlockUnlocker;

namespace S7BlockUnlocker.Gui;

public partial class Form1 : Form
{
    private static readonly string[] KindOrder = { "OB", "FB", "FC", "DB" };
    private bool _busy;

    public Form1()
    {
        InitializeComponent();
        Icon = Branding.NewAppIcon();
        ApplyTheme();

        Shown += (_, _) => LayoutBody();
        panelBody.SizeChanged += (_, _) => LayoutBody();
    }

    private const int BodyMargin = 16;

    /// <summary>Fits the project field, the "Browse…" button and the block list into the current form size.</summary>
    private void LayoutBody()
    {
        int cw = panelBody.ClientSize.Width;
        int ch = panelBody.ClientSize.Height;
        if (cw < 120 || ch < 120) return;

        btnBrowse.Top = txtProj.Top - 2;
        btnBrowse.Left = cw - BodyMargin - btnBrowse.Width;
        txtProj.Left = BodyMargin;
        txtProj.Width = Math.Max(60, btnBrowse.Left - 10 - txtProj.Left);

        panelList.Left = BodyMargin;
        panelList.Width = Math.Max(60, cw - 2 * BodyMargin);
        panelList.Height = Math.Max(60, ch - panelList.Top - BodyMargin);
        RelayoutList();
    }

    private void AboutMenuItem_Click(object? sender, EventArgs e)
    {
        using var dlg = new AboutForm();
        dlg.ShowDialog(this);
    }

    private void InfoMenuItem_Click(object? sender, EventArgs e)
    {
        using var dlg = new InfoForm();
        dlg.ShowDialog(this);
    }

    private void DonationMenuItem_Click(object? sender, EventArgs e)
    {
        using var dlg = new DonationForm();
        dlg.ShowDialog(this);
    }

    private void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Select the STEP 7 project file (.s7p) or any SUBBLK.DBF",
            Filter = "STEP 7 project (*.s7p)|*.s7p|Block table (SUBBLK.DBF)|SUBBLK.DBF|All files (*.*)|*.*",
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            txtProj.Text = dlg.FileName;
            _ = ScanAsync();
        }
    }

    private void txtProj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; _ = ScanAsync(); }
    }

    /// <summary>Returns the project root from the entered path, or null (with a message).</summary>
    private string? ResolveRoot()
    {
        string path = txtProj.Text.Trim().Trim('"');
        if (path.Length == 0)
        {
            MessageBox.Show(this, "Select a STEP 7 project (.s7p) or its folder.", "No project",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        if (Directory.Exists(path) || File.Exists(path)) return path;
        MessageBox.Show(this, "Path not found.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return null;
    }

    /// <summary>Scans the project and fills the list of protected blocks (automatically when a project is selected).</summary>
    private async Task ScanAsync()
    {
        if (_busy) return;
        string? root = ResolveRoot();
        if (root is null) return;

        _busy = true;
        btnSelectAll.Enabled = false;
        btnUnprotect.Enabled = false;
        ClearList();
        lblStatus.Text = "Scanning project…";
        try
        {
            var results = await Task.Run(() => S7BlockUnprotect.ScanProject(root));
            var unique = UniqueBlocks(results);
            int folders = results.Count(r => r.Protected.Count > 0);

            PopulateList(unique);

            string err = string.Join("; ", results.Where(r => r.Error is not null).Select(r => r.Error));
            lblStatus.Text = unique.Count == 0
                ? "No know-how-protected blocks found." + (err.Length > 0 ? "  [errors: " + err + "]" : "")
                : $"Found {unique.Count} protected block(s) in {folders} block folder(s). Check blocks, then Remove protection.";
            btnSelectAll.Enabled = unique.Count > 0;
            btnSelectAll.Text = "Select all";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Error: " + ex.Message;
        }
        finally { _busy = false; }
    }

    /// <summary>Unique blocks (by class+number) from all block folders, sorted.</summary>
    private static List<ProtectedBlock> UniqueBlocks(List<DbfResult> results) => results
        .SelectMany(r => r.Protected)
        .GroupBy(b => b.Key)
        .Select(g => g.First())
        .OrderBy(b => Array.IndexOf(KindOrder, b.Kind) is var i && i >= 0 ? i : 99)
        .ThenBy(b => int.TryParse(b.Number, out int n) ? n : 0)
        .ToList();

    // List sections: class header + checkboxes for the blocks of that class.
    private sealed record Section(Label Header, List<CheckBox> Items);
    private readonly List<Section> _sections = new();
    private readonly List<CheckBox> _checks = new();
    private bool _suppressCheckUpdate;

    private const int ItemW = 116, ItemH = 24, GapX = 6, HeaderH = 26, SectionGap = 8, ListPad = 8;

    private void ClearList()
    {
        panelList.SuspendLayout();
        foreach (var s in _sections) { s.Header.Dispose(); foreach (var c in s.Items) c.Dispose(); }
        _sections.Clear(); _checks.Clear();
        panelList.Controls.Clear();
        panelList.ResumeLayout();
    }

    /// <summary>Builds the class headers and block checkboxes, then lays them out in a grid.</summary>
    private void PopulateList(List<ProtectedBlock> unique)
    {
        ClearList();
        panelList.SuspendLayout();
        foreach (var grp in unique.GroupBy(b => b.Kind))
        {
            var header = new Label
            {
                AutoSize = false, Text = $"{grp.Key}   ({grp.Count()})",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 86, 184),
                Height = HeaderH, TextAlign = ContentAlignment.MiddleLeft,
            };
            panelList.Controls.Add(header);

            var items = new List<CheckBox>();
            foreach (var b in grp)
            {
                var cb = new CheckBox
                {
                    AutoSize = false, Text = b.ToString(), Tag = b, Font = new Font("Segoe UI", 10F),
                    Size = new Size(ItemW, ItemH), BackColor = Color.White,
                };
                cb.CheckedChanged += ItemCheckedChanged;
                panelList.Controls.Add(cb);
                items.Add(cb); _checks.Add(cb);
            }
            _sections.Add(new Section(header, items));
        }
        panelList.ResumeLayout();
        RelayoutList();
    }

    /// <summary>Lays out headers across the full width, and checkboxes in several columns under each header.</summary>
    private void RelayoutList()
    {
        if (_sections.Count == 0) return;
        // reserve space for the vertical scrollbar so that a horizontal one does not appear
        int avail = panelList.ClientSize.Width - ListPad * 2 - SystemInformation.VerticalScrollBarWidth;
        if (avail < ItemW) avail = ItemW;
        int cols = Math.Max(1, (avail + GapX) / (ItemW + GapX));

        panelList.SuspendLayout();
        int y = ListPad;
        foreach (var s in _sections)
        {
            s.Header.Location = new Point(ListPad, y);
            s.Header.Width = avail;
            y += HeaderH;
            for (int i = 0; i < s.Items.Count; i++)
            {
                int r = i / cols, c = i % cols;
                s.Items[i].Location = new Point(ListPad + c * (ItemW + GapX), y + r * ItemH);
            }
            int rows = (s.Items.Count + cols - 1) / cols;
            y += rows * ItemH + SectionGap;
        }
        panelList.ResumeLayout();
    }

    private void btnSelectAll_Click(object? sender, EventArgs e)
    {
        bool checkAll = _checks.Count(c => c.Checked) < _checks.Count;
        _suppressCheckUpdate = true;
        foreach (var c in _checks) c.Checked = checkAll;
        _suppressCheckUpdate = false;
        AfterCheckChanged();
    }

    private static readonly Color CheckedBg = Color.FromArgb(219, 234, 254); // light-blue highlight
    private static readonly Color CheckedFg = Color.FromArgb(23, 86, 184);
    private static readonly Color NormalFg  = Color.FromArgb(33, 43, 54);

    private static void StyleCheck(CheckBox cb)
    {
        cb.BackColor = cb.Checked ? CheckedBg : Color.White;
        cb.ForeColor = cb.Checked ? CheckedFg : NormalFg;
    }

    private void ItemCheckedChanged(object? sender, EventArgs e)
    {
        if (sender is CheckBox cb) StyleCheck(cb); // highlight is always applied, including on "Select all"
        if (_suppressCheckUpdate) return;
        AfterCheckChanged();
    }

    private void AfterCheckChanged()
    {
        int checkedCount = _checks.Count(c => c.Checked);
        btnUnprotect.Enabled = checkedCount > 0 && !_busy;
        btnSelectAll.Text = (_checks.Count > 0 && checkedCount == _checks.Count) ? "Clear all" : "Select all";
    }

    private async void btnUnprotect_Click(object? sender, EventArgs e)
    {
        string? root = ResolveRoot();
        if (root is null) return;

        var selected = _checks.Where(c => c.Checked)
            .Select(c => ((ProtectedBlock)c.Tag!).Key).ToList();
        if (selected.Count == 0)
        {
            MessageBox.Show(this, "Check at least one block to unprotect.", "Nothing selected",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(this,
            $"Remove know-how protection from {selected.Count} selected block(s)?\n\n" +
            "STEP 7 must be CLOSED. A .bak backup is created for every changed file.\n" +
            "Work on a COPY of the project.",
            "Confirm unprotect", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
        if (confirm != DialogResult.OK) return;

        _busy = true;
        btnSelectAll.Enabled = false;
        btnUnprotect.Enabled = false;
        lblStatus.Text = "Removing protection…";
        try
        {
            var results = await Task.Run(() => S7BlockUnprotect.UnprotectProject(root, selected, backup: true));
            int files = results.Count(r => r.Cleared > 0);
            string err = string.Join("; ", results.Where(r => r.Error is not null).Select(r => r.Error));
            lblStatus.Text = $"Protection removed from {selected.Count} block(s) in {files} file(s); .bak backups created."
                + (err.Length > 0 ? "  [errors: " + err + "]" : "");
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Error: " + ex.Message;
        }
        finally { _busy = false; }

        await ScanAsync(); // refresh the list — unprotected blocks will disappear
    }
}
