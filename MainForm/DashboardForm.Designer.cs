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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            this.tlpDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tlpSearch = new System.Windows.Forms.TableLayoutPanel();
            this.tlpRegistrationFields = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRegistered = new System.Windows.Forms.Button();
            this.pnlRegistration = new System.Windows.Forms.Panel();
            this.numGuests = new System.Windows.Forms.NumericUpDown();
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
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).BeginInit();
            this.flpCatalog.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Tag = "";
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(94)))), ((int)(((byte)(60)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnRegistered
            // 
            resources.ApplyResources(this.btnRegistered, "btnRegistered");
            this.btnRegistered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(94)))), ((int)(((byte)(60)))));
            this.btnRegistered.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistered.FlatAppearance.BorderSize = 0;
            this.btnRegistered.ForeColor = System.Drawing.Color.White;
            this.btnRegistered.Name = "btnRegistered";
            this.btnRegistered.UseVisualStyleBackColor = false;
            this.btnRegistered.Click += new System.EventHandler(this.btnRegistered_Click);
            // 
            // pnlRegistration
            // 
            resources.ApplyResources(this.pnlRegistration, "pnlRegistration");
            this.pnlRegistration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlRegistration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRegistration.Controls.Clear();
            this.pnlRegistration.Name = "pnlRegistration";
            this.pnlRegistration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRegistration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlRegistration.Padding = new System.Windows.Forms.Padding(8);
            // 
            // numGuests
            // 
            resources.ApplyResources(this.numGuests, "numGuests");
            this.numGuests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.numGuests.ForeColor = System.Drawing.Color.Gray;
            this.numGuests.Name = "numGuests";
            this.numGuests.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dtpVisitDate
            // 
            resources.ApplyResources(this.dtpVisitDate, "dtpVisitDate");
            this.dtpVisitDate.CalendarForeColor = System.Drawing.Color.Gray;
            this.dtpVisitDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.dtpVisitDate.CalendarTitleForeColor = System.Drawing.Color.Gray;
            this.dtpVisitDate.Cursor = System.Windows.Forms.Cursors.Default;
            this.dtpVisitDate.Name = "dtpVisitDate";
            // 
            // txtContact
            // 
            resources.ApplyResources(this.txtContact, "txtContact");
            this.txtContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtContact.ForeColor = System.Drawing.Color.Gray;
            this.txtContact.Name = "txtContact";
            this.txtContact.TextChanged += new System.EventHandler(this.txtContact_TextChanged);
            this.txtContact.Enter += new System.EventHandler(this.txtContact_Enter);
            this.txtContact.Leave += new System.EventHandler(this.txtContact_Leave);
            // 
            // txtVisitorName
            // 
            resources.ApplyResources(this.txtVisitorName, "txtVisitorName");
            this.txtVisitorName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtVisitorName.ForeColor = System.Drawing.Color.Gray;
            this.txtVisitorName.Name = "txtVisitorName";
            this.txtVisitorName.Enter += new System.EventHandler(this.txtVisitorName_Enter);
            this.txtVisitorName.Leave += new System.EventHandler(this.txtVisitorName_Leave);
            // 
            // lblRegTitle
            // 
            resources.ApplyResources(this.lblRegTitle, "lblRegTitle");
            this.lblRegTitle.Name = "lblRegTitle";
            this.lblRegTitle.Tag = "";
            // 
            // lblCatalog
            // 
            resources.ApplyResources(this.lblCatalog, "lblCatalog");
            this.lblCatalog.Name = "lblCatalog";
            // 
            // flpCatalog
            // 
            resources.ApplyResources(this.flpCatalog, "flpCatalog");
            this.flpCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.flpCatalog.Controls.Add(this.destinationCard1);
            this.flpCatalog.Controls.Add(this.destinationCard2);
            this.flpCatalog.Controls.Add(this.destinationCard3);
            this.flpCatalog.Controls.Add(this.destinationCard14);
            this.flpCatalog.Controls.Add(this.destinationCard13);
            this.flpCatalog.Controls.Add(this.destinationCard12);
            this.flpCatalog.Controls.Add(this.destinationCard11);
            this.flpCatalog.Controls.Add(this.destinationCard10);
            this.flpCatalog.Controls.Add(this.destinationCard9);
            this.flpCatalog.Controls.Add(this.destinationCard8);
            this.flpCatalog.Controls.Add(this.destinationCard7);
            this.flpCatalog.Controls.Add(this.destinationCard4);
            this.flpCatalog.Controls.Add(this.destinationCard5);
            this.flpCatalog.Controls.Add(this.destinationCard6);
            this.flpCatalog.Name = "flpCatalog";
            this.flpCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCatalog.Margin = new System.Windows.Forms.Padding(0);
            this.flpCatalog.AutoScroll = true;
            this.flpCatalog.WrapContents = true;
            // 
            // destinationCard1
            // 
            resources.ApplyResources(this.destinationCard1, "destinationCard1");
            this.destinationCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard1.DestinationName = "Destination";
            this.destinationCard1.Info = "Location - Category";
            this.destinationCard1.Name = "destinationCard1";
            this.destinationCard1.Photo = null;
            // 
            // destinationCard2
            // 
            resources.ApplyResources(this.destinationCard2, "destinationCard2");
            this.destinationCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard2.DestinationName = "Destination";
            this.destinationCard2.Info = "Location - Category";
            this.destinationCard2.Name = "destinationCard2";
            this.destinationCard2.Photo = null;
            // 
            // destinationCard3
            // 
            resources.ApplyResources(this.destinationCard3, "destinationCard3");
            this.destinationCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard3.DestinationName = "Destination";
            this.destinationCard3.Info = "Location - Category";
            this.destinationCard3.Name = "destinationCard3";
            this.destinationCard3.Photo = null;
            // 
            // destinationCard14
            // 
            resources.ApplyResources(this.destinationCard14, "destinationCard14");
            this.destinationCard14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard14.DestinationName = "Destination";
            this.destinationCard14.Info = "Location - Category";
            this.destinationCard14.Name = "destinationCard14";
            this.destinationCard14.Photo = null;
            // 
            // destinationCard13
            // 
            resources.ApplyResources(this.destinationCard13, "destinationCard13");
            this.destinationCard13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard13.DestinationName = "Destination";
            this.destinationCard13.Info = "Location - Category";
            this.destinationCard13.Name = "destinationCard13";
            this.destinationCard13.Photo = null;
            // 
            // destinationCard12
            // 
            resources.ApplyResources(this.destinationCard12, "destinationCard12");
            this.destinationCard12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard12.DestinationName = "Destination";
            this.destinationCard12.Info = "Location - Category";
            this.destinationCard12.Name = "destinationCard12";
            this.destinationCard12.Photo = null;
            // 
            // destinationCard11
            // 
            resources.ApplyResources(this.destinationCard11, "destinationCard11");
            this.destinationCard11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard11.DestinationName = "Destination";
            this.destinationCard11.Info = "Location - Category";
            this.destinationCard11.Name = "destinationCard11";
            this.destinationCard11.Photo = null;
            // 
            // destinationCard10
            // 
            resources.ApplyResources(this.destinationCard10, "destinationCard10");
            this.destinationCard10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard10.DestinationName = "Destination";
            this.destinationCard10.Info = "Location - Category";
            this.destinationCard10.Name = "destinationCard10";
            this.destinationCard10.Photo = null;
            // 
            // destinationCard9
            // 
            resources.ApplyResources(this.destinationCard9, "destinationCard9");
            this.destinationCard9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard9.DestinationName = "Destination";
            this.destinationCard9.Info = "Location - Category";
            this.destinationCard9.Name = "destinationCard9";
            this.destinationCard9.Photo = null;
            // 
            // destinationCard8
            // 
            resources.ApplyResources(this.destinationCard8, "destinationCard8");
            this.destinationCard8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard8.DestinationName = "Destination";
            this.destinationCard8.Info = "Location - Category";
            this.destinationCard8.Name = "destinationCard8";
            this.destinationCard8.Photo = null;
            // 
            // destinationCard7
            // 
            resources.ApplyResources(this.destinationCard7, "destinationCard7");
            this.destinationCard7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard7.DestinationName = "Destination";
            this.destinationCard7.Info = "Location - Category";
            this.destinationCard7.Name = "destinationCard7";
            this.destinationCard7.Photo = null;
            // 
            // destinationCard4
            // 
            resources.ApplyResources(this.destinationCard4, "destinationCard4");
            this.destinationCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard4.DestinationName = "Destination";
            this.destinationCard4.Info = "Location - Category";
            this.destinationCard4.Name = "destinationCard4";
            this.destinationCard4.Photo = null;
            // 
            // destinationCard5
            // 
            resources.ApplyResources(this.destinationCard5, "destinationCard5");
            this.destinationCard5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard5.DestinationName = "Destination";
            this.destinationCard5.Info = "Location - Category";
            this.destinationCard5.Name = "destinationCard5";
            this.destinationCard5.Photo = null;
            // 
            // destinationCard6
            // 
            resources.ApplyResources(this.destinationCard6, "destinationCard6");
            this.destinationCard6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard6.DestinationName = "Destination";
            this.destinationCard6.Info = "Location - Category";
            this.destinationCard6.Name = "destinationCard6";
            this.destinationCard6.Photo = null;
            // 
            // tlpSearch
            // 
            this.tlpSearch.ColumnCount = 3;
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpSearch.RowCount = 1;
            this.tlpSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSearch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tlpSearch.Name = "tlpSearch";
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRegistered.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRegistered.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSearch.Controls.Add(this.txtSearch, 0, 0);
            this.tlpSearch.Controls.Add(this.btnSearch, 1, 0);
            this.tlpSearch.Controls.Add(this.btnRegistered, 2, 0);
            // 
            // tlpRegistrationFields
            // 
            this.tlpRegistrationFields.ColumnCount = 4;
            this.tlpRegistrationFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpRegistrationFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpRegistrationFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRegistrationFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlpRegistrationFields.RowCount = 2;
            this.tlpRegistrationFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpRegistrationFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRegistrationFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRegistrationFields.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRegistrationFields.Name = "tlpRegistrationFields";
            this.lblRegTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRegTitle.AutoSize = false;
            this.lblRegTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRegTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.tlpRegistrationFields.Controls.Add(this.lblRegTitle, 0, 0);
            this.tlpRegistrationFields.SetColumnSpan(this.lblRegTitle, 4);
            this.txtVisitorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVisitorName.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContact.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.dtpVisitDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpVisitDate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.numGuests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numGuests.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRegistrationFields.Controls.Add(this.txtVisitorName, 0, 1);
            this.tlpRegistrationFields.Controls.Add(this.txtContact, 1, 1);
            this.tlpRegistrationFields.Controls.Add(this.dtpVisitDate, 2, 1);
            this.tlpRegistrationFields.Controls.Add(this.numGuests, 3, 1);
            this.pnlRegistration.Controls.Add(this.tlpRegistrationFields);
            // 
            // tlpDashboard
            // 
            this.tlpDashboard.ColumnCount = 1;
            this.tlpDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.RowCount = 4;
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDashboard.Padding = new System.Windows.Forms.Padding(12);
            this.tlpDashboard.Name = "tlpDashboard";
            this.lblCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCatalog.AutoSize = false;
            this.lblCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCatalog.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDashboard.Controls.Add(this.tlpSearch, 0, 0);
            this.tlpDashboard.Controls.Add(this.pnlRegistration, 0, 1);
            this.tlpDashboard.Controls.Add(this.lblCatalog, 0, 2);
            this.tlpDashboard.Controls.Add(this.flpCatalog, 0, 3);
            // 
            // DashboardForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.Controls.Add(this.tlpDashboard);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(44)))), ((int)(((byte)(28)))));
            this.Name = "DashboardForm";
            this.tlpSearch.ResumeLayout(false);
            this.tlpSearch.PerformLayout();
            this.tlpRegistrationFields.ResumeLayout(false);
            this.tlpRegistrationFields.PerformLayout();
            this.tlpDashboard.ResumeLayout(false);
            this.pnlRegistration.ResumeLayout(false);
            this.flpCatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).EndInit();
            this.flpCatalog.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpDashboard;
        private System.Windows.Forms.TableLayoutPanel tlpSearch;
        private System.Windows.Forms.TableLayoutPanel tlpRegistrationFields;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRegistered;
        private System.Windows.Forms.Panel pnlRegistration;
        private System.Windows.Forms.Label lblRegTitle;
        private System.Windows.Forms.TextBox txtVisitorName;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.DateTimePicker dtpVisitDate;
        private System.Windows.Forms.NumericUpDown numGuests;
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