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

        public Image Photo
        {
            get { return picPhoto.Image; }
            set
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                {
                    return;
                }

                Image oldImage = picPhoto.Image;
                picPhoto.Image = value;
                if (oldImage != null && !ReferenceEquals(oldImage, value))
                {
                    oldImage.Dispose();
                }
            }
        }

        public DestinationCard()
        {
            InitializeComponent();
            btnView.Click += (s, e) => ViewClicked?.Invoke(this, e);
            btnRegister.Click += (s, e) => RegisterClicked?.Invoke(this, e);
            Disposed += (s, e) =>
            {
                if (picPhoto.Image != null)
                {
                    picPhoto.Image.Dispose();
                    picPhoto.Image = null;
                }
            };
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
