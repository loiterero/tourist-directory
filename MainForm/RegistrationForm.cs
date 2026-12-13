using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MainForm
{
    public sealed partial class RegistrationForm : Form
    {
        public event EventHandler BackToDashboard;

        public RegistrationForm()
        {
            InitializeComponent();
        }

        public void RefreshRegistrations()
        {
            try
            {
                DataTable registrations = SqlDatabase.GetVisitorRegistrations();
                dgvRegistrations.DataSource = registrations;
                if (dgvRegistrations.Columns.Contains("Id"))
                {
                    dgvRegistrations.Columns["Id"].HeaderText = "ID";
                    dgvRegistrations.Columns["VisitorName"].HeaderText = "Visitor";
                    dgvRegistrations.Columns["ContactNumber"].HeaderText = "Contact number";
                    dgvRegistrations.Columns["Destination"].HeaderText = "Destination";
                    dgvRegistrations.Columns["VisitDate"].HeaderText = "Visit date";
                    dgvRegistrations.Columns["VisitDate"].DefaultCellStyle.Format = "MMM d, yyyy";
                    dgvRegistrations.Columns["Guests"].HeaderText = "Guests";
                    dgvRegistrations.Columns["Status"].HeaderText = "Status";
                    dgvRegistrations.Columns["RegisteredAt"].HeaderText = "Registered";
                    dgvRegistrations.Columns["RegisteredAt"].DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
                }

                lblCount.Text = registrations.Rows.Count + (registrations.Rows.Count == 1 ? " registration" : " registrations");
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (FileNotFoundException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToDashboard?.Invoke(this, EventArgs.Empty);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshRegistrations();
        }

        private void ShowDatabaseError(Exception exception)
        {
            MessageBox.Show(this,
                "Could not load visitor registrations from SQL Server. Check the SqlServer connection string and database setup.\r\n\r\n" + exception.Message,
                "Registration database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
