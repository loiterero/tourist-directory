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
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(94)))), ((int)(((byte)(60)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(594, 16);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 28);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // pnlRegistration
            // 
            this.pnlRegistration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRegistration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlRegistration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRegistration.Controls.Add(this.nudGuests);
            this.pnlRegistration.Controls.Add(this.dtpVisitDate);
            this.pnlRegistration.Controls.Add(this.txtContact);
            this.pnlRegistration.Controls.Add(this.txtVisitorName);
            this.pnlRegistration.Controls.Add(this.lblRegTitle);
            this.pnlRegistration.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlRegistration.Location = new System.Drawing.Point(16, 56);
            this.pnlRegistration.Name = "pnlRegistration";
            this.pnlRegistration.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRegistration.Size = new System.Drawing.Size(686, 80);
            this.pnlRegistration.TabIndex = 4;
            // 
            // nudGuests
            // 
            this.nudGuests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.nudGuests.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudGuests.ForeColor = System.Drawing.Color.Gray;
            this.nudGuests.Location = new System.Drawing.Point(575, 42);
            this.nudGuests.Name = "nudGuests";
            this.nudGuests.Size = new System.Drawing.Size(101, 26);
            this.nudGuests.TabIndex = 4;
            this.nudGuests.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dtpVisitDate
            // 
            this.dtpVisitDate.CalendarFont = new System.Drawing.Font("Cambria", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpVisitDate.CalendarForeColor = System.Drawing.Color.Gray;
            this.dtpVisitDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.dtpVisitDate.CalendarTitleForeColor = System.Drawing.Color.Gray;
            this.dtpVisitDate.Cursor = System.Windows.Forms.Cursors.Default;
            this.dtpVisitDate.Font = new System.Drawing.Font("Cambria", 12F);
            this.dtpVisitDate.Location = new System.Drawing.Point(344, 43);
            this.dtpVisitDate.Name = "dtpVisitDate";
            this.dtpVisitDate.Size = new System.Drawing.Size(225, 26);
            this.dtpVisitDate.TabIndex = 3;
            // 
            // txtContact
            // 
            this.txtContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtContact.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContact.ForeColor = System.Drawing.Color.Gray;
            this.txtContact.Location = new System.Drawing.Point(180, 42);
            this.txtContact.Multiline = true;
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(160, 27);
            this.txtContact.TabIndex = 2;
            this.txtContact.Text = "Contact number";
            this.txtContact.Enter += new System.EventHandler(this.txtContact_Enter);
            this.txtContact.Leave += new System.EventHandler(this.txtContact_Leave);
            // 
            // txtVisitorName
            // 
            this.txtVisitorName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtVisitorName.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVisitorName.ForeColor = System.Drawing.Color.Gray;
            this.txtVisitorName.Location = new System.Drawing.Point(12, 42);
            this.txtVisitorName.Multiline = true;
            this.txtVisitorName.Name = "txtVisitorName";
            this.txtVisitorName.Size = new System.Drawing.Size(160, 27);
            this.txtVisitorName.TabIndex = 1;
            this.txtVisitorName.Text = "Visitor name";
            this.txtVisitorName.Enter += new System.EventHandler(this.txtVisitorName_Enter);
            this.txtVisitorName.Leave += new System.EventHandler(this.txtVisitorName_Leave);
            // 
            // lblRegTitle
            // 
            this.lblRegTitle.AutoSize = true;
            this.lblRegTitle.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegTitle.Location = new System.Drawing.Point(12, 8);
            this.lblRegTitle.Name = "lblRegTitle";
            this.lblRegTitle.Size = new System.Drawing.Size(400, 19);
            this.lblRegTitle.TabIndex = 0;
            this.lblRegTitle.Tag = "";
            this.lblRegTitle.Text = "Visitor registration (fill in, then press Register on a card)";
            // 
            // lblCatalog
            // 
            this.lblCatalog.AutoSize = true;
            this.lblCatalog.Font = new System.Drawing.Font("Cambria", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCatalog.Location = new System.Drawing.Point(16, 148);
            this.lblCatalog.Name = "lblCatalog";
            this.lblCatalog.Size = new System.Drawing.Size(225, 25);
            this.lblCatalog.TabIndex = 5;
            this.lblCatalog.Text = "Destination catalogue";
            // 
            // flpCatalog
            // 
            this.flpCatalog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpCatalog.AutoScroll = true;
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
            this.flpCatalog.Location = new System.Drawing.Point(16, 180);
            this.flpCatalog.Name = "flpCatalog";
            this.flpCatalog.Size = new System.Drawing.Size(686, 309);
            this.flpCatalog.TabIndex = 6;
            // 
            // destinationCard1
            // 
            this.destinationCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard1.DestinationName = "Destination";
            this.destinationCard1.Info = "Location - Category";
            this.destinationCard1.Location = new System.Drawing.Point(4, 4);
            this.destinationCard1.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard1.Name = "destinationCard1";
            this.destinationCard1.Size = new System.Drawing.Size(215, 175);
            this.destinationCard1.TabIndex = 0;
            // 
            // destinationCard2
            // 
            this.destinationCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard2.DestinationName = "Destination";
            this.destinationCard2.Info = "Location - Category";
            this.destinationCard2.Location = new System.Drawing.Point(227, 4);
            this.destinationCard2.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard2.Name = "destinationCard2";
            this.destinationCard2.Size = new System.Drawing.Size(215, 175);
            this.destinationCard2.TabIndex = 1;
            // 
            // destinationCard3
            // 
            this.destinationCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard3.DestinationName = "Destination";
            this.destinationCard3.Info = "Location - Category";
            this.destinationCard3.Location = new System.Drawing.Point(450, 4);
            this.destinationCard3.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard3.Name = "destinationCard3";
            this.destinationCard3.Size = new System.Drawing.Size(215, 175);
            this.destinationCard3.TabIndex = 2;
            // 
            // destinationCard14
            // 
            this.destinationCard14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard14.DestinationName = "Destination";
            this.destinationCard14.Info = "Location - Category";
            this.destinationCard14.Location = new System.Drawing.Point(4, 187);
            this.destinationCard14.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard14.Name = "destinationCard14";
            this.destinationCard14.Size = new System.Drawing.Size(215, 175);
            this.destinationCard14.TabIndex = 13;
            // 
            // destinationCard13
            // 
            this.destinationCard13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard13.DestinationName = "Destination";
            this.destinationCard13.Info = "Location - Category";
            this.destinationCard13.Location = new System.Drawing.Point(227, 187);
            this.destinationCard13.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard13.Name = "destinationCard13";
            this.destinationCard13.Size = new System.Drawing.Size(215, 175);
            this.destinationCard13.TabIndex = 12;
            // 
            // destinationCard12
            // 
            this.destinationCard12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard12.DestinationName = "Destination";
            this.destinationCard12.Info = "Location - Category";
            this.destinationCard12.Location = new System.Drawing.Point(450, 187);
            this.destinationCard12.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard12.Name = "destinationCard12";
            this.destinationCard12.Size = new System.Drawing.Size(215, 175);
            this.destinationCard12.TabIndex = 11;
            // 
            // destinationCard11
            // 
            this.destinationCard11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard11.DestinationName = "Destination";
            this.destinationCard11.Info = "Location - Category";
            this.destinationCard11.Location = new System.Drawing.Point(4, 370);
            this.destinationCard11.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard11.Name = "destinationCard11";
            this.destinationCard11.Size = new System.Drawing.Size(215, 175);
            this.destinationCard11.TabIndex = 10;
            // 
            // destinationCard10
            // 
            this.destinationCard10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard10.DestinationName = "Destination";
            this.destinationCard10.Info = "Location - Category";
            this.destinationCard10.Location = new System.Drawing.Point(227, 370);
            this.destinationCard10.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard10.Name = "destinationCard10";
            this.destinationCard10.Size = new System.Drawing.Size(215, 175);
            this.destinationCard10.TabIndex = 9;
            // 
            // destinationCard9
            // 
            this.destinationCard9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard9.DestinationName = "Destination";
            this.destinationCard9.Info = "Location - Category";
            this.destinationCard9.Location = new System.Drawing.Point(450, 370);
            this.destinationCard9.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard9.Name = "destinationCard9";
            this.destinationCard9.Size = new System.Drawing.Size(215, 175);
            this.destinationCard9.TabIndex = 8;
            // 
            // destinationCard8
            // 
            this.destinationCard8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard8.DestinationName = "Destination";
            this.destinationCard8.Info = "Location - Category";
            this.destinationCard8.Location = new System.Drawing.Point(4, 553);
            this.destinationCard8.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard8.Name = "destinationCard8";
            this.destinationCard8.Size = new System.Drawing.Size(215, 175);
            this.destinationCard8.TabIndex = 7;
            // 
            // destinationCard7
            // 
            this.destinationCard7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard7.DestinationName = "Destination";
            this.destinationCard7.Info = "Location - Category";
            this.destinationCard7.Location = new System.Drawing.Point(227, 553);
            this.destinationCard7.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard7.Name = "destinationCard7";
            this.destinationCard7.Size = new System.Drawing.Size(215, 175);
            this.destinationCard7.TabIndex = 6;
            // 
            // destinationCard4
            // 
            this.destinationCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard4.DestinationName = "Destination";
            this.destinationCard4.Info = "Location - Category";
            this.destinationCard4.Location = new System.Drawing.Point(450, 553);
            this.destinationCard4.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard4.Name = "destinationCard4";
            this.destinationCard4.Size = new System.Drawing.Size(215, 175);
            this.destinationCard4.TabIndex = 3;
            // 
            // destinationCard5
            // 
            this.destinationCard5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard5.DestinationName = "Destination";
            this.destinationCard5.Info = "Location - Category";
            this.destinationCard5.Location = new System.Drawing.Point(4, 736);
            this.destinationCard5.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard5.Name = "destinationCard5";
            this.destinationCard5.Size = new System.Drawing.Size(215, 175);
            this.destinationCard5.TabIndex = 4;
            // 
            // destinationCard6
            // 
            this.destinationCard6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard6.DestinationName = "Destination";
            this.destinationCard6.Info = "Location - Category";
            this.destinationCard6.Location = new System.Drawing.Point(227, 736);
            this.destinationCard6.Margin = new System.Windows.Forms.Padding(4);
            this.destinationCard6.Name = "destinationCard6";
            this.destinationCard6.Size = new System.Drawing.Size(215, 175);
            this.destinationCard6.TabIndex = 5;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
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
            this.pnlRegistration.ResumeLayout(false);
            this.pnlRegistration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).EndInit();
            this.flpCatalog.ResumeLayout(false);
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