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
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.txtVisitorName = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.dtpVisitDate = new System.Windows.Forms.DateTimePicker();
            this.nudGuests = new System.Windows.Forms.NumericUpDown();
            this.lblCatalog = new System.Windows.Forms.Label();
            this.flpCatalog = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRegistration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).BeginInit();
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
            this.txtSearch.Size = new System.Drawing.Size(604, 28);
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
            this.btnSearch.Location = new System.Drawing.Point(628, 16);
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
            this.pnlRegistration.Size = new System.Drawing.Size(720, 80);
            this.pnlRegistration.TabIndex = 4;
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
            // dtpVisitDate
            // 
            this.dtpVisitDate.CalendarFont = new System.Drawing.Font("Cambria", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpVisitDate.CalendarForeColor = System.Drawing.Color.Gray;
            this.dtpVisitDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.dtpVisitDate.CalendarTitleForeColor = System.Drawing.Color.Gray;
            this.dtpVisitDate.Cursor = System.Windows.Forms.Cursors.Default;
            this.dtpVisitDate.Font = new System.Drawing.Font("Cambria", 12F);
            this.dtpVisitDate.Location = new System.Drawing.Point(348, 42);
            this.dtpVisitDate.Name = "dtpVisitDate";
            this.dtpVisitDate.Size = new System.Drawing.Size(225, 26);
            this.dtpVisitDate.TabIndex = 3;
            // 
            // nudGuests
            // 
            this.nudGuests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.nudGuests.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudGuests.Location = new System.Drawing.Point(580, 42);
            this.nudGuests.Name = "nudGuests";
            this.nudGuests.Size = new System.Drawing.Size(120, 26);
            this.nudGuests.TabIndex = 4;
            this.nudGuests.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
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
            this.flpCatalog.Location = new System.Drawing.Point(16, 180);
            this.flpCatalog.Name = "flpCatalog";
            this.flpCatalog.Size = new System.Drawing.Size(720, 309);
            this.flpCatalog.TabIndex = 6;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(752, 505);
            this.Controls.Add(this.flpCatalog);
            this.Controls.Add(this.lblCatalog);
            this.Controls.Add(this.pnlRegistration);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Font = new System.Drawing.Font("Cambria", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(44)))), ((int)(((byte)(28)))));
            this.Location = new System.Drawing.Point(15, 155);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.pnlRegistration.ResumeLayout(false);
            this.pnlRegistration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).EndInit();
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
    }
}