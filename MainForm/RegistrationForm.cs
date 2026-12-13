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
                registrations.Columns.Add("DisplayId", typeof(int));
                for (int index = 0; index < registrations.Rows.Count; index++)
                {
                    registrations.Rows[index]["DisplayId"] = index + 1;
                }
                dgvRegistrations.DataSource = registrations;
                if (dgvRegistrations.Columns.Contains("Id"))
                {
                    dgvRegistrations.Columns["Id"].Visible = false;
                    dgvRegistrations.Columns["DisplayId"].HeaderText = "ID";
                    dgvRegistrations.Columns["DisplayId"].DisplayIndex = 0;
                    dgvRegistrations.Columns["DestinationId"].Visible = false;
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Select a registration to update.", "No registration selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvRegistrations.SelectedRows[0];
            try
            {
                DataTable destinations = SqlDatabase.GetAllDestinations();
                using (var editor = new RegistrationEditorForm(destinations,
                    Convert.ToInt32(row.Cells["DestinationId"].Value),
                    Convert.ToString(row.Cells["VisitorName"].Value),
                    Convert.ToString(row.Cells["ContactNumber"].Value),
                    Convert.ToDateTime(row.Cells["VisitDate"].Value),
                    Convert.ToInt32(row.Cells["Guests"].Value),
                    Convert.ToString(row.Cells["Status"].Value)))
                {
                    if (editor.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    SqlDatabase.UpdateVisitorRegistration(Convert.ToInt32(row.Cells["Id"].Value),
                        editor.DestinationId, editor.VisitorName, editor.ContactNumber,
                        editor.VisitDate, editor.Guests, editor.Status);
                    RefreshRegistrations();
                }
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
            catch (InvalidOperationException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Select a registration to delete.", "No registration selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvRegistrations.SelectedRows[0];
            string visitor = Convert.ToString(row.Cells["VisitorName"].Value);
            string destination = Convert.ToString(row.Cells["Destination"].Value);
            if (MessageBox.Show(this, "Delete " + visitor + "'s registration for " + destination + "?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SqlDatabase.DeleteVisitorRegistration(Convert.ToInt32(row.Cells["Id"].Value));
                RefreshRegistrations();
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
            catch (InvalidOperationException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void ShowDatabaseError(Exception exception)
        {
            MessageBox.Show(this,
                "Could not load visitor registrations from SQL Server. Check the SqlServer connection string and database setup.\r\n\r\n" + exception.Message,
                "Registration database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
