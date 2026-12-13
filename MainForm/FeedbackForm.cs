using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Driver;

namespace MainForm
{
    public partial class FeedbackForm : Form
    {
        private const string CommentPlaceholder = "Share a short suggestion or issue";
        private readonly ComboBox _destinationPicker = new ComboBox();
        private readonly ComboBox _ratingPicker = new ComboBox();
        private DataTable _destinations = new DataTable();

        public event EventHandler SavedFeedbackRequested;

        public FeedbackForm()
        {
            InitializeComponent();
            InitializeFeedbackPickers();
            pnlTable.Visible = false;
            Disposed += (sender, args) => ReplaceDestinationPhoto(null);
            btnAdd.Click += btnAdd_Click;
            button1.Click += button1_Click;
            txtVisitorName.KeyPress += (sender, args) => VisitorInputValidation.RestrictNameKeyPress(args);
            txtContactNumber.KeyPress += (sender, args) => VisitorInputValidation.RestrictContactKeyPress(args);
            textBox1.Enter += textBox1_Enter;
            textBox1.Leave += textBox1_Leave;
        }

        private void InitializeFeedbackPickers()
        {
            var destinationLabel = new Label
            {
                Text = "Destination",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty,
                Font = new Font("Cambria", 10.2F, FontStyle.Bold)
            };
            _destinationPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            _destinationPicker.Dock = DockStyle.Fill;
            _destinationPicker.Margin = Padding.Empty;
            _destinationPicker.SelectedIndexChanged += destinationPicker_SelectedIndexChanged;

            var ratingLabel = new Label
            {
                Text = "Rating",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty,
                Font = new Font("Cambria", 10.2F, FontStyle.Bold)
            };
            _ratingPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            _ratingPicker.Dock = DockStyle.Fill;
            _ratingPicker.Margin = Padding.Empty;
            for (int rating = 1; rating <= 5; rating++)
            {
                _ratingPicker.Items.Add(rating + " star" + (rating == 1 ? string.Empty : "s"));
            }
            _ratingPicker.SelectedIndex = 4;

            tlpPickers.Controls.Add(destinationLabel, 0, 0);
            tlpPickers.Controls.Add(ratingLabel, 1, 0);
            tlpPickers.Controls.Add(_destinationPicker, 0, 1);
            tlpPickers.Controls.Add(_ratingPicker, 1, 1);
        }

        private void FeedbackForm_Load(object sender, EventArgs e)
        {
            LoadDestinationOptions();
            LoadFeedback();
        }

        private void LoadDestinationOptions()
        {
            try
            {
                string selected = _destinationPicker.SelectedItem as string;
                _destinations = SqlDatabase.GetAllDestinations();
                _destinationPicker.Items.Clear();
                foreach (string destination in _destinations.AsEnumerable()
                    .Select(row => row.Field<string>("Name"))
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name))
                {
                    _destinationPicker.Items.Add(destination);
                }

                if (_destinationPicker.Items.Count > 0)
                {
                    _destinationPicker.SelectedItem = !string.IsNullOrEmpty(selected) && _destinationPicker.Items.Contains(selected)
                        ? selected
                        : _destinationPicker.Items[0];
                    UpdateDestinationCard(Convert.ToString(_destinationPicker.SelectedItem));
                }
                else
                {
                    lblDestName.Text = "No destinations yet";
                    lblDestSub.Text = "Add destinations in the Destinations screen";
                    ReplaceDestinationPhoto(null);
                }
            }
            catch (SqlException ex)
            {
                ShowSqlError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowSqlError(ex);
            }
            catch (FileNotFoundException ex)
            {
                ShowSqlError(ex);
            }
        }

