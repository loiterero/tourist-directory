using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainForm
{
    public partial class Form1 : Form
    {
        private readonly DashboardForm _dashboard = new DashboardForm();
        private readonly DestinationForm _destinations = new DestinationForm();
        private readonly FeedbackForm _feedback = new FeedbackForm();
        public Form1()
        {
            InitializeComponent();

            foreach (Form screen in new Form[] { _dashboard, _destinations, _feedback })
            {
                screen.TopLevel = false;                         // lets a form live inside a panel
                screen.FormBorderStyle = FormBorderStyle.None;   // removes its title bar
                screen.Dock = DockStyle.Fill;                    // fills the whole panel
                screen.Visible = false;
                pnlContent.Controls.Add(screen);
            }

            ShowScreen(_dashboard, btnDashboard);
        }

        private void ShowScreen(Form screen, Button activeButton)
        {
            foreach (Form f in new Form[] { _dashboard, _destinations, _feedback })
                f.Visible = (f == screen);

            foreach (Button b in new Button[] { btnDashboard, btnDestinations, btnFeedback })
            {
                bool active = (b == activeButton);
                b.BackColor = active ? Color.FromArgb(139, 94, 60) : Color.FromArgb(228, 213, 188);
                b.ForeColor = active ? Color.White : Color.FromArgb(59, 47, 37);
            }
            screen.Show();
            screen.BringToFront();
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowScreen(_dashboard, btnDashboard);
        }

        private void btnDestinations_Click(object sender, EventArgs e)
        {
            ShowScreen(_destinations, btnDestinations);
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            ShowScreen(_feedback, btnFeedback);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Close the application?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
