using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MainForm
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();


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
