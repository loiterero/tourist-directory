using System;
using System.Drawing;
using System.Windows.Forms;

namespace MainForm
{
    internal sealed class DestinationEditorForm : Form
    {
        private readonly TextBox _name = new TextBox();
        private readonly TextBox _location = new TextBox();
        private readonly TextBox _category = new TextBox();
        private readonly TextBox _description = new TextBox();

        public string DestinationName { get { return _name.Text.Trim(); } }
        public string Location { get { return _location.Text.Trim(); } }
        public string Category { get { return _category.Text.Trim(); } }
        public string Description { get { return _description.Text.Trim(); } }

        public DestinationEditorForm(string title, string name, string location, string category, string description)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(460, 315);
            Font = new Font("Segoe UI", 9F);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 5,
                AutoSize = false
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            Controls.Add(layout);

            AddField(layout, "Name", _name, 0, name, false);
            AddField(layout, "Location", _location, 1, location, false);
            AddField(layout, "Category", _category, 2, category, false);
            AddField(layout, "Description", _description, 3, description, true);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            var save = new Button { Text = "Save", Width = 90, DialogResult = DialogResult.None };
            var cancel = new Button { Text = "Cancel", Width = 90, DialogResult = DialogResult.Cancel };
            save.Click += Save_Click;
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 4);
            layout.SetColumnSpan(buttons, 2);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private static void AddField(TableLayoutPanel layout, string labelText, TextBox input, int row, string value, bool multiline)
        {
            var label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            input.Dock = DockStyle.Fill;
            input.Text = value ?? string.Empty;
            if (multiline)
            {
                input.Multiline = true;
                input.ScrollBars = ScrollBars.Vertical;
            }

            layout.Controls.Add(label, 0, row);
            layout.Controls.Add(input, 1, row);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DestinationName) || string.IsNullOrWhiteSpace(Location) || string.IsNullOrWhiteSpace(Category))
            {
                MessageBox.Show(this, "Name, location, and category are required.", "Check destination details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DestinationName.Length > 150 || Location.Length > 150 || Category.Length > 80 || Description.Length > 1000)
            {
                MessageBox.Show(this, "Name and location must be 150 characters or less, category 80, and description 1,000.",
                    "Destination details are too long", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
