namespace MainForm
{
    partial class FeedbackForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpFeedbackMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpDestinationCard = new System.Windows.Forms.TableLayoutPanel();
            this.tlpFeedbackContent = new System.Windows.Forms.TableLayoutPanel();
            this.tlpPickers = new System.Windows.Forms.TableLayoutPanel();
            this.lblVisitorName = new System.Windows.Forms.Label();
            this.lblContactNumber = new System.Windows.Forms.Label();
            this.txtVisitorName = new System.Windows.Forms.TextBox();
            this.txtContactNumber = new System.Windows.Forms.TextBox();
            this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlMain = new System.Windows.Forms.Label();
            this.lblReviews = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblDestSub = new System.Windows.Forms.Label();
            this.lblDestName = new System.Windows.Forms.Label();
            this.pnlDestCard = new System.Windows.Forms.Panel();
            this.picDest = new System.Windows.Forms.PictureBox();
            this.chkAccess = new System.Windows.Forms.CheckBox();
            this.pnlTable = new System.Windows.Forms.Panel();
            this.DGVFeedback = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Destination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tags = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Comment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Actions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.chkStaff = new System.Windows.Forms.CheckBox();
            this.chkCrowded = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.chkClean = new System.Windows.Forms.CheckBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.chkInfo = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlDestCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDest)).BeginInit();
            this.pnlTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFeedback)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.AutoSize = true;
            this.pnlMain.Font = new System.Drawing.Font("Cambria", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.Location = new System.Drawing.Point(20, 10);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(271, 38);
            this.pnlMain.TabIndex = 4;
            this.pnlMain.Text = "Visitor Feedback";
            // 
            // lblReviews
            // 
            this.lblReviews.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReviews.ForeColor = System.Drawing.Color.Gray;
            this.lblReviews.Location = new System.Drawing.Point(18, 266);
            this.lblReviews.Name = "lblReviews";
            this.lblReviews.Size = new System.Drawing.Size(191, 21);
            this.lblReviews.TabIndex = 3;
            this.lblReviews.Text = "Average rating - 12 Reviews ";
            // 
            // lblRating
            // 
            this.lblRating.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRating.ForeColor = System.Drawing.Color.Brown;
            this.lblRating.Location = new System.Drawing.Point(16, 225);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(124, 50);
            this.lblRating.TabIndex = 2;
            this.lblRating.Text = "4.6★";
            // 
            // lblDestSub
            // 
            this.lblDestSub.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestSub.ForeColor = System.Drawing.Color.Gray;
            this.lblDestSub.Location = new System.Drawing.Point(18, 203);
            this.lblDestSub.Name = "lblDestSub";
            this.lblDestSub.Size = new System.Drawing.Size(122, 22);
            this.lblDestSub.TabIndex = 1;
            this.lblDestSub.Text = "Manila - Historical";
            // 
            // lblDestName
            // 
            this.lblDestName.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestName.Location = new System.Drawing.Point(16, 173);
            this.lblDestName.Name = "lblDestName";
            this.lblDestName.Size = new System.Drawing.Size(183, 30);
            this.lblDestName.TabIndex = 0;
            this.lblDestName.Text = "Intramuros";
            // 
            // pnlDestCard
            // 
            this.pnlDestCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlDestCard.Name = "pnlDestCard";
            this.pnlDestCard.TabIndex = 5;
            this.pnlDestCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDestCard.Margin = new System.Windows.Forms.Padding(8);
            this.pnlDestCard.Padding = new System.Windows.Forms.Padding(12);
            // 
            // picDest
            // 
            this.picDest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(185)))));
            this.picDest.Location = new System.Drawing.Point(21, 17);
            this.picDest.Name = "picDest";
            this.picDest.Size = new System.Drawing.Size(338, 153);
            this.picDest.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDest.TabIndex = 0;
            this.picDest.TabStop = false;
            this.picDest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picDest.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            // 
            // chkAccess
            // 
            this.chkAccess.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkAccess.AutoSize = true;
            this.chkAccess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkAccess.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAccess.Location = new System.Drawing.Point(112, 3);
            this.chkAccess.Name = "chkAccess";
            this.chkAccess.Size = new System.Drawing.Size(93, 27);
            this.chkAccess.TabIndex = 8;
            this.chkAccess.Text = "Easy Access";
            this.chkAccess.UseVisualStyleBackColor = true;
            this.chkAccess.CheckedChanged += new System.EventHandler(this.chkAccess_CheckedChanged);
            // 
            // pnlTable
            // 
            this.pnlTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlTable.Controls.Add(this.DGVFeedback);
            this.pnlTable.Controls.Add(this.label5);
            this.pnlTable.Location = new System.Drawing.Point(6, 484);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(997, 417);
            this.pnlTable.TabIndex = 7;
            // 
            // DGVFeedback
            // 
            this.DGVFeedback.AllowUserToAddRows = false;
            this.DGVFeedback.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVFeedback.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGVFeedback.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.DGVFeedback.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVFeedback.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DGVFeedback.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVFeedback.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Destination,
            this.Rating,
            this.Tags,
            this.Comment,
            this.Actions});
            this.DGVFeedback.EnableHeadersVisualStyles = false;
            this.DGVFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGVFeedback.Margin = new System.Windows.Forms.Padding(0);
            this.DGVFeedback.MultiSelect = false;
            this.DGVFeedback.Name = "DGVFeedback";
            this.DGVFeedback.RowHeadersVisible = false;
            this.DGVFeedback.RowHeadersWidth = 51;
            this.DGVFeedback.RowTemplate.Height = 24;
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
            this.Destination.HeaderText = "Destination";
            this.Destination.MinimumWidth = 6;
            this.Destination.Name = "Destination";
            // 
            // Rating
            // 
            this.Rating.HeaderText = "Rating";
            this.Rating.MinimumWidth = 6;
            this.Rating.Name = "Rating";
            // 
            // Tags
            // 
            this.Tags.HeaderText = "Tags";
            this.Tags.MinimumWidth = 6;
            this.Tags.Name = "Tags";
            // 
            // Comment
            // 
            this.Comment.HeaderText = "Comment";
            this.Comment.MinimumWidth = 6;
            this.Comment.Name = "Comment";
            // 
            // Actions
            // 
            this.Actions.HeaderText = "Actions";
            this.Actions.MinimumWidth = 6;
            this.Actions.Name = "Actions";
            this.Actions.Text = "";
            this.Actions.UseColumnTextForButtonValue = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(17, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(479, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Saved feedback (MongoDB) - opened by View feedback table";
            // 
            // chkStaff
            // 
            this.chkStaff.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkStaff.AutoSize = true;
            this.chkStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkStaff.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStaff.Location = new System.Drawing.Point(327, 3);
            this.chkStaff.Name = "chkStaff";
            this.chkStaff.Size = new System.Drawing.Size(96, 27);
            this.chkStaff.TabIndex = 6;
            this.chkStaff.Text = "Helpful Staff";
            this.chkStaff.UseVisualStyleBackColor = true;
            // 
            // chkCrowded
            // 
            this.chkCrowded.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkCrowded.AutoSize = true;
            this.chkCrowded.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkCrowded.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCrowded.Location = new System.Drawing.Point(429, 3);
            this.chkCrowded.Name = "chkCrowded";
            this.chkCrowded.Size = new System.Drawing.Size(75, 27);
            this.chkCrowded.TabIndex = 5;
            this.chkCrowded.Text = "Crowded";
            this.chkCrowded.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Name = "button1";
            this.button1.AutoSize = true;
            this.button1.TabIndex = 8;
            this.button1.Text = "View feedback table";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(94)))), ((int)(((byte)(60)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.AutoSize = true;
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add Feedback";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Multiline = true;
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.textBox1.Name = "textBox1";
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "Share a short suggestion or issue";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cambria", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(182, 21);
            this.label4.TabIndex = 5;
            this.label4.Text = "Comment (Optional)";
            // 
            // chkClean
            // 
            this.chkClean.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkClean.AutoSize = true;
            this.chkClean.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkClean.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkClean.Location = new System.Drawing.Point(211, 3);
            this.chkClean.Name = "chkClean";
            this.chkClean.Size = new System.Drawing.Size(110, 27);
            this.chkClean.TabIndex = 3;
            this.chkClean.Text = "Clean Facilities";
            this.chkClean.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.chkInfo);
            this.flowLayoutPanel1.Controls.Add(this.chkAccess);
            this.flowLayoutPanel1.Controls.Add(this.chkClean);
            this.flowLayoutPanel1.Controls.Add(this.chkStaff);
            this.flowLayoutPanel1.Controls.Add(this.chkCrowded);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.WrapContents = true;
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // chkInfo
            // 
            this.chkInfo.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkInfo.AutoSize = true;
            this.chkInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkInfo.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInfo.Location = new System.Drawing.Point(3, 3);
            this.chkInfo.Name = "chkInfo";
            this.chkInfo.Size = new System.Drawing.Size(103, 27);
            this.chkInfo.TabIndex = 7;
            this.chkInfo.Text = "Accurate Info";
            this.chkInfo.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.panel2.Name = "panel2";
            this.panel2.TabIndex = 6;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Margin = new System.Windows.Forms.Padding(8);
            this.panel2.Padding = new System.Windows.Forms.Padding(16);
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cambria", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(233, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "What stood out? (Pick any)";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Cambria", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gold;
            this.label2.Location = new System.Drawing.Point(14, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(248, 77);
            this.label2.TabIndex = 1;
            this.label2.Text = "★★★★★";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cambria", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Overall experience";
            // 
            // tlpDestinationCard
            // 
            this.tlpDestinationCard.ColumnCount = 1;
            this.tlpDestinationCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDestinationCard.RowCount = 5;
            this.tlpDestinationCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpDestinationCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpDestinationCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tlpDestinationCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlpDestinationCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7F));
            this.tlpDestinationCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDestinationCard.Name = "tlpDestinationCard";
            this.lblDestName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDestName.AutoSize = false;
            this.lblDestName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDestSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDestSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReviews.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRating.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRating.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tlpDestinationCard.Controls.Add(this.picDest, 0, 0);
            this.tlpDestinationCard.Controls.Add(this.lblDestName, 0, 1);
            this.tlpDestinationCard.Controls.Add(this.lblDestSub, 0, 2);
            this.tlpDestinationCard.Controls.Add(this.lblRating, 0, 3);
            this.tlpDestinationCard.Controls.Add(this.lblReviews, 0, 4);
            this.pnlDestCard.Controls.Clear();
            this.pnlDestCard.Controls.Add(this.tlpDestinationCard);
            // 
            // tlpPickers
            // 
            this.tlpPickers.ColumnCount = 2;
            this.tlpPickers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpPickers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpPickers.RowCount = 4;
            this.tlpPickers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpPickers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpPickers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpPickers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpPickers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPickers.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPickers.Name = "tlpPickers";
            this.lblVisitorName.Text = "Visitor name";
            this.lblVisitorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVisitorName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblVisitorName.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblVisitorName.Margin = new System.Windows.Forms.Padding(0);
            this.lblVisitorName.Name = "lblVisitorName";
            this.lblContactNumber.Text = "Contact number";
            this.lblContactNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContactNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblContactNumber.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblContactNumber.Margin = new System.Windows.Forms.Padding(0);
            this.lblContactNumber.Name = "lblContactNumber";
            this.txtVisitorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVisitorName.MaxLength = 150;
            this.txtVisitorName.Name = "txtVisitorName";
            this.txtContactNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactNumber.MaxLength = 11;
            this.txtContactNumber.Name = "txtContactNumber";
            this.tlpPickers.Controls.Add(this.lblVisitorName, 0, 2);
            this.tlpPickers.Controls.Add(this.lblContactNumber, 1, 2);
            this.tlpPickers.Controls.Add(this.txtVisitorName, 0, 3);
            this.tlpPickers.Controls.Add(this.txtContactNumber, 1, 3);
            // 
            // flowLayoutPanelButtons
            // 
            this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanelButtons.WrapContents = false;
            this.flowLayoutPanelButtons.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            this.flowLayoutPanelButtons.Controls.Add(this.button1);
            this.flowLayoutPanelButtons.Controls.Add(this.btnAdd);
            // 
            // tlpFeedbackContent
            // 
            this.tlpFeedbackContent.ColumnCount = 1;
            this.tlpFeedbackContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFeedbackContent.RowCount = 8;
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFeedbackContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpFeedbackContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFeedbackContent.Name = "tlpFeedbackContent";
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFeedbackContent.Controls.Add(this.label1, 0, 0);
            this.tlpFeedbackContent.Controls.Add(this.label2, 0, 1);
            this.tlpFeedbackContent.Controls.Add(this.tlpPickers, 0, 2);
            this.tlpFeedbackContent.Controls.Add(this.label3, 0, 3);
            this.tlpFeedbackContent.Controls.Add(this.flowLayoutPanel1, 0, 4);
            this.tlpFeedbackContent.Controls.Add(this.label4, 0, 5);
            this.tlpFeedbackContent.Controls.Add(this.textBox1, 0, 6);
            this.tlpFeedbackContent.Controls.Add(this.flowLayoutPanelButtons, 0, 7);
            this.panel2.Controls.Clear();
            this.panel2.Controls.Add(this.tlpFeedbackContent);
            // 
            // tlpFeedbackMain
            // 
            this.tlpFeedbackMain.ColumnCount = 2;
            this.tlpFeedbackMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpFeedbackMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpFeedbackMain.RowCount = 2;
            this.tlpFeedbackMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpFeedbackMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFeedbackMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFeedbackMain.Padding = new System.Windows.Forms.Padding(8);
            this.tlpFeedbackMain.Name = "tlpFeedbackMain";
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlMain.Margin = new System.Windows.Forms.Padding(8, 0, 8, 4);
            this.tlpFeedbackMain.Controls.Add(this.pnlMain, 0, 0);
            this.tlpFeedbackMain.SetColumnSpan(this.pnlMain, 2);
            this.tlpFeedbackMain.Controls.Add(this.pnlDestCard, 0, 1);
            this.tlpFeedbackMain.Controls.Add(this.panel2, 1, 1);
            // 
            // FeedbackForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(235)))), ((int)(((byte)(221)))));
            this.ClientSize = new System.Drawing.Size(1029, 720);
            this.Controls.Add(this.tlpFeedbackMain);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FeedbackForm";
            this.Text = "FeedbackForm";
            this.Load += new System.EventHandler(this.FeedbackForm_Load);
            this.pnlDestCard.ResumeLayout(false);
            this.tlpDestinationCard.ResumeLayout(false);
            this.pnlTable.ResumeLayout(false);
            this.pnlTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFeedback)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.flowLayoutPanelButtons.ResumeLayout(false);
            this.flowLayoutPanelButtons.PerformLayout();
            this.tlpPickers.ResumeLayout(false);
            this.tlpFeedbackContent.ResumeLayout(false);
            this.tlpFeedbackMain.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

            }

            #endregion

            private System.Windows.Forms.TableLayoutPanel tlpFeedbackMain;
            private System.Windows.Forms.TableLayoutPanel tlpDestinationCard;
            private System.Windows.Forms.TableLayoutPanel tlpFeedbackContent;
            private System.Windows.Forms.TableLayoutPanel tlpPickers;
            private System.Windows.Forms.Label lblVisitorName;
            private System.Windows.Forms.Label lblContactNumber;
            private System.Windows.Forms.TextBox txtVisitorName;
            private System.Windows.Forms.TextBox txtContactNumber;
            private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
            private System.Windows.Forms.Label pnlMain;
            private System.Windows.Forms.Label lblReviews;
            private System.Windows.Forms.Label lblRating;
            private System.Windows.Forms.Label lblDestSub;
            private System.Windows.Forms.Label lblDestName;
            private System.Windows.Forms.Panel pnlDestCard;
            private System.Windows.Forms.PictureBox picDest;
            private System.Windows.Forms.CheckBox chkAccess;
            private System.Windows.Forms.Panel pnlTable;
            private System.Windows.Forms.DataGridView DGVFeedback;
            private System.Windows.Forms.DataGridViewTextBoxColumn ID;
            private System.Windows.Forms.DataGridViewTextBoxColumn Destination;
            private System.Windows.Forms.DataGridViewTextBoxColumn Rating;
            private System.Windows.Forms.DataGridViewTextBoxColumn Tags;
            private System.Windows.Forms.DataGridViewTextBoxColumn Comment;
            private System.Windows.Forms.DataGridViewButtonColumn Actions;
            private System.Windows.Forms.Label label5;
            private System.Windows.Forms.CheckBox chkStaff;
            private System.Windows.Forms.CheckBox chkCrowded;
            private System.Windows.Forms.Button button1;
            private System.Windows.Forms.Button btnAdd;
            private System.Windows.Forms.TextBox textBox1;
            private System.Windows.Forms.Label label4;
            private System.Windows.Forms.CheckBox chkClean;
            private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
            private System.Windows.Forms.CheckBox chkInfo;
            private System.Windows.Forms.Panel panel2;
            private System.Windows.Forms.Label label3;
            private System.Windows.Forms.Label label2;
            private System.Windows.Forms.Label label1;
    }
}