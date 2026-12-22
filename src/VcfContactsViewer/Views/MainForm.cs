namespace VcfContactsViewer
{
    public partial class MainForm : Form
    {
        private List<Contact> _contacts = [];
        private List<Contact> _visibleContacts = [];

        private int _lastIndex = -1;

        /// <summary>
        /// One row of the contact list: "All contacts", a letter, or a contact.
        /// </summary>
        private sealed record ListRow(string Text, Contact? Contact, bool IsHeader)
        {
            public override string ToString() => Text;
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            if (Icon is not null)
            {
                using Icon largeIcon = new(Icon, 64, 64);
                picStart.Image = largeIcon.ToBitmap();
            }
            lstContacts.ItemHeight = lstContacts.Font.Height + 10;

            toolStripStatusLblVersion.Text = $"Version {Application.ProductVersion}";
            toolStripStatusLblCopyright.Text = $"© 2025 - {DateTime.Now.Year} {Application.CompanyName}";
        }

        private void BtnOpen_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new();
            ofd.Filter = "VCF Files (*.vcf)|*.vcf";
            ofd.Title = "Select a VCF File";

            if (ofd.ShowDialog() == DialogResult.OK)
                LoadFile(ofd.FileName);
        }

        /// <summary>
        /// Reads a VCF file and shows its contacts. If the file cannot be read, the screen stays as it was.
        /// </summary>
        private void LoadFile(string filePath)
        {
            List<Contact> contacts;
            long fileSize;

            try
            {
                contacts = [.. VcfParser.Parse(filePath)
                    .OrderBy(c => c.GroupKey != "#")
                    .ThenBy(c => c.GroupKey, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(c => c.DisplayName == Contact.NoNameText)
                    .ThenBy(c => c.DisplayName, StringComparer.CurrentCultureIgnoreCase)];
                fileSize = new FileInfo(filePath).Length;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"This file could not be opened.\n\n{ex.Message}",
                    "Cannot Open File",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _contacts = contacts;

            string count = _contacts.Count == 1 ? "1 contact" : $"{_contacts.Count:N0} contacts";
            lblFileName.Text = Path.GetFileName(filePath);
            lblFileInfo.Text = $"{count}  |  {fileSize / 1024.0:N2} KB";
            btnOpen.Text = "Open Another File";

            pnlStart.Visible = false;
            pnlContacts.Visible = _contacts.Count > 0;
            pnlOutput.Visible = true;

            // Clearing the box runs the search by itself. If it is already empty, run it here.
            if (txtSearch.TextLength > 0)
                txtSearch.Clear();
            else
                ApplySearch();
        }

        private void ApplySearch()
        {
            _visibleContacts = ContactSearch.Filter(_contacts, txtSearch.Text);

            FillContactList();

            toolStripLblStatus.Text = _visibleContacts.Count == _contacts.Count
                ? "File opened"
                : $"Showing {_visibleContacts.Count:N0} of {_contacts.Count:N0} contacts";
        }

        private void FillContactList()
        {
            lstContacts.BeginUpdate();
            lstContacts.Items.Clear();

            if (_visibleContacts.Count > 0)
            {
                bool isFiltered = _visibleContacts.Count < _contacts.Count;
                lstContacts.Items.Add(new ListRow(isFiltered ? "All matches" : "All contacts", null, false));

                string? group = null;
                foreach (var c in _visibleContacts)
                {
                    if (c.GroupKey != group)
                    {
                        group = c.GroupKey;
                        lstContacts.Items.Add(new ListRow(group, null, true));
                    }

                    lstContacts.Items.Add(new ListRow(c.DisplayName, c, false));
                }
            }

            lstContacts.EndUpdate();
            _lastIndex = -1;

            // Selecting the first item also shows the contacts.
            if (_visibleContacts.Count > 0)
                lstContacts.SelectedIndex = 0;
            else if (_contacts.Count == 0)
                txtOutput.Text = "No contacts were found in this file.";
            else
                txtOutput.Text = $"No contacts match \"{txtSearch.Text.Trim()}\".";
        }

        private void LstContacts_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int index = lstContacts.SelectedIndex;
            if (index < 0)
                return;

            var row = (ListRow)lstContacts.Items[index];

            if (row.IsHeader)
            {
                // Letters cannot be selected. Moving up goes to the contact above, anything else to the one below.
                int step = index == _lastIndex - 1 ? -1 : 1;
                lstContacts.SelectedIndex = index + step;
                return;
            }

            _lastIndex = index;

            if (row.Contact == null)
                ShowAllContacts();
            else
                ShowOneContact(row.Contact);
        }

        private void ShowAllContacts()
        {
            StringBuilder sb = new();

            foreach (var c in _visibleContacts)
            {
                AppendContact(sb, c);
                sb.AppendLine(new string('-', 40));
            }

            txtOutput.Text = sb.ToString();
        }

        private void ShowOneContact(Contact contact)
        {
            StringBuilder sb = new();
            AppendContact(sb, contact);
            txtOutput.Text = sb.ToString();
        }

        private static void AppendContact(StringBuilder sb, Contact c)
        {
            sb.AppendLine("Contact:");
            AppendField(sb, "Name", [c.FullName], showWhenEmpty: true);
            AppendField(sb, "Nickname", [c.Nickname]);
            AppendField(sb, "Phone", c.Phones, showWhenEmpty: true);
            AppendField(sb, "Email", c.Emails, showWhenEmpty: true);
            if (!c.IsBusiness)
                AppendField(sb, "Company", [c.Company], showWhenEmpty: true);
            AppendField(sb, "Department", [c.Department]);
            AppendField(sb, "Job title", [c.JobTitle]);
            AppendField(sb, "Role", [c.Role]);
            AppendField(sb, "Address", [string.Join("\n\n", c.Addresses)]);
            AppendField(sb, "Birthday", [c.Birthday]);
            AppendField(sb, "Anniversary", [c.Anniversary]);
            AppendField(sb, "Website", c.Websites);
            AppendField(sb, "Messaging", c.Messaging);
            AppendField(sb, "Social", c.SocialProfiles);
            AppendField(sb, "Related", c.RelatedPeople);
            AppendField(sb, "Groups", [string.Join(", ", c.Groups)]);
            AppendField(sb, "Notes", c.Notes);
        }

        /// <summary>
        /// Adds one field to the output. Extra values and lines are aligned under the first one.
        /// </summary>
        // "Anniversary" is the longest label.
        private const int LabelWidth = 11;

        /// <summary>
        /// Adds one field to the output. Extra values and lines are aligned under the first one.
        /// </summary>
        private static void AppendField(StringBuilder sb, string label, IEnumerable<string> values, bool showWhenEmpty = false)
        {
            string text = string.Join("\n", values);

            if (text.Length == 0 && !showWhenEmpty)
                return;

            string indent = new(' ', LabelWidth + 4);
            text = text.ReplaceLineEndings(Environment.NewLine + indent);

            sb.AppendLine($"  {label.PadRight(LabelWidth)}: {text}");
        }

        /// <summary>
        /// Draws one row of the list. Long names end with dots so they stay on one line.
        /// </summary>
        private void LstContacts_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            var row = (ListRow)lstContacts.Items[e.Index];
            bool isSelected = !row.IsHeader && (e.State & DrawItemState.Selected) != 0;

            Color accent = Color.FromArgb(15, 98, 181);
            Color backColor = isSelected ? accent : row.IsHeader ? Color.FromArgb(232, 232, 232) : lstContacts.BackColor;
            Color textColor = isSelected ? Color.White : row.IsHeader ? accent : lstContacts.ForeColor;
            bool isBold = row.IsHeader || row.Contact == null;

            using SolidBrush brush = new(backColor);
            using Font font = new(lstContacts.Font, isBold ? FontStyle.Bold : FontStyle.Regular);

            e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                row.Text,
                font,
                Rectangle.Inflate(e.Bounds, -12, 0),
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void MainForm_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = GetDroppedVcfFile(e) == null ? DragDropEffects.None : DragDropEffects.Copy;
        }

        private void MainForm_DragDrop(object? sender, DragEventArgs e)
        {
            if (GetDroppedVcfFile(e) is not string filePath)
                return;

            Activate();

            // Load after the drop ends, so an error message does not freeze File Explorer.
            BeginInvoke(() => LoadFile(filePath));
        }

        /// <summary>
        /// Returns the dropped file path, or null when it is not a single .vcf file.
        /// </summary>
        private static string? GetDroppedVcfFile(DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length != 1)
                return null;

            return Path.GetExtension(files[0]).Equals(".vcf", StringComparison.OrdinalIgnoreCase)
                ? files[0]
                : null;
        }

        /// <summary>
        /// Draws the dashed border on the start screen.
        /// </summary>
        private void PnlStart_Paint(object? sender, PaintEventArgs e)
        {
            using Pen pen = new(Color.FromArgb(185, 185, 185), 2);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            e.Graphics.DrawRectangle(pen, Rectangle.Inflate(pnlStart.ClientRectangle, -24, -24));
        }

        private void PnlStart_Resize(object? sender, EventArgs e)
        {
            pnlStart.Invalidate();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            ApplySearch();
        }

        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && txtSearch.TextLength > 0)
            {
                txtSearch.Clear();
                e.SuppressKeyPress = true;
            }
            else if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter) && lstContacts.Items.Count > 0)
            {
                lstContacts.Focus();
                e.SuppressKeyPress = true;
            }
        }

        /// <summary>
        /// Ctrl+F moves to the search box from anywhere in the window.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F) && pnlContacts.Visible)
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
