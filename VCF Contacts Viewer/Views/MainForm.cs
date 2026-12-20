namespace VCF_Contacts_Viewer
{
    public partial class MainForm : Form
    {
        private List<ContactViewModel> _contacts = [];

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            picStart.Image = new Icon(Icon, 64, 64).ToBitmap();
            lstContacts.ItemHeight = lstContacts.Font.Height + 10;

            toolStripStatusLblVersion.Text = $"Version {Application.ProductVersion}";
            toolStripStatusLblCopyright.Text = $"© 2025 - {DateTime.Now.Year} {Application.CompanyName}";
        }

        private void BtnOpen_Click(object sender, EventArgs e)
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
            List<ContactViewModel> contacts;
            long fileSize;

            try
            {
                contacts = [.. VcfParserHelper.Parse(filePath)
                    .OrderBy(c => c.FullName.Length == 0)
                    .ThenBy(c => c.FullName, StringComparer.CurrentCultureIgnoreCase)];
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
            toolStripLblStatus.Text = "File opened";

            pnlStart.Visible = false;
            pnlContacts.Visible = _contacts.Count > 0;
            pnlOutput.Visible = true;

            FillContactList();
        }

        private void FillContactList()
        {
            lstContacts.BeginUpdate();
            lstContacts.Items.Clear();

            if (_contacts.Count > 0)
            {
                lstContacts.Items.Add("All contacts");
                lstContacts.Items.AddRange(_contacts.Select(c => c.DisplayName).ToArray<object>());
            }

            lstContacts.EndUpdate();

            // Selecting the first item also shows all contacts.
            if (_contacts.Count > 0)
                lstContacts.SelectedIndex = 0;
            else
                txtOutput.Text = "No contacts were found in this file.";
        }

        private void LstContacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstContacts.SelectedIndex;

            if (index == 0)
                ShowAllContacts();
            else if (index > 0)
                ShowOneContact(_contacts[index - 1]);
        }

        private void ShowAllContacts()
        {
            StringBuilder sb = new();

            foreach (var c in _contacts)
            {
                AppendContact(sb, c);
                sb.AppendLine(new string('-', 40));
            }

            txtOutput.Text = sb.ToString();
        }

        private void ShowOneContact(ContactViewModel contact)
        {
            StringBuilder sb = new();
            AppendContact(sb, contact);
            txtOutput.Text = sb.ToString();
        }

        private static void AppendContact(StringBuilder sb, ContactViewModel c)
        {
            sb.AppendLine("Contact:");
            AppendField(sb, "Name", [c.FullName], showWhenEmpty: true);
            AppendField(sb, "Nickname", [c.Nickname]);
            AppendField(sb, "Phone", c.Phones, showWhenEmpty: true);
            AppendField(sb, "Email", c.Emails, showWhenEmpty: true);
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
        private void LstContacts_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool isSelected = (e.State & DrawItemState.Selected) != 0;
            Color backColor = isSelected ? Color.FromArgb(15, 98, 181) : lstContacts.BackColor;
            Color textColor = isSelected ? Color.White : lstContacts.ForeColor;

            using SolidBrush brush = new(backColor);
            using Font font = new(lstContacts.Font, e.Index == 0 ? FontStyle.Bold : FontStyle.Regular);

            e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                lstContacts.Items[e.Index].ToString(),
                font,
                Rectangle.Inflate(e.Bounds, -12, 0),
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = GetDroppedVcfFile(e) == null ? DragDropEffects.None : DragDropEffects.Copy;
        }

        private void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            string filePath = GetDroppedVcfFile(e);
            if (filePath == null)
                return;

            Activate();

            // Load after the drop ends, so an error message does not freeze File Explorer.
            BeginInvoke(() => LoadFile(filePath));
        }

        /// <summary>
        /// Returns the dropped file path, or null when it is not a single .vcf file.
        /// </summary>
        private static string GetDroppedVcfFile(DragEventArgs e)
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
        private void PnlStart_Paint(object sender, PaintEventArgs e)
        {
            using Pen pen = new(Color.FromArgb(185, 185, 185), 2);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            e.Graphics.DrawRectangle(pen, Rectangle.Inflate(pnlStart.ClientRectangle, -24, -24));
        }

        private void PnlStart_Resize(object sender, EventArgs e)
        {
            pnlStart.Invalidate();
        }
    }
}