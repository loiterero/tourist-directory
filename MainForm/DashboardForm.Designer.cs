namespace MainForm
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlRegistration = new System.Windows.Forms.Panel();
            this.nudGuests = new System.Windows.Forms.NumericUpDown();
            this.dtpVisitDate = new System.Windows.Forms.DateTimePicker();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtVisitorName = new System.Windows.Forms.TextBox();
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.lblCatalog = new System.Windows.Forms.Label();
            this.flpCatalog = new System.Windows.Forms.FlowLayoutPanel();
            this.destinationCard1 = new MainForm.DestinationCard();
            this.destinationCard2 = new MainForm.DestinationCard();
            this.destinationCard3 = new MainForm.DestinationCard();
            this.destinationCard14 = new MainForm.DestinationCard();
            this.destinationCard13 = new MainForm.DestinationCard();
            this.destinationCard12 = new MainForm.DestinationCard();
            this.destinationCard11 = new MainForm.DestinationCard();
            this.destinationCard10 = new MainForm.DestinationCard();
            this.destinationCard9 = new MainForm.DestinationCard();
            this.destinationCard8 = new MainForm.DestinationCard();
            this.destinationCard7 = new MainForm.DestinationCard();
            this.destinationCard4 = new MainForm.DestinationCard();
            this.destinationCard5 = new MainForm.DestinationCard();
            this.destinationCard6 = new MainForm.DestinationCard();
            this.pnlRegistration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).BeginInit();
            this.flpCatalog.SuspendLayout();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtSearch.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Location = new System.Drawing.Point(16, 16);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(570, 28);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.Tag = "";
            this.txtSearch.Text = "Search destinations by name, location or category";
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1103, 753);
            this.panel1.TabIndex = 0;
            // 
            this.DGVFeedback.EnableHeadersVisualStyles = false;
            this.DGVFeedback.Location = new System.Drawing.Point(21, 35);
            this.DGVFeedback.MultiSelect = false;
            this.DGVFeedback.Name = "DGVFeedback";
            this.DGVFeedback.RowHeadersVisible = false;
            this.DGVFeedback.RowHeadersWidth = 51;
            this.DGVFeedback.RowTemplate.Height = 24;
            this.DGVFeedback.Size = new System.Drawing.Size(1030, 193);
            this.DGVFeedback.TabIndex = 1;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            // 
            // Destination
            // 
            // Rating
            // 
            this.Rating.HeaderText = "Rating";
            this.Rating.MinimumWidth = 6;
            this.Rating.Name = "Rating";
            // 
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlRegistration;
        private System.Windows.Forms.Label lblRegTitle;
        private System.Windows.Forms.TextBox txtVisitorName;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.DateTimePicker dtpVisitDate;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.Label lblCatalog;
        private System.Windows.Forms.FlowLayoutPanel flpCatalog;
        private DestinationCard destinationCard1;
        private DestinationCard destinationCard2;
        private DestinationCard destinationCard3;
        private DestinationCard destinationCard12;
        private DestinationCard destinationCard11;
        private DestinationCard destinationCard10;
        private DestinationCard destinationCard9;
        private DestinationCard destinationCard8;
        private DestinationCard destinationCard7;
        private DestinationCard destinationCard4;
        private DestinationCard destinationCard5;
        private DestinationCard destinationCard6;
        private DestinationCard destinationCard14;
        private DestinationCard destinationCard13;
        private System.Windows.Forms.Panel panel1;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(718, 505);
            this.Controls.Add(this.flpCatalog);
            this.Controls.Add(this.lblCatalog);
            this.Controls.Add(this.pnlRegistration);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Font = new System.Drawing.Font("Cambria", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(44)))), ((int)(((byte)(28)))));
            this.Location = new System.Drawing.Point(15, 155);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlDestCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDest)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.pnlTable.ResumeLayout(false);
            this.pnlTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFeedback)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlRegistration;
        private System.Windows.Forms.Label lblRegTitle;
        private System.Windows.Forms.TextBox txtVisitorName;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.DateTimePicker dtpVisitDate;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.Label lblCatalog;
        private System.Windows.Forms.FlowLayoutPanel flpCatalog;
        private DestinationCard destinationCard1;
        private DestinationCard destinationCard2;
        private DestinationCard destinationCard3;
        private DestinationCard destinationCard12;
        private DestinationCard destinationCard11;
        private DestinationCard destinationCard10;
        private DestinationCard destinationCard9;
        private DestinationCard destinationCard8;
        private DestinationCard destinationCard7;
        private DestinationCard destinationCard4;
        private DestinationCard destinationCard5;
        private DestinationCard destinationCard6;
        private DestinationCard destinationCard14;
        private DestinationCard destinationCard13;
    }
}