namespace S7BlockUnlocker.Gui;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private MenuStrip menuStrip;
    private ToolStripMenuItem hamburgerMenuItem;
    private ToolStripMenuItem infoMenuItem;
    private ToolStripMenuItem aboutMenuItem;
    private ToolStripMenuItem donationMenuItem;

    private Panel panelBody;
    private Label lblProj;
    private TextBox txtProj;
    private Button btnBrowse;
    private Label lblStatus;
    private Button btnSelectAll;
    private Button btnUnprotect;
    private BufferedPanel panelList;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        hamburgerMenuItem = new ToolStripMenuItem();
        infoMenuItem = new ToolStripMenuItem();
        aboutMenuItem = new ToolStripMenuItem();
        donationMenuItem = new ToolStripMenuItem();
        panelBody = new Panel();
        lblProj = new Label();
        txtProj = new TextBox();
        btnBrowse = new Button();
        lblStatus = new Label();
        btnSelectAll = new Button();
        btnUnprotect = new Button();
        panelList = new BufferedPanel();
        menuStrip.SuspendLayout();
        panelBody.SuspendLayout();
        SuspendLayout();

        // menuStrip
        menuStrip.Items.AddRange(new ToolStripItem[] { hamburgerMenuItem });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Padding = new Padding(6, 2, 0, 2);
        menuStrip.TabIndex = 10;

        // hamburgerMenuItem (☰)
        hamburgerMenuItem.DropDownItems.AddRange(new ToolStripItem[] { infoMenuItem, aboutMenuItem, donationMenuItem });
        hamburgerMenuItem.Name = "hamburgerMenuItem";
        hamburgerMenuItem.Text = "☰";
        hamburgerMenuItem.Font = new Font("Segoe UI", 11F);

        // infoMenuItem
        infoMenuItem.Name = "infoMenuItem";
        infoMenuItem.Text = "Info";
        infoMenuItem.Font = new Font("Segoe UI", 9F);
        infoMenuItem.Click += InfoMenuItem_Click;

        // aboutMenuItem
        aboutMenuItem.Name = "aboutMenuItem";
        aboutMenuItem.Text = "About";
        aboutMenuItem.Font = new Font("Segoe UI", 9F);
        aboutMenuItem.Click += AboutMenuItem_Click;

        // donationMenuItem
        donationMenuItem.Name = "donationMenuItem";
        donationMenuItem.Text = "Donation";
        donationMenuItem.Font = new Font("Segoe UI", 9F);
        donationMenuItem.Click += DonationMenuItem_Click;

        // panelBody
        panelBody.Controls.Add(panelList);
        panelBody.Controls.Add(btnUnprotect);
        panelBody.Controls.Add(btnSelectAll);
        panelBody.Controls.Add(lblStatus);
        panelBody.Controls.Add(btnBrowse);
        panelBody.Controls.Add(txtProj);
        panelBody.Controls.Add(lblProj);
        panelBody.Dock = DockStyle.Fill;
        panelBody.Name = "panelBody";

        // lblProj
        lblProj.AutoSize = true;
        lblProj.Font = new Font("Segoe UI", 10.5F);
        lblProj.Location = new Point(16, 22);
        lblProj.Name = "lblProj";
        lblProj.Text = "STEP 7 project (.s7p or project folder) — remove know-how block protection:";

        // txtProj
        txtProj.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtProj.Location = new Point(16, 60);
        txtProj.Size = new Size(700, 28);
        txtProj.TabIndex = 0;
        txtProj.KeyDown += txtProj_KeyDown;

        // btnBrowse
        btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBrowse.Location = new Point(728, 59);
        btnBrowse.Size = new Size(108, 28);
        btnBrowse.Font = new Font("Segoe UI", 10F);
        btnBrowse.TabIndex = 1;
        btnBrowse.Text = "Browse…";
        btnBrowse.Click += btnBrowse_Click;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9.5F);
        lblStatus.Location = new Point(16, 104);
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "Select a STEP 7 project to list its know-how-protected blocks.";

        // btnSelectAll
        btnSelectAll.Location = new Point(16, 130);
        btnSelectAll.Size = new Size(150, 40);
        btnSelectAll.Font = new Font("Segoe UI", 10F);
        btnSelectAll.TabIndex = 2;
        btnSelectAll.Text = "Select all";
        btnSelectAll.Enabled = false;
        btnSelectAll.Click += btnSelectAll_Click;

        // btnUnprotect
        btnUnprotect.Location = new Point(178, 130);
        btnUnprotect.Size = new Size(330, 40);
        btnUnprotect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnUnprotect.TabIndex = 3;
        btnUnprotect.Text = "Remove protection from selected (backup)";
        btnUnprotect.Enabled = false;
        btnUnprotect.Click += btnUnprotect_Click;

        // panelList (custom layout: class headers + block checkboxes in several columns)
        panelList.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        panelList.AutoScroll = true;
        panelList.BackColor = Color.White;
        panelList.BorderStyle = BorderStyle.FixedSingle;
        panelList.Location = new Point(16, 184);
        panelList.Name = "panelList";
        panelList.Size = new Size(820, 292);
        panelList.TabIndex = 4;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(864, 520);
        Controls.Add(panelBody);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(760, 480);
        Name = "Form1";
        Text = "S7 Unblocker — remove know-how protection from STEP 7 blocks";

        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        panelBody.ResumeLayout(false);
        panelBody.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
