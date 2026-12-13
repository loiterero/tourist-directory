using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MainForm
{
    internal sealed class RegistrationEditorForm : Form
    {
        private readonly ComboBox _destination = new ComboBox();
        private readonly TextBox _visitorName = new TextBox();
        private readonly TextBox _contact = new TextBox();
        private readonly DateTimePicker _visitDate = new DateTimePicker();
        private readonly NumericUpDown _guests = new NumericUpDown();
        private readonly TextBox _status = new TextBox();

        public int DestinationId { get { return Convert.ToInt32(_destination.SelectedValue); } }
        public string VisitorName { get { return _visitorName.Text.Trim(); } }
        public string ContactNumber { get { return _contact.Text.Trim(); } }
        public DateTime VisitDate { get { return _visitDate.Value.Date; } }
        public int Guests { get { return Decimal.ToInt32(_guests.Value); } }
        public string Status { get { return _status.Text.Trim(); } }

        public RegistrationEditorForm(DataTable destinations, int destinationId, string visitorName,
            string contactNumber, DateTime visitDate, int guests, string status)
        {
            Text = "Edit visitor registration";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(480, 330);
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
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int row = 0; row < 6; row++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            }
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(layout);

            AddField(layout, "Destination", _destination, 0);
            _destination.DropDownStyle = ComboBoxStyle.DropDownList;
            _destination.DataSource = destinations;
            _destination.DisplayMember = "Name";
            _destination.ValueMember = "Id";
            _destination.SelectedValue = destinationId;

            AddField(layout, "Visitor", _visitorName, 1);
            _visitorName.Text = visitorName;
            _visitorName.MaxLength = 150;
            _visitorName.KeyPress += (sender, args) => VisitorInputValidation.RestrictNameKeyPress(args);
            AddField(layout, "Contact number", _contact, 2);
            _contact.Text = contactNumber;
            _contact.MaxLength = 11;
            _contact.KeyPress += (sender, args) => VisitorInputValidation.RestrictContactKeyPress(args);
            AddField(layout, "Visit date", _visitDate, 3);
            _visitDate.Format = DateTimePickerFormat.Short;
            _visitDate.Value = visitDate < _visitDate.MinDate ? DateTime.Today : visitDate;
            AddField(layout, "Guests", _guests, 4);
            _guests.Minimum = 1;
            _guests.Maximum = 100;
            _guests.Value = Math.Max(1, Math.Min(100, guests));
            AddField(layout, "Status", _status, 5);
            _status.Text = status;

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

        private static void AddField(TableLayoutPanel layout, string labelText, Control input, int row)
        {
            layout.Controls.Add(new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(58, 46, 34)
            }, 0, row);
            input.Dock = DockStyle.Fill;
            layout.Controls.Add(input, 1, row);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (_destination.SelectedValue == null || string.IsNullOrWhiteSpace(VisitorName) || string.IsNullOrWhiteSpace(ContactNumber) || string.IsNullOrWhiteSpace(Status))
            {
                MessageBox.Show(this, "Destination, visitor, contact number, and status are required.",
                    "Check registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!VisitorInputValidation.IsLettersAndSpaces(VisitorName) || !VisitorInputValidation.IsElevenDigits(ContactNumber))
            {
                MessageBox.Show(this, "Use letters and spaces only for the visitor name, and enter exactly 11 contact digits.",
                    "Invalid registration details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (VisitorName.Length > 150 || Status.Length > 30)
            {
                MessageBox.Show(this, "Visitor name must be at most 150 characters and status 30.",
                    "Registration details too long", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
