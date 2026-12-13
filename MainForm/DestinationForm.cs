using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Configuration;

namespace MainForm
{
    public partial class DestinationForm : Form
    {
        private bool _loading;

        public DestinationForm()
        {
            InitializeComponent();
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            textBox1.TextChanged += textBox1_TextChanged;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            button3.Click += button3_Click;
            button2.Click += button2_Click;
            button1.Click += button1_Click;
            button4.Click += button4_Click;
            RefreshDestinations();
        }

        private void RefreshDestinations()
        {
            try
            {
                _loading = true;
                DataTable destinations = SqlDatabase.GetAllDestinations();
                label11.Text = destinations.Rows.Count.ToString();
                label12.Text = "Total Destinations";
                label9.Text = destinations.AsEnumerable()
                    .Select(row => row.Field<string>("Location"))
                    .Where(location => !string.IsNullOrWhiteSpace(location))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count().ToString();
                label10.Text = "Locations";
                label13.Text = destinations.AsEnumerable()
                    .Select(row => row.Field<string>("Category"))
                    .Where(category => !string.IsNullOrWhiteSpace(category))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count().ToString();
                label14.Text = "Categories";

                string selectedCategory = comboBox2.SelectedItem as string;
                comboBox2.Items.Clear();
                comboBox2.Items.Add("All categories");
                foreach (string category in destinations.AsEnumerable()
                    .Select(row => row.Field<string>("Category"))
                    .Where(category => !string.IsNullOrWhiteSpace(category))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(category => category))
                {
                    comboBox2.Items.Add(category);
                }

                comboBox2.SelectedItem = !string.IsNullOrEmpty(selectedCategory) && comboBox2.Items.Contains(selectedCategory)
                    ? selectedCategory
                    : "All categories";
                _loading = false;
                ApplyFilter();
            }
            catch (SqlException ex)
            {
                _loading = false;
                ShowDatabaseError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                _loading = false;
                ShowDatabaseError(ex);
            }
            catch (FileNotFoundException ex)
            {
                _loading = false;
                ShowDatabaseError(ex);
            }
        }

        private void ApplyFilter()
        {
            if (_loading)
            {
                return;
            }

            try
            {
                string category = comboBox2.SelectedItem as string;
                if (category == "All categories")
                {
                    category = string.Empty;
                }

                dataGridView1.DataSource = SqlDatabase.GetDestinations(textBox1.Text, category);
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

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dataGridView1.Columns.Contains("Id"))
            {
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Name"].HeaderText = "Destination";
                dataGridView1.Columns["Location"].HeaderText = "Location";
                dataGridView1.Columns["Category"].HeaderText = "Category";
                dataGridView1.Columns["Description"].HeaderText = "Description";
                dataGridView1.Columns["ImageFileName"].HeaderText = "Image file";
                dataGridView1.Columns["CreatedAt"].HeaderText = "Added";
                dataGridView1.Columns["CreatedAt"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var editor = new DestinationEditorForm("Add destination", string.Empty, string.Empty, string.Empty, string.Empty))
            {
                if (editor.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    SqlDatabase.AddDestination(editor.DestinationName, editor.Location, editor.Category, editor.Description);
                    RefreshDestinations();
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
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedDestination();
            if (row == null)
            {
                MessageBox.Show(this, "Select a destination to update.", "No destination selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var editor = new DestinationEditorForm("Edit destination",
                Convert.ToString(row.Cells["Name"].Value),
                Convert.ToString(row.Cells["Location"].Value),
                Convert.ToString(row.Cells["Category"].Value),
                Convert.ToString(row.Cells["Description"].Value)))
            {
                if (editor.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    SqlDatabase.UpdateDestination(id, editor.DestinationName, editor.Location, editor.Category, editor.Description);
                    RefreshDestinations();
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
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedDestination();
            if (row == null)
            {
                MessageBox.Show(this, "Select a destination to delete.", "No destination selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Convert.ToString(row.Cells["Name"].Value);
            if (MessageBox.Show(this, "Delete '" + name + "'?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SqlDatabase.DeleteDestination(Convert.ToInt32(row.Cells["Id"].Value));
                RefreshDestinations();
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

        private DataGridViewRow GetSelectedDestination()
        {
            return dataGridView1.SelectedRows.Count == 0 ? null : dataGridView1.SelectedRows[0];
        }

        private static void ShowDatabaseError(Exception exception)
        {
            MessageBox.Show("SQL Server operation failed. Confirm SQL Server is running and the SqlServer connection string in App.config is correct.\r\n\r\n" +
                exception.Message, "Destination database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RefreshDestinations();
        }

        private void tlpToolbar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
