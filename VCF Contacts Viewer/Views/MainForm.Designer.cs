namespace VCF_Contacts_Viewer
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlHeader = new Panel();
            lblFileName = new Label();
            lblFileInfo = new Label();
            btnOpen = new Button();
            pnlStart = new TableLayoutPanel();
            picStart = new PictureBox();
            lblStartTitle = new Label();
            lblStartHint = new Label();
            lblStartNote = new Label();
            pnlOutput = new Panel();
            txtOutput = new TextBox();
            pnlContacts = new Panel();
            lstContacts = new ListBox();
            pnlSearch = new Panel();
            txtSearch = new TextBox();
            ssMain = new StatusStrip();
            toolStripLblStatus = new ToolStripStatusLabel();
            toolStripStatusLblVersion = new ToolStripStatusLabel();
            toolStripStatusLblCopyright = new ToolStripStatusLabel();
            pnlHeader.SuspendLayout();
            pnlStart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStart).BeginInit();
            pnlOutput.SuspendLayout();
            ssMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 30, 30);
            pnlHeader.Controls.Add(btnOpen);
            pnlHeader.Controls.Add(lblFileInfo);
            pnlHeader.Controls.Add(lblFileName);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = Color.White;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1120, 96);
            pnlHeader.TabIndex = 0;
            // 
            // lblFileName
            // 
            lblFileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFileName.AutoEllipsis = true;
            lblFileName.Font = new Font("Segoe UI Semibold", 13F);
            lblFileName.Location = new Point(20, 14);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(850, 36);
            lblFileName.TabIndex = 1;
            lblFileName.Text = "No file open";
            lblFileName.UseMnemonic = false;
            // 
            // lblFileInfo
            // 
            lblFileInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFileInfo.Font = new Font("Segoe UI", 10F);
            lblFileInfo.ForeColor = Color.FromArgb(224, 224, 224);
            lblFileInfo.Location = new Point(21, 52);
            lblFileInfo.Name = "lblFileInfo";
            lblFileInfo.Size = new Size(849, 30);
            lblFileInfo.TabIndex = 2;
            lblFileInfo.Text = "Choose a .vcf file to begin";
            // 
            // btnOpen
            // 
            btnOpen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpen.BackColor = Color.FromArgb(15, 98, 181);
            btnOpen.Cursor = Cursors.Hand;
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.FlatAppearance.MouseDownBackColor = Color.FromArgb(10, 66, 122);
            btnOpen.FlatAppearance.MouseOverBackColor = Color.FromArgb(12, 80, 148);
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Font = new Font("Segoe UI Semibold", 11F);
            btnOpen.ForeColor = Color.White;
            btnOpen.Location = new Point(890, 20);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(210, 56);
            btnOpen.TabIndex = 0;
            btnOpen.Text = "Open File";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += BtnOpen_Click;
            // 
            // pnlStart
            // 
            pnlStart.BackColor = Color.White;
            pnlStart.ColumnCount = 1;
            pnlStart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlStart.Controls.Add(picStart, 0, 1);
            pnlStart.Controls.Add(lblStartTitle, 0, 2);
            pnlStart.Controls.Add(lblStartHint, 0, 3);
            pnlStart.Controls.Add(lblStartNote, 0, 4);
            pnlStart.Dock = DockStyle.Fill;
            pnlStart.Location = new Point(0, 96);
            pnlStart.Name = "pnlStart";
            pnlStart.RowCount = 6;
            pnlStart.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlStart.RowStyles.Add(new RowStyle());
            pnlStart.RowStyles.Add(new RowStyle());
            pnlStart.RowStyles.Add(new RowStyle());
            pnlStart.RowStyles.Add(new RowStyle());
            pnlStart.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlStart.Size = new Size(1120, 608);
            pnlStart.TabIndex = 1;
            pnlStart.Paint += PnlStart_Paint;
            pnlStart.Resize += PnlStart_Resize;            
            // 
            // picStart
            // 
            picStart.Anchor = AnchorStyles.None;
            picStart.Location = new Point(520, 200);
            picStart.Margin = new Padding(3, 3, 3, 16);
            picStart.Name = "picStart";
            picStart.Size = new Size(80, 86);
            picStart.SizeMode = PictureBoxSizeMode.Zoom;
            picStart.TabIndex = 0;
            picStart.TabStop = false;
            // 
            // lblStartTitle
            // 
            lblStartTitle.Anchor = AnchorStyles.None;
            lblStartTitle.AutoSize = true;
            lblStartTitle.Font = new Font("Segoe UI Semibold", 17F);
            lblStartTitle.Location = new Point(300, 300);
            lblStartTitle.Margin = new Padding(3, 0, 3, 10);
            lblStartTitle.Name = "lblStartTitle";
            lblStartTitle.Size = new Size(520, 40);
            lblStartTitle.TabIndex = 1;
            lblStartTitle.Text = "Open a .vcf file to see your contacts";
            // 
            // lblStartHint
            // 
            lblStartHint.Anchor = AnchorStyles.None;
            lblStartHint.AutoSize = true;
            lblStartHint.Font = new Font("Segoe UI", 11F);
            lblStartHint.ForeColor = Color.FromArgb(85, 85, 85);
            lblStartHint.Location = new Point(420, 350);
            lblStartHint.Margin = new Padding(3, 0, 3, 8);
            lblStartHint.Name = "lblStartHint";
            lblStartHint.Size = new Size(280, 25);
            lblStartHint.TabIndex = 2;
            lblStartHint.Text = "Click Open File, or drop a file here.";            
            // 
            // lblStartNote
            // 
            lblStartNote.Anchor = AnchorStyles.None;
            lblStartNote.AutoSize = true;
            lblStartNote.Font = new Font("Segoe UI", 9.75F);
            lblStartNote.ForeColor = Color.FromArgb(102, 102, 102);
            lblStartNote.Location = new Point(400, 385);
            lblStartNote.Name = "lblStartNote";
            lblStartNote.Size = new Size(320, 23);
            lblStartNote.TabIndex = 3;
            lblStartNote.Text = "Your file is only read. It is never changed.";
            // 
            // pnlOutput
            // 
            pnlOutput.BackColor = Color.White;
            pnlOutput.Controls.Add(txtOutput);
            pnlOutput.Dock = DockStyle.Fill;
            pnlOutput.Location = new Point(0, 96);
            pnlOutput.Name = "pnlOutput";
            pnlOutput.Padding = new Padding(20, 16, 0, 0);
            pnlOutput.Size = new Size(1120, 608);
            pnlOutput.TabIndex = 2;
            pnlOutput.Visible = false;
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.White;
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Font = new Font("Consolas", 11F);
            txtOutput.ForeColor = Color.FromArgb(31, 31, 31);
            txtOutput.Location = new Point(20, 16);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(1100, 592);
            txtOutput.TabIndex = 0;
                        // 
            // pnlContacts
            // 
            pnlContacts.BackColor = Color.FromArgb(214, 214, 214);
            pnlContacts.Controls.Add(lstContacts);
            pnlContacts.Controls.Add(pnlSearch);            
            pnlContacts.Dock = DockStyle.Left;
            pnlContacts.Location = new Point(0, 96);
            pnlContacts.Name = "pnlContacts";
            pnlContacts.Padding = new Padding(0, 0, 1, 0);
            pnlContacts.Size = new Size(310, 608);
            pnlContacts.TabIndex = 1;
            pnlContacts.Visible = false;
            // 
            // lstContacts
            // 
            lstContacts.BackColor = Color.FromArgb(247, 247, 247);
            lstContacts.BorderStyle = BorderStyle.None;
            lstContacts.Dock = DockStyle.Fill;
            lstContacts.DrawMode = DrawMode.OwnerDrawFixed;
            lstContacts.Font = new Font("Segoe UI", 10.5F);
            lstContacts.ForeColor = Color.FromArgb(31, 31, 31);
            lstContacts.IntegralHeight = false;
            lstContacts.Location = new Point(0, 0);
            lstContacts.Name = "lstContacts";
            lstContacts.Size = new Size(309, 608);
            lstContacts.TabIndex = 1;
            lstContacts.DrawItem += LstContacts_DrawItem;
            lstContacts.SelectedIndexChanged += LstContacts_SelectedIndexChanged;
                        // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(247, 247, 247);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 0);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(10, 12, 10, 10);
            pnlSearch.Size = new Size(309, 56);
            pnlSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(10, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name  (Ctrl+F)";
            txtSearch.Size = new Size(289, 31);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // ssMain
            // 
            ssMain.AutoSize = false;
            ssMain.BackColor = Color.FromArgb(240, 240, 240);
            ssMain.ForeColor = Color.FromArgb(74, 74, 74);
            ssMain.ImageScalingSize = new Size(20, 20);
            ssMain.Items.AddRange(new ToolStripItem[] { toolStripLblStatus, toolStripStatusLblVersion, toolStripStatusLblCopyright });
            ssMain.Location = new Point(0, 704);
            ssMain.Name = "ssMain";
            ssMain.Size = new Size(1120, 36);
            ssMain.SizingGrip = false;
            ssMain.TabIndex = 3;
            // 
            // toolStripLblStatus
            // 
            toolStripLblStatus.Margin = new Padding(12, 4, 0, 2);
            toolStripLblStatus.Name = "toolStripLblStatus";
            toolStripLblStatus.Size = new Size(900, 30);
            toolStripLblStatus.Spring = true;
            toolStripLblStatus.Text = "Ready";
            toolStripLblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLblVersion
            // 
            toolStripStatusLblVersion.Margin = new Padding(0, 4, 10, 2);
            toolStripStatusLblVersion.Name = "toolStripStatusLblVersion";
            toolStripStatusLblVersion.Size = new Size(57, 30);
            toolStripStatusLblVersion.Text = "Version";
            // 
            // toolStripStatusLblCopyright
            // 
            toolStripStatusLblCopyright.BorderSides = ToolStripStatusLabelBorderSides.Left;
            toolStripStatusLblCopyright.Margin = new Padding(0, 4, 10, 2);
            toolStripStatusLblCopyright.Name = "toolStripStatusLblCopyright";
            toolStripStatusLblCopyright.Padding = new Padding(10, 0, 0, 0);
            toolStripStatusLblCopyright.Size = new Size(88, 30);
            toolStripStatusLblCopyright.Text = "Copyright";
            // 
            // MainForm
            // 
            AllowDrop = true;            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1120, 740);
            Controls.Add(pnlOutput);
            Controls.Add(pnlStart);
            Controls.Add(pnlContacts);
            Controls.Add(pnlHeader);
            Controls.Add(ssMain);
            ForeColor = Color.FromArgb(31, 31, 31);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(800, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VCF Contacts Viewer";
            Load += MainForm_Load;
            DragEnter += MainForm_DragEnter;
            DragDrop += MainForm_DragDrop;            
            pnlHeader.ResumeLayout(false);
            pnlStart.ResumeLayout(false);
            pnlStart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStart).EndInit();
            pnlOutput.ResumeLayout(false);
            pnlOutput.PerformLayout();
            ssMain.ResumeLayout(false);
            ssMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblFileName;
        private Label lblFileInfo;
        private Button btnOpen;
        private TableLayoutPanel pnlStart;
        private PictureBox picStart;
        private Label lblStartTitle;
        private Label lblStartHint;
        private Label lblStartNote;
        private Panel pnlOutput;
        private TextBox txtOutput;
        private Panel pnlContacts;
        private ListBox lstContacts;
        private Panel pnlSearch;
        private TextBox txtSearch;
        private StatusStrip ssMain;
        private ToolStripStatusLabel toolStripLblStatus;
        private ToolStripStatusLabel toolStripStatusLblVersion;
        private ToolStripStatusLabel toolStripStatusLblCopyright;
    }
}