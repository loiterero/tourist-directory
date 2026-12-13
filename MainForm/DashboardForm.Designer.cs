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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRegistered = new System.Windows.Forms.Button();
            this.pnlRegistration = new System.Windows.Forms.Panel();
            this.tlpRegistrationFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.txtVisitorName = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.dtpVisitDate = new System.Windows.Forms.DateTimePicker();
            this.numGuests = new System.Windows.Forms.NumericUpDown();
            this.lblCatalog = new System.Windows.Forms.Label();
            this.tlpCatalogArea = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDestinationDetails = new System.Windows.Forms.Panel();
            this.tlpDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblDetailsName = new System.Windows.Forms.Label();
            this.lblDetailsLocation = new System.Windows.Forms.Label();
            this.lblDetailsDescription = new System.Windows.Forms.Label();
            this.lblDetailsTrivia = new System.Windows.Forms.Label();
            this.btnCloseDetails = new System.Windows.Forms.Button();
            this.flpCatalog = new System.Windows.Forms.FlowLayoutPanel();
            this.destinationCard1 = new MainForm.DestinationCard();
            this.destinationCard2 = new MainForm.DestinationCard();
            this.destinationCard3 = new MainForm.DestinationCard();
            this.destinationCard4 = new MainForm.DestinationCard();
            this.destinationCard5 = new MainForm.DestinationCard();
            this.destinationCard6 = new MainForm.DestinationCard();
            this.destinationCard7 = new MainForm.DestinationCard();
            this.destinationCard8 = new MainForm.DestinationCard();
            this.destinationCard9 = new MainForm.DestinationCard();
            this.destinationCard10 = new MainForm.DestinationCard();
            this.destinationCard11 = new MainForm.DestinationCard();
            this.destinationCard12 = new MainForm.DestinationCard();
            this.destinationCard13 = new MainForm.DestinationCard();
            this.destinationCard14 = new MainForm.DestinationCard();
            this.destinationCard15 = new MainForm.DestinationCard();
            this.destinationCard16 = new MainForm.DestinationCard();
            this.destinationCard17 = new MainForm.DestinationCard();
            this.destinationCard18 = new MainForm.DestinationCard();
            this.destinationCard19 = new MainForm.DestinationCard();
            this.destinationCard20 = new MainForm.DestinationCard();
            this.tlpDashboard.SuspendLayout();
            this.tlpSearch.SuspendLayout();
            this.pnlRegistration.SuspendLayout();
            this.tlpRegistrationFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).BeginInit();
            this.tlpCatalogArea.SuspendLayout();
            this.pnlDestinationDetails.SuspendLayout();
            this.tlpDetails.SuspendLayout();
            this.flpCatalog.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpDashboard
            // 
            resources.ApplyResources(this.tlpDashboard, "tlpDashboard");
            this.tlpDashboard.Controls.Add(this.tlpSearch, 0, 0);
            this.tlpDashboard.Controls.Add(this.pnlRegistration, 0, 1);
            this.tlpDashboard.Controls.Add(this.lblCatalog, 0, 2);
            this.tlpDashboard.Controls.Add(this.tlpCatalogArea, 0, 3);
            this.tlpDashboard.Name = "tlpDashboard";
            // 
            // tlpSearch
            // 
            resources.ApplyResources(this.tlpSearch, "tlpSearch");
            this.tlpSearch.Controls.Add(this.txtSearch, 0, 0);
            this.tlpSearch.Controls.Add(this.btnSearch, 1, 0);
            this.tlpSearch.Controls.Add(this.btnRegistered, 2, 0);
            this.tlpSearch.Name = "tlpSearch";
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
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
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
            this.pnlRegistration.Controls.Add(this.tlpRegistrationFields);
            this.pnlRegistration.Name = "pnlRegistration";
            // 
            // tlpRegistrationFields
            // 
            resources.ApplyResources(this.tlpRegistrationFields, "tlpRegistrationFields");
            this.tlpRegistrationFields.Controls.Add(this.lblRegTitle, 0, 0);
            this.tlpRegistrationFields.Controls.Add(this.txtVisitorName, 0, 1);
            this.tlpRegistrationFields.Controls.Add(this.txtContact, 1, 1);
            this.tlpRegistrationFields.Controls.Add(this.dtpVisitDate, 2, 1);
            this.tlpRegistrationFields.Controls.Add(this.numGuests, 3, 1);
            this.tlpRegistrationFields.Name = "tlpRegistrationFields";
            // 
            // lblRegTitle
            // 
            resources.ApplyResources(this.lblRegTitle, "lblRegTitle");
            this.tlpRegistrationFields.SetColumnSpan(this.lblRegTitle, 4);
            this.lblRegTitle.Name = "lblRegTitle";
            this.lblRegTitle.Tag = "";
            // 
            // txtVisitorName
            // 
            resources.ApplyResources(this.txtVisitorName, "txtVisitorName");
            this.txtVisitorName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtVisitorName.ForeColor = System.Drawing.Color.Gray;
            this.txtVisitorName.Name = "txtVisitorName";
            this.txtVisitorName.Enter += new System.EventHandler(this.txtVisitorName_Enter);
            this.txtVisitorName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVisitorName_KeyPress);
            this.txtVisitorName.Leave += new System.EventHandler(this.txtVisitorName_Leave);
            // 
            // txtContact
            // 
            resources.ApplyResources(this.txtContact, "txtContact");
            this.txtContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(251)))));
            this.txtContact.ForeColor = System.Drawing.Color.Gray;
            this.txtContact.Name = "txtContact";
            this.txtContact.TextChanged += new System.EventHandler(this.txtContact_TextChanged);
            this.txtContact.Enter += new System.EventHandler(this.txtContact_Enter);
            this.txtContact.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContact_KeyPress);
            this.txtContact.Leave += new System.EventHandler(this.txtContact_Leave);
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
            // lblCatalog
            // 
            resources.ApplyResources(this.lblCatalog, "lblCatalog");
            this.lblCatalog.Name = "lblCatalog";
            // 
            // tlpCatalogArea
            // 
            resources.ApplyResources(this.tlpCatalogArea, "tlpCatalogArea");
            this.tlpCatalogArea.Controls.Add(this.pnlDestinationDetails, 0, 0);
            this.tlpCatalogArea.Controls.Add(this.flpCatalog, 1, 0);
            this.tlpCatalogArea.Name = "tlpCatalogArea";
            // 
            // pnlDestinationDetails
            // 
            resources.ApplyResources(this.pnlDestinationDetails, "pnlDestinationDetails");
            this.pnlDestinationDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlDestinationDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDestinationDetails.Controls.Add(this.tlpDetails);
            this.pnlDestinationDetails.Name = "pnlDestinationDetails";
            // 
            // tlpDetails
            // 
            resources.ApplyResources(this.tlpDetails, "tlpDetails");
            this.tlpDetails.Controls.Add(this.lblDetailsName, 0, 0);
            this.tlpDetails.Controls.Add(this.lblDetailsLocation, 0, 1);
            this.tlpDetails.Controls.Add(this.lblDetailsDescription, 0, 2);
            this.tlpDetails.Controls.Add(this.lblDetailsTrivia, 0, 3);
            this.tlpDetails.Controls.Add(this.btnCloseDetails, 0, 4);
            this.tlpDetails.Name = "tlpDetails";
            // 
            // lblDetailsName
            // 
            resources.ApplyResources(this.lblDetailsName, "lblDetailsName");
            this.lblDetailsName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(44)))), ((int)(((byte)(28)))));
            this.lblDetailsName.Name = "lblDetailsName";
            // 
            // lblDetailsLocation
            // 
            resources.ApplyResources(this.lblDetailsLocation, "lblDetailsLocation");
            this.lblDetailsLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(90)))), ((int)(((byte)(72)))));
            this.lblDetailsLocation.Name = "lblDetailsLocation";
            // 
            // lblDetailsDescription
            // 
            resources.ApplyResources(this.lblDetailsDescription, "lblDetailsDescription");
            this.lblDetailsDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(44)))), ((int)(((byte)(28)))));
            this.lblDetailsDescription.Name = "lblDetailsDescription";
            this.lblDetailsDescription.UseCompatibleTextRendering = true;
            // 
            // lblDetailsTrivia
            // 
            resources.ApplyResources(this.lblDetailsTrivia, "lblDetailsTrivia");
            this.lblDetailsTrivia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(90)))), ((int)(((byte)(72)))));
            this.lblDetailsTrivia.Name = "lblDetailsTrivia";
            // 
            // btnCloseDetails
            // 
            resources.ApplyResources(this.btnCloseDetails, "btnCloseDetails");
            this.btnCloseDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(94)))), ((int)(((byte)(60)))));
            this.btnCloseDetails.FlatAppearance.BorderSize = 0;
            this.btnCloseDetails.ForeColor = System.Drawing.Color.White;
            this.btnCloseDetails.Name = "btnCloseDetails";
            this.btnCloseDetails.UseVisualStyleBackColor = false;
            this.btnCloseDetails.Click += new System.EventHandler(this.btnCloseDetails_Click);
            // 
            // flpCatalog
            // 
            resources.ApplyResources(this.flpCatalog, "flpCatalog");
            this.flpCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(219)))));
            this.flpCatalog.Controls.Add(this.destinationCard1);
            this.flpCatalog.Controls.Add(this.destinationCard2);
            this.flpCatalog.Controls.Add(this.destinationCard3);
            this.flpCatalog.Controls.Add(this.destinationCard4);
            this.flpCatalog.Controls.Add(this.destinationCard5);
            this.flpCatalog.Controls.Add(this.destinationCard6);
            this.flpCatalog.Controls.Add(this.destinationCard7);
            this.flpCatalog.Controls.Add(this.destinationCard8);
            this.flpCatalog.Controls.Add(this.destinationCard9);
            this.flpCatalog.Controls.Add(this.destinationCard10);
            this.flpCatalog.Controls.Add(this.destinationCard11);
            this.flpCatalog.Controls.Add(this.destinationCard12);
            this.flpCatalog.Controls.Add(this.destinationCard13);
            this.flpCatalog.Controls.Add(this.destinationCard14);
            this.flpCatalog.Controls.Add(this.destinationCard15);
            this.flpCatalog.Controls.Add(this.destinationCard16);
            this.flpCatalog.Controls.Add(this.destinationCard17);
            this.flpCatalog.Controls.Add(this.destinationCard18);
            this.flpCatalog.Controls.Add(this.destinationCard19);
            this.flpCatalog.Controls.Add(this.destinationCard20);
            this.flpCatalog.Name = "flpCatalog";
            // 
            // destinationCard1
            // 
            resources.ApplyResources(this.destinationCard1, "destinationCard1");
            this.destinationCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard1.DestinationName = "Destination";
            this.destinationCard1.Info = "Location - Category";
            this.destinationCard1.Name = "destinationCard1";
            this.destinationCard1.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard1.Photo")));
            this.destinationCard1.Load += new System.EventHandler(this.destinationCard1_Load);
            // 
            // destinationCard2
            // 
            resources.ApplyResources(this.destinationCard2, "destinationCard2");
            this.destinationCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard2.DestinationName = "Destination";
            this.destinationCard2.Info = "Location - Category";
            this.destinationCard2.Name = "destinationCard2";
            this.destinationCard2.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard2.Photo")));
            // 
            // destinationCard3
            // 
            resources.ApplyResources(this.destinationCard3, "destinationCard3");
            this.destinationCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard3.DestinationName = "Destination";
            this.destinationCard3.Info = "Location - Category";
            this.destinationCard3.Name = "destinationCard3";
            this.destinationCard3.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard3.Photo")));
            // 
            // destinationCard4
            // 
            resources.ApplyResources(this.destinationCard4, "destinationCard4");
            this.destinationCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard4.DestinationName = "Destination";
            this.destinationCard4.Info = "Location - Category";
            this.destinationCard4.Name = "destinationCard4";
            this.destinationCard4.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard4.Photo")));
            // 
            // destinationCard5
            // 
            resources.ApplyResources(this.destinationCard5, "destinationCard5");
            this.destinationCard5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard5.DestinationName = "Destination";
            this.destinationCard5.Info = "Location - Category";
            this.destinationCard5.Name = "destinationCard5";
            this.destinationCard5.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard5.Photo")));
            // 
            // destinationCard6
            // 
            resources.ApplyResources(this.destinationCard6, "destinationCard6");
            this.destinationCard6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard6.DestinationName = "Destination";
            this.destinationCard6.Info = "Location - Category";
            this.destinationCard6.Name = "destinationCard6";
            this.destinationCard6.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard6.Photo")));
            // 
            // destinationCard7
            // 
            resources.ApplyResources(this.destinationCard7, "destinationCard7");
            this.destinationCard7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard7.DestinationName = "Destination";
            this.destinationCard7.Info = "Location - Category";
            this.destinationCard7.Name = "destinationCard7";
            this.destinationCard7.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard7.Photo")));
            // 
            // destinationCard8
            // 
            resources.ApplyResources(this.destinationCard8, "destinationCard8");
            this.destinationCard8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard8.DestinationName = "Destination";
            this.destinationCard8.Info = "Location - Category";
            this.destinationCard8.Name = "destinationCard8";
            this.destinationCard8.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard8.Photo")));
            // 
            // destinationCard9
            // 
            resources.ApplyResources(this.destinationCard9, "destinationCard9");
            this.destinationCard9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard9.DestinationName = "Destination";
            this.destinationCard9.Info = "Location - Category";
            this.destinationCard9.Name = "destinationCard9";
            this.destinationCard9.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard9.Photo")));
            // 
            // destinationCard10
            // 
            resources.ApplyResources(this.destinationCard10, "destinationCard10");
            this.destinationCard10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard10.DestinationName = "Destination";
            this.destinationCard10.Info = "Location - Category";
            this.destinationCard10.Name = "destinationCard10";
            this.destinationCard10.Photo = ((System.Drawing.Image)(resources.GetObject("destinationCard10.Photo")));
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
            // destinationCard12
            // 
            resources.ApplyResources(this.destinationCard12, "destinationCard12");
            this.destinationCard12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard12.DestinationName = "Destination";
            this.destinationCard12.Info = "Location - Category";
            this.destinationCard12.Name = "destinationCard12";
            this.destinationCard12.Photo = null;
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
            // destinationCard14
            // 
            resources.ApplyResources(this.destinationCard14, "destinationCard14");
            this.destinationCard14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard14.DestinationName = "Destination";
            this.destinationCard14.Info = "Location - Category";
            this.destinationCard14.Name = "destinationCard14";
            this.destinationCard14.Photo = null;
            // 
            // destinationCard15
            // 
            resources.ApplyResources(this.destinationCard15, "destinationCard15");
            this.destinationCard15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard15.DestinationName = "Destination";
            this.destinationCard15.Info = "Location - Category";
            this.destinationCard15.Name = "destinationCard15";
            this.destinationCard15.Photo = null;
            // 
            // destinationCard16
            // 
            resources.ApplyResources(this.destinationCard16, "destinationCard16");
            this.destinationCard16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard16.DestinationName = "Destination";
            this.destinationCard16.Info = "Location - Category";
            this.destinationCard16.Name = "destinationCard16";
            this.destinationCard16.Photo = null;
            // 
            // destinationCard17
            // 
            resources.ApplyResources(this.destinationCard17, "destinationCard17");
            this.destinationCard17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard17.DestinationName = "Destination";
            this.destinationCard17.Info = "Location - Category";
            this.destinationCard17.Name = "destinationCard17";
            this.destinationCard17.Photo = null;
            // 
            // destinationCard18
            // 
            resources.ApplyResources(this.destinationCard18, "destinationCard18");
            this.destinationCard18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard18.DestinationName = "Destination";
            this.destinationCard18.Info = "Location - Category";
            this.destinationCard18.Name = "destinationCard18";
            this.destinationCard18.Photo = null;
            // 
            // destinationCard19
            // 
            resources.ApplyResources(this.destinationCard19, "destinationCard19");
            this.destinationCard19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard19.DestinationName = "Destination";
            this.destinationCard19.Info = "Location - Category";
            this.destinationCard19.Name = "destinationCard19";
            this.destinationCard19.Photo = null;
            // 
            // destinationCard20
            // 
            resources.ApplyResources(this.destinationCard20, "destinationCard20");
            this.destinationCard20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.destinationCard20.DestinationName = "Destination";
            this.destinationCard20.Info = "Location - Category";
            this.destinationCard20.Name = "destinationCard20";
            this.destinationCard20.Photo = null;
            // 
            // DashboardForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.Controls.Add(this.tlpDashboard);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(44)))), ((int)(((byte)(28)))));
            this.Name = "DashboardForm";
            this.tlpDashboard.ResumeLayout(false);
            this.tlpSearch.ResumeLayout(false);
            this.tlpSearch.PerformLayout();
            this.pnlRegistration.ResumeLayout(false);
            this.tlpRegistrationFields.ResumeLayout(false);
            this.tlpRegistrationFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuests)).EndInit();
            this.tlpCatalogArea.ResumeLayout(false);
            this.pnlDestinationDetails.ResumeLayout(false);
            this.tlpDetails.ResumeLayout(false);
            this.flpCatalog.ResumeLayout(false);
            this.ResumeLayout(false);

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
        private System.Windows.Forms.TableLayoutPanel tlpCatalogArea;
        private System.Windows.Forms.Panel pnlDestinationDetails;
        private System.Windows.Forms.TableLayoutPanel tlpDetails;
        private System.Windows.Forms.Label lblDetailsName;
        private System.Windows.Forms.Label lblDetailsLocation;
        private System.Windows.Forms.Label lblDetailsDescription;
        private System.Windows.Forms.Label lblDetailsTrivia;
        private System.Windows.Forms.Button btnCloseDetails;
        private DestinationCard destinationCard1;
        private DestinationCard destinationCard2;
        private DestinationCard destinationCard3;
        private DestinationCard destinationCard4;
        private DestinationCard destinationCard5;
        private DestinationCard destinationCard6;
        private DestinationCard destinationCard7;
        private DestinationCard destinationCard8;
        private DestinationCard destinationCard9;
        private DestinationCard destinationCard10;
        private DestinationCard destinationCard11;
        private DestinationCard destinationCard12;
        private DestinationCard destinationCard13;
        private DestinationCard destinationCard14;
        private DestinationCard destinationCard15;
        private DestinationCard destinationCard16;
        private DestinationCard destinationCard17;
        private DestinationCard destinationCard18;
        private DestinationCard destinationCard19;
        private DestinationCard destinationCard20;
    }
}