        private void LoadFeedback()
        {
            try
            {
                double average;
                int count;
                new MongoFeedbackRepository().GetAll(out average, out count);
                lblRating.Text = average.ToString("0.0") + "★";
                lblReviews.Text = "Average rating - " + count + (count == 1 ? " review" : " reviews");
            }
            catch (MongoException ex)
            {
                ShowMongoError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowMongoError(ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string destination = _destinationPicker.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(destination))
            {
                MessageBox.Show(this, "Add a destination in the Destinations screen before submitting feedback.",
                    "Destination required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string visitorName = txtVisitorName.Text.Trim();
            string contactNumber = txtContactNumber.Text.Trim();
            if (!VisitorInputValidation.IsLettersAndSpaces(visitorName))
            {
                MessageBox.Show(this, "Use letters and spaces only for the visitor name.", "Invalid visitor name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVisitorName.Focus();
                return;
            }

            if (!VisitorInputValidation.IsElevenDigits(contactNumber))
            {
                MessageBox.Show(this, "Enter exactly 11 digits for the contact number.", "Invalid contact number",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return;
            }

            int rating = _ratingPicker.SelectedIndex + 1;
            string[] tags = new[] { chkInfo, chkAccess, chkClean, chkStaff, chkCrowded }
                .Where(checkBox => checkBox.Checked)
                .Select(checkBox => checkBox.Text)
                .ToArray();
            string comment = textBox1.Text == CommentPlaceholder ? string.Empty : textBox1.Text.Trim();

            try
            {
                new MongoFeedbackRepository().Add(destination, visitorName, contactNumber, rating, tags, comment);
                txtVisitorName.Clear();
                txtContactNumber.Clear();
                textBox1.Clear();
                ResetTags();
                LoadFeedback();
                MessageBox.Show(this, "Feedback saved.", "Thank you", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MongoException ex)
            {
                ShowMongoError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowMongoError(ex);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SavedFeedbackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void destinationPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDestinationCard(_destinationPicker.SelectedItem as string);
        }

        private void UpdateDestinationCard(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                return;
            }

            lblDestName.Text = destination;
            DataRow row = _destinations.AsEnumerable()
                .FirstOrDefault(item => string.Equals(item.Field<string>("Name"), destination, StringComparison.OrdinalIgnoreCase));
            if (row == null)
            {
                lblDestSub.Text = "Selected destination";
                ReplaceDestinationPhoto(null);
                return;
            }

            lblDestSub.Text = Convert.ToString(row["Location"]) + " - " + Convert.ToString(row["Category"]);
            string fileName = Convert.ToString(row["ImageFileName"]);
            string path = string.IsNullOrWhiteSpace(fileName)
                ? null
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
            if (path == null)
            {
                ReplaceDestinationPhoto(null);
                return;
            }

            if (!File.Exists(path))
            {
                ReplaceDestinationPhoto(null);
                MessageBox.Show(this, "The destination photo was not found:\r\n" + path,
                    "Destination photo missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Image image = Image.FromFile(path))
            {
                ReplaceDestinationPhoto(new Bitmap(image));
            }
        }

        private void ReplaceDestinationPhoto(Image image)
        {
            Image previous = picDest.Image;
            picDest.Image = image;
            if (previous != null && !ReferenceEquals(previous, image))
            {
                previous.Dispose();
            }
        }

        private void ResetTags()
        {
            chkInfo.Checked = false;
            chkAccess.Checked = false;
            chkClean.Checked = false;
            chkStaff.Checked = false;
            chkCrowded.Checked = false;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == CommentPlaceholder)
            {
                textBox1.Clear();
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = CommentPlaceholder;
            }
        }

        private static void ShowSqlError(Exception exception)
        {
            MessageBox.Show("Could not load destinations from SQL Server. Check the SqlServer connection string in App.config.\r\n\r\n" +
                exception.Message, "Destination database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ShowMongoError(Exception exception)
        {
            MessageBox.Show("MongoDB feedback operation failed. Confirm MongoDB is running and check its settings in App.config.\r\n\r\n" +
                exception.Message, "Feedback database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void chkAccess_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
