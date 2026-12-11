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
    public partial class DestinationCard : UserControl
    {
        public event EventHandler ViewClicked;
        public event EventHandler RegisterClicked;

        public string DestinationName
        {
            get => lblName.Text;
            set => lblName.Text = value;
        }

        public string Info
        {
            get => lblInfo.Text;
            set => lblInfo.Text = value;
        }

        public DestinationCard()
        {
            InitializeComponent();
            btnView.Click += (s, e) => ViewClicked?.Invoke(this, e);
            btnRegister.Click += (s, e) => RegisterClicked?.Invoke(this, e);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
