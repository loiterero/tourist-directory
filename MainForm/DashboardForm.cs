using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MainForm
{
    public partial class DashboardForm : Form
    {
        private const string SearchPlaceholder = "Search destinations by name, location or category";
        private const string VisitorNamePlaceholder = "Visitor name";
        private const string ContactPlaceholder = "Contact number";
        private DataTable _catalog = new DataTable();

        public event EventHandler RegistrationsRequested;

        public DashboardForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            flpCatalog.Controls.Clear();
            flpCatalog.SizeChanged += flpCatalog_SizeChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnSearch.Click += btnSearch_Click;
            LoadCatalog();
        }

        public void RefreshCatalog()
        {
            LoadCatalog();
        }

        private void LoadCatalog()
        {
            try
            {
                _catalog = SqlDatabase.GetAllDestinations();
                DisplayCatalog();
            }
            catch (SqlException ex)
            {
                ShowCatalogError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowCatalogError(ex);
            }
            catch (FileNotFoundException ex)
            {
                ShowCatalogError(ex);
            }
        }

        private void DisplayCatalog()
        {
            string search = txtSearch.Text == SearchPlaceholder ? string.Empty : txtSearch.Text.Trim();
            IEnumerable<DataRow> rows = _catalog.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows.Where(row =>
                    Contains(row, "Name", search) ||
                    Contains(row, "Location", search) ||
                    Contains(row, "Category", search) ||
                    Contains(row, "Description", search));
            }

            foreach (Control oldCard in flpCatalog.Controls.Cast<Control>().ToArray())
            {
                flpCatalog.Controls.Remove(oldCard);
                oldCard.Dispose();
            }

            foreach (DataRow row in rows)
            {
                var card = new DestinationCard
                {
                    DestinationName = Convert.ToString(row["Name"]),
                    Info = Convert.ToString(row["Location"]) + " - " + Convert.ToString(row["Category"]),
                    Margin = new Padding(8)
                };

                string imagePath = ResolveDestinationPhoto(row);
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    using (Image image = Image.FromFile(imagePath))
                    {
                        card.Photo = new Bitmap(image);
                    }
                }
                else if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    ShowMissingImage(imagePath);
                }

                int destinationId = Convert.ToInt32(row["Id"]);
                string destinationName = Convert.ToString(row["Name"]);
                string description = Convert.ToString(row["Description"]);
                card.ViewClicked += (sender, args) => MessageBox.Show(this,
                    description, destinationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                card.RegisterClicked += (sender, args) => RegisterVisitor(destinationId, destinationName);
                flpCatalog.Controls.Add(card);
            }

            ResizeCatalogCards();
        }

        private void flpCatalog_SizeChanged(object sender, EventArgs e)
        {
            ResizeCatalogCards();
        }

        private void ResizeCatalogCards()
        {
            if (flpCatalog.Controls.Count == 0)
            {
                return;
            }

            DestinationCard firstCard = flpCatalog.Controls[0] as DestinationCard;
            if (firstCard == null)
            {
                return;
            }

            int availableWidth = flpCatalog.ClientSize.Width;
            int cardMargin = firstCard.Margin.Horizontal;
            int minimumCardWidth = firstCard.MinimumSize.Width;
            int columns = Math.Max(1, availableWidth / (minimumCardWidth + cardMargin));
            int cardWidth = Math.Max(minimumCardWidth, (availableWidth - columns * cardMargin) / columns);

            foreach (DestinationCard card in flpCatalog.Controls.OfType<DestinationCard>())
            {
                card.Width = cardWidth;
            }
        }

        private static bool Contains(DataRow row, string column, string search)
        {
            return !row.IsNull(column) && Convert.ToString(row[column]).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void ShowCatalogError(Exception exception)
        {
            MessageBox.Show("Could not load destinations from SQL Server. Check the SqlServer connection string and ensure the setup script and SQL Server are available.\r\n\r\n" +
                exception.Message, "Destination catalogue", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static string ResolveDestinationPhoto(DataRow row)
        {
            string imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            string imageFileName = Convert.ToString(row["ImageFileName"]);
            if (!string.IsNullOrWhiteSpace(imageFileName))
            {
                return Path.Combine(imageDirectory, imageFileName);
            }

            if (!Directory.Exists(imageDirectory))
            {
                return null;
            }

            string destinationName = Convert.ToString(row["Name"]);
            string matchingImage = Directory.GetFiles(imageDirectory)
                .FirstOrDefault(path =>
                {
                    string fileName = Path.GetFileNameWithoutExtension(path);
                    return string.Equals(fileName, destinationName, StringComparison.OrdinalIgnoreCase) ||
                        fileName.StartsWith(destinationName + " (", StringComparison.OrdinalIgnoreCase);
                });
            return matchingImage;
        }

        private void ShowMissingImage(string imagePath)
        {
            MessageBox.Show(this, "The destination photo could not be found at:\r\n" + imagePath +
                "\r\n\r\nEnsure the image exists in the project's Images folder and is copied to the output directory.",
                "Destination photo missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                DisplayCatalog();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DisplayCatalog();
        }

        private void btnRegistered_Click(object sender, EventArgs e)
        {
            RegistrationsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void RegisterVisitor(int destinationId, string destinationName)
        {
            string visitorName = txtVisitorName.Text.Trim();
            string contactNumber = txtContact.Text.Trim();
            if (string.IsNullOrWhiteSpace(visitorName) || visitorName == VisitorNamePlaceholder)
            {
                MessageBox.Show(this, "Enter the visitor's name before registering.", "Visitor name required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVisitorName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(contactNumber) || contactNumber == ContactPlaceholder)
            {
                MessageBox.Show(this, "Enter a contact number before registering.", "Contact number required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return;
            }

            if (visitorName.Length > 150 || contactNumber.Length > 50)
            {
                MessageBox.Show(this, "The visitor name must be 150 characters or less and the contact number 50 characters or less.",
                    "Registration details too long", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpVisitDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show(this, "Choose today or a future date for the visit.", "Invalid visit date",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlDatabase.RegisterVisitor(destinationId, visitorName, contactNumber, dtpVisitDate.Value.Date, Decimal.ToInt32(numGuests.Value));
                MessageBox.Show(this, visitorName + " is registered to visit " + destinationName + ".", "Registration complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtVisitorName.Clear();
                txtContact.Clear();
                numGuests.Value = 1;
                dtpVisitDate.Value = DateTime.Today;
            }
            catch (SqlException ex)
            {
                ShowCatalogError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowCatalogError(ex);
            }
            catch (FileNotFoundException ex)
            {
                ShowCatalogError(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowCatalogError(ex);
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search destinations by name, location or category")
            {
                txtSearch.Text = "";
                
            }
        }
        private void RoundCorners(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }
        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search destinations by name, location or category";
                
            }
        }

        private void txtVisitorName_Enter(object sender, EventArgs e)
        {
            if (txtVisitorName.Text == "Visitor name")
            {
                txtVisitorName.Text = "";

            }
        }

        private void txtVisitorName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVisitorName.Text))
            {
                txtVisitorName.Text = "Visitor name";
            }
        }

        private void txtContact_Enter(object sender, EventArgs e)
        {
            if (txtContact.Text == "Contact number")
            {
                txtContact.Text = "";

            }
        }

        private void txtContact_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                txtContact.Text = "Contact number";
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkClean_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtContact_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
