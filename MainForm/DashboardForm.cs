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
            ConfigureResponsiveLayout();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            pnlDestinationDetails.Visible = false;
            tlpCatalogArea.ColumnStyles[0].Width = 0F;
            flpCatalog.SizeChanged += flpCatalog_SizeChanged;
            foreach (DestinationCard card in flpCatalog.Controls.OfType<DestinationCard>())
            {
                card.Visible = false;
                card.DestinationName = string.Empty;
                card.Info = string.Empty;
                card.Photo = null;
                card.ViewClicked += DestinationCard_ViewClicked;
                card.RegisterClicked += DestinationCard_RegisterClicked;
            }
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnSearch.Click += btnSearch_Click;
            LoadCatalog();
        }

        private void ConfigureResponsiveLayout()
        {
            tlpDashboard.Dock = DockStyle.Fill;
            tlpDashboard.Margin = new Padding(0);
            tlpDashboard.Padding = new Padding(8);
            tlpDashboard.ColumnCount = 1;
            tlpDashboard.ColumnStyles.Clear();
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDashboard.RowCount = 4;
            tlpDashboard.RowStyles.Clear();
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboard.SetRow(tlpSearch, 0);
            tlpDashboard.SetRow(pnlRegistration, 1);
            tlpDashboard.SetRow(lblCatalog, 2);
            tlpDashboard.SetRow(tlpCatalogArea, 3);

            tlpSearch.Dock = DockStyle.Fill;
            tlpSearch.Margin = new Padding(0);
            tlpSearch.ColumnCount = 3;
            tlpSearch.ColumnStyles.Clear();
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156F));
            tlpSearch.RowCount = 1;
            tlpSearch.RowStyles.Clear();
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearch.SetColumn(txtSearch, 0);
            tlpSearch.SetColumn(btnSearch, 1);
            tlpSearch.SetColumn(btnRegistered, 2);

            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Margin = new Padding(4, 4, 8, 4);
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 4, 8, 4);
            btnSearch.Text = "Search";
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.BackColor = Color.FromArgb(139, 94, 60);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnRegistered.Dock = DockStyle.Fill;
            btnRegistered.Margin = new Padding(0, 4, 4, 4);
            btnRegistered.Text = "Registered visitors";

            pnlRegistration.Dock = DockStyle.Fill;
            pnlRegistration.Padding = new Padding(10, 6, 10, 8);
            tlpRegistrationFields.Dock = DockStyle.Fill;
            tlpRegistrationFields.Margin = new Padding(0);
            tlpRegistrationFields.Padding = new Padding(0);
            tlpRegistrationFields.ColumnCount = 4;
            tlpRegistrationFields.ColumnStyles.Clear();
            for (int column = 0; column < 4; column++)
            {
                tlpRegistrationFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            tlpRegistrationFields.RowCount = 2;
            tlpRegistrationFields.RowStyles.Clear();
            tlpRegistrationFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpRegistrationFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRegistrationFields.SetColumnSpan(lblRegTitle, 4);
            lblRegTitle.Dock = DockStyle.Fill;
            lblRegTitle.Margin = new Padding(2, 0, 2, 2);

            Control[] registrationInputs = { txtVisitorName, txtContact, dtpVisitDate, numGuests };
            foreach (Control input in registrationInputs)
            {
                input.Dock = DockStyle.Fill;
                input.Margin = new Padding(4, 3, 4, 3);
                input.Height = 32;
            }
            numGuests.MinimumSize = new Size(0, 32);
            lblCatalog.Dock = DockStyle.Fill;

            tlpCatalogArea.Dock = DockStyle.Fill;
            tlpCatalogArea.Margin = new Padding(0);
            tlpCatalogArea.ColumnCount = 2;
            tlpCatalogArea.ColumnStyles.Clear();
            tlpCatalogArea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, pnlDestinationDetails.Visible ? 260F : 0F));
            tlpCatalogArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatalogArea.RowCount = 1;
            tlpCatalogArea.RowStyles.Clear();
            tlpCatalogArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCatalogArea.SetColumn(pnlDestinationDetails, 0);
            tlpCatalogArea.SetColumn(flpCatalog, 1);

            pnlDestinationDetails.Dock = DockStyle.Fill;
            tlpDetails.Dock = DockStyle.Fill;
            flpCatalog.Dock = DockStyle.Fill;
            flpCatalog.Margin = new Padding(0);
            flpCatalog.Padding = new Padding(0);
            flpCatalog.FlowDirection = FlowDirection.LeftToRight;
            flpCatalog.WrapContents = true;
            flpCatalog.AutoScroll = true;

            pnlDestinationDetails.Dock = DockStyle.Fill;
            pnlDestinationDetails.Padding = new Padding(14);
            tlpDetails.Dock = DockStyle.Fill;
            tlpDetails.ColumnCount = 1;
            tlpDetails.ColumnStyles.Clear();
            tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetails.RowCount = 5;
            tlpDetails.RowStyles.Clear();
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            tlpDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            lblDetailsName.Dock = DockStyle.Fill;
            lblDetailsName.AutoEllipsis = true;
            lblDetailsName.Font = new Font("Cambria", 18F, FontStyle.Bold);
            lblDetailsName.TextAlign = ContentAlignment.MiddleLeft;
            lblDetailsLocation.Dock = DockStyle.Fill;
            lblDetailsLocation.AutoSize = false;
            lblDetailsLocation.Font = new Font("Cambria", 12F, FontStyle.Bold);
            lblDetailsLocation.TextAlign = ContentAlignment.MiddleLeft;
            lblDetailsDescription.Dock = DockStyle.Fill;
            lblDetailsDescription.AutoSize = false;
            lblDetailsDescription.AutoEllipsis = false;
            lblDetailsDescription.Font = new Font("Cambria", 12F, FontStyle.Regular);
            lblDetailsDescription.Padding = new Padding(0, 8, 0, 8);
            lblDetailsDescription.TextAlign = ContentAlignment.TopLeft;
            lblDetailsTrivia.Dock = DockStyle.Fill;
            lblDetailsTrivia.AutoSize = false;
            lblDetailsTrivia.Font = new Font("Cambria", 12F, FontStyle.Regular);
            lblDetailsTrivia.Padding = new Padding(0, 8, 0, 8);
            lblDetailsTrivia.TextAlign = ContentAlignment.TopLeft;
            btnCloseDetails.Dock = DockStyle.Fill;

            foreach (DestinationCard card in flpCatalog.Controls.OfType<DestinationCard>())
            {
                card.Margin = new Padding(10);
                card.MinimumSize = new Size(267, 271);
                card.Size = new Size(280, 300);
            }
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
            IEnumerable<DataRow> rows = _catalog.AsEnumerable()
                .Where(row => !string.IsNullOrWhiteSpace(Convert.ToString(row["Name"])) &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(row["Location"])) &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(row["Category"])));
            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows.Where(row =>
                    Contains(row, "Name", search) ||
                    Contains(row, "Location", search) ||
                    Contains(row, "Category", search) ||
                    Contains(row, "Description", search));
            }

            DestinationCard[] cards = flpCatalog.Controls.OfType<DestinationCard>().ToArray();
            DataRow[] matchingRows = rows
                .OrderByDescending(row => row.Field<int>("Id"))
                .ToArray();

            foreach (DestinationCard card in cards)
            {
                card.Visible = false;
                card.Tag = null;
                card.DestinationName = string.Empty;
                card.Info = string.Empty;
                card.Photo = null;
            }

            int visibleCount = Math.Min(cards.Length, matchingRows.Length);
            for (int index = 0; index < visibleCount; index++)
            {
                DestinationCard card = cards[index];
                DataRow row = matchingRows[index];
                card.DestinationName = Convert.ToString(row["Name"]);
                card.Info = Convert.ToString(row["Location"]) + " - " + Convert.ToString(row["Category"]);
                card.Tag = row;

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

                card.Visible = true;
            }

            lblCatalog.Text = matchingRows.Length > cards.Length
                ? "Showing " + cards.Length + " of " + matchingRows.Length + " destinations. Add empty DestinationCard controls in the Dashboard Designer to show more."
                : matchingRows.Length == 0
                    ? "No destinations yet. Add one in the Destinations screen."
                    : "Destination catalogue";
            ResizeCatalogCards();
        }

        private void DestinationCard_ViewClicked(object sender, EventArgs e)
        {
            DestinationCard card = sender as DestinationCard;
            DataRow row = card == null ? null : card.Tag as DataRow;
            if (row == null)
            {
                return;
            }

            string destinationName = Convert.ToString(row["Name"]);
            lblDetailsName.Text = destinationName;
            lblDetailsLocation.Text = Convert.ToString(row["Location"]) + "\r\n" + Convert.ToString(row["Category"]);
            lblDetailsDescription.Text = Convert.ToString(row["Description"]);
            lblDetailsTrivia.Text = "Did you know?\r\n" + GetDestinationTrivia(destinationName);
            pnlDestinationDetails.Visible = true;
            tlpCatalogArea.ColumnStyles[0].Width = 260F;
            tlpCatalogArea.PerformLayout();
            pnlDestinationDetails.BringToFront();
            ResizeCatalogCards();
        }

        private static string GetDestinationTrivia(string destinationName)
        {
            switch (destinationName)
            {
                case "Barasoain Church":
                    return "The First Philippine Congress met here in 1898, and the Malolos Constitution was drafted in this historic church.";
                case "Bonifacio Shrine":
                    return "Andres Bonifacio founded the Katipunan in 1892, the revolutionary society that sought Philippine independence from Spain.";
                case "Fort San Pedro":
                    return "This triangular fort traces its origins to the Spanish settlement established by Miguel Lopez de Legazpi in Cebu in 1565.";
                case "Fort Santiago":
                    return "Jose Rizal was imprisoned here before his execution in 1896; the site now forms part of Intramuros's historic district.";
                case "Leyte Landing Memorial":
                    return "General Douglas MacArthur returned to the Philippines at Leyte on October 20, 1944.";
                case "Mt. Samat Shrine":
                    return "The Dambana ng Kagitingan, or Shrine of Valor, commemorates the defenders of Bataan during World War II.";
                case "Paoay Church":
                    return "Paoay Church is part of the UNESCO-listed Baroque Churches of the Philippines World Heritage property.";
                case "Rizal Park":
                    return "Jose Rizal was executed at Bagumbayan, now part of Rizal Park, on December 30, 1896.";
                case "San Agustin Church":
                    return "The stone church was completed in 1607 and is part of the UNESCO-listed Baroque Churches of the Philippines.";
                case "Vigan Historic City":
                    return "Historic City of Vigan was inscribed on the UNESCO World Heritage List in 1999.";
                default:
                    return "Ask local guides about the history and traditions connected with this destination.";
            }
        }

        private void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlDestinationDetails.Visible = false;
            tlpCatalogArea.ColumnStyles[0].Width = 0F;
            ResizeCatalogCards();
        }

        private void DestinationCard_RegisterClicked(object sender, EventArgs e)
        {
            DestinationCard card = sender as DestinationCard;
            DataRow row = card == null ? null : card.Tag as DataRow;
            if (row == null)
            {
                return;
            }

            RegisterVisitor(Convert.ToInt32(row["Id"]), Convert.ToString(row["Name"]));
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
            if (availableWidth <= 0)
            {
                return;
            }

            int cardMargin = firstCard.Margin.Horizontal;
            int minimumCardWidth = firstCard.MinimumSize.Width;
            int columns = Math.Min(4, Math.Max(1, availableWidth / (minimumCardWidth + cardMargin)));
            int cardWidth = Math.Max(minimumCardWidth, (availableWidth - columns * cardMargin) / columns);
            int cardHeight = Math.Max(300, firstCard.MinimumSize.Height);

            foreach (DestinationCard card in flpCatalog.Controls.OfType<DestinationCard>())
            {
                card.Size = new Size(cardWidth, cardHeight);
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
                txtContact.Focus();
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

        private void txtVisitorName_KeyPress(object sender, KeyPressEventArgs e)
        {
            VisitorInputValidation.RestrictNameKeyPress(e);
        }

        private void txtContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            VisitorInputValidation.RestrictContactKeyPress(e);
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

        private void destinationCard1_Load(object sender, EventArgs e)
        {

        }
    }
}
