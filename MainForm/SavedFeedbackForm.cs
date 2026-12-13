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
                    dgvFeedback.Columns["Id"].HeaderText = "ID";
                    dgvFeedback.Columns["Destination"].HeaderText = "Destination";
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

        private void ShowMongoError(Exception exception)
        {
            MessageBox.Show(this,
                "Could not load saved feedback from MongoDB. Confirm MongoDB is running and check its settings in App.config.\r\n\r\n" + exception.Message,
                "Feedback database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
