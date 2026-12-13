using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MainForm
{
    internal sealed class FeedbackEditorForm : Form
    {
        private readonly TextBox _destination = new TextBox();
        private readonly TextBox _visitorName = new TextBox();
        private readonly TextBox _contactNumber = new TextBox();
        private readonly NumericUpDown _rating = new NumericUpDown();
        private readonly TextBox _tags = new TextBox();
        private readonly TextBox _comment = new TextBox();

        public string Destination { get { return _destination.Text.Trim(); } }
        public string VisitorName { get { return _visitorName.Text.Trim(); } }
        public string ContactNumber { get { return _contactNumber.Text.Trim(); } }
        public int Rating { get { return Decimal.ToInt32(_rating.Value); } }
        public string[] Tags
        {
            get
            {
                return _tags.Text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(tag => tag.Trim())
                    .Where(tag => tag.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
        }
        public string Comment { get { return _comment.Text.Trim(); } }

        public FeedbackEditorForm(string destination, string visitorName, string contactNumber,
            int rating, string tags, string comment)
        {
            Text = "Edit saved feedback";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(480, 450);
            BackColor = Color.FromArgb(243, 235, 221);
            Font = new Font("Segoe UI", 9.5F);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 7,
                BackColor = BackColor
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            Controls.Add(layout);

            AddField(layout, "Destination", _destination, 0, destination, false);
            AddField(layout, "Visitor name", _visitorName, 1, visitorName, false);
            _visitorName.MaxLength = 150;
            _visitorName.KeyPress += (sender, args) => VisitorInputValidation.RestrictNameKeyPress(args);
            AddField(layout, "Contact number", _contactNumber, 2, contactNumber, false);
            _contactNumber.MaxLength = 11;
            _contactNumber.KeyPress += (sender, args) => VisitorInputValidation.RestrictContactKeyPress(args);
            AddField(layout, "Rating (1-5)", _rating, 3, null, false);
            _rating.Minimum = 1;
            _rating.Maximum = 5;
            _rating.Value = Math.Max(1, Math.Min(5, rating));
            AddField(layout, "Tags", _tags, 4, tags, false);
            AddField(layout, "Comment", _comment, 5, comment, true);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var save = new Button
            {
                Text = "Save changes",
                Width = 110,
                DialogResult = DialogResult.None,
                BackColor = Color.FromArgb(139, 94, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            var cancel = new Button { Text = "Cancel", Width = 85, DialogResult = DialogResult.Cancel };
            save.Click += Save_Click;
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 6);
            layout.SetColumnSpan(buttons, 2);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private static void AddField(TableLayoutPanel layout, string labelText, Control input, int row, string value, bool multiline)
        {
            layout.Controls.Add(new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(58, 46, 34)
            }, 0, row);
            input.Dock = DockStyle.Fill;
            if (input is TextBox textBox)
            {
                textBox.Text = value ?? string.Empty;
                if (multiline)
                {
                    textBox.Multiline = true;
                    textBox.ScrollBars = ScrollBars.Vertical;
                }
            }
            layout.Controls.Add(input, 1, row);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Destination))
            {
                MessageBox.Show(this, "Destination is required.", "Check feedback", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!VisitorInputValidation.IsLettersAndSpaces(VisitorName) || !VisitorInputValidation.IsElevenDigits(ContactNumber))
            {
                MessageBox.Show(this, "Use letters and spaces only for the visitor name, and enter exactly 11 contact digits.",
                    "Invalid feedback details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Destination.Length > 150 || Tags.Any(tag => tag.Length > 80) || Comment.Length > 2000)
            {
                MessageBox.Show(this, "Destination must be at most 150 characters, each tag 80, and comment 2,000.",
                    "Feedback details too long", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
