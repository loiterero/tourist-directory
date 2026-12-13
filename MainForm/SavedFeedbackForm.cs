using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows.Forms;
using MongoDB.Driver;

namespace MainForm
{
    public sealed partial class SavedFeedbackForm : Form
    {
        public event EventHandler BackToFeedback;

        public SavedFeedbackForm()
        {
            InitializeComponent();
        }

        public void RefreshFeedback()
        {
            try
            {
                double averageRating;
                int count;
                DataTable feedback = new MongoFeedbackRepository().GetAll(out averageRating, out count);
                dgvFeedback.DataSource = feedback;

                if (dgvFeedback.Columns.Contains("Id"))
                {
                    dgvFeedback.Columns["Id"].Visible = false;
                    dgvFeedback.Columns["DisplayId"].HeaderText = "ID";
                    dgvFeedback.Columns["Destination"].HeaderText = "Destination";
                    dgvFeedback.Columns["VisitorName"].HeaderText = "Visitor";
                    dgvFeedback.Columns["ContactNumber"].HeaderText = "Contact number";
                    dgvFeedback.Columns["Rating"].HeaderText = "Rating";
                    dgvFeedback.Columns["Tags"].HeaderText = "Highlights";
                    dgvFeedback.Columns["Comment"].HeaderText = "Comment";
                    dgvFeedback.Columns["Submitted"].HeaderText = "Submitted";
                    dgvFeedback.Columns["Submitted"].DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
                }

                lblFeedbackCount.Text = count + (count == 1 ? " saved review" : " saved reviews") +
                    "  |  Average rating " + averageRating.ToString("0.0") + " / 5";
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToFeedback?.Invoke(this, EventArgs.Empty);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshFeedback();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Select a feedback row to edit.", "No feedback selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvFeedback.SelectedRows[0];
            using (var editor = new FeedbackEditorForm(
                Convert.ToString(row.Cells["Destination"].Value),
                Convert.ToString(row.Cells["VisitorName"].Value),
                Convert.ToString(row.Cells["ContactNumber"].Value),
                Convert.ToInt32(row.Cells["Rating"].Value),
                Convert.ToString(row.Cells["Tags"].Value),
                Convert.ToString(row.Cells["Comment"].Value)))
            {
                if (editor.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    new MongoFeedbackRepository().Update(Convert.ToString(row.Cells["Id"].Value),
                        editor.Destination, editor.VisitorName, editor.ContactNumber,
                        editor.Rating, editor.Tags, editor.Comment);
                    RefreshFeedback();
                }
                catch (MongoException ex)
                {
                    ShowMongoError(ex);
                }
                catch (ConfigurationErrorsException ex)
                {
                    ShowMongoError(ex);
                }
                catch (ArgumentException ex)
                {
                    ShowMongoError(ex);
                }
                catch (InvalidOperationException ex)
                {
                    ShowMongoError(ex);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Select a feedback row to delete.", "No feedback selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvFeedback.SelectedRows[0];
            if (MessageBox.Show(this, "Delete the selected feedback for " + Convert.ToString(row.Cells["Destination"].Value) + "?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new MongoFeedbackRepository().Delete(Convert.ToString(row.Cells["Id"].Value));
                RefreshFeedback();
            }
            catch (MongoException ex)
            {
                ShowMongoError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowMongoError(ex);
            }
            catch (ArgumentException ex)
            {
                ShowMongoError(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowMongoError(ex);
            }
        }

        private void ShowMongoError(Exception exception)
        {
            MessageBox.Show(this,
                "Could not load saved feedback from MongoDB. Confirm MongoDB is running and check its settings in App.config.\r\n\r\n" + exception.Message,
                "Feedback database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
