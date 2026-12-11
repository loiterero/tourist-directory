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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Label();
            this.pnlDestCard = new System.Windows.Forms.Panel();
            this.picDest = new System.Windows.Forms.PictureBox();
            this.lblDestName = new System.Windows.Forms.Label();
            this.lblDestSub = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblReviews = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chkClean = new System.Windows.Forms.CheckBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.chkCrowded = new System.Windows.Forms.CheckBox();
            this.chkStaff = new System.Windows.Forms.CheckBox();
            this.chkInfo = new System.Windows.Forms.CheckBox();
            this.chkAccess = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlTable = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.DGVFeedback = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Destination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tags = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Comment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Actions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panel1.SuspendLayout();
            this.pnlDestCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDest)).BeginInit();
            this.panel2.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pnlTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVFeedback)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.panel1.Controls.Add(this.pnlTable);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.pnlDestCard);
            this.panel1.Controls.Add(this.pnlMain);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1103, 753);
            this.panel1.TabIndex = 0;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoSize = true;
            this.pnlMain.Font = new System.Drawing.Font("Cambria", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.Location = new System.Drawing.Point(34, 20);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(278, 40);
            this.pnlMain.TabIndex = 0;
            this.pnlMain.Text = "Visitor Feedback";
            // 
            // pnlDestCard
            // 
            this.pnlDestCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlDestCard.Controls.Add(this.lblReviews);
            this.pnlDestCard.Controls.Add(this.lblRating);
            this.pnlDestCard.Controls.Add(this.lblDestSub);
            this.pnlDestCard.Controls.Add(this.lblDestName);
            this.pnlDestCard.Controls.Add(this.picDest);
            this.pnlDestCard.Location = new System.Drawing.Point(20, 70);
            this.pnlDestCard.Name = "pnlDestCard";
            this.pnlDestCard.Size = new System.Drawing.Size(378, 400);
            this.pnlDestCard.TabIndex = 1;
            this.pnlDestCard.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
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
            // 
            // lblDestName
            // 
            this.lblDestName.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestName.Location = new System.Drawing.Point(16, 173);
            this.lblDestName.Name = "lblDestName";
            this.lblDestName.Size = new System.Drawing.Size(138, 30);
            this.lblDestName.TabIndex = 0;
            this.lblDestName.Text = "Intramuros";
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.btnAdd);
            this.panel2.Controls.Add(this.textBox1);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.flowLayoutPanel1);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(421, 70);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(670, 400);
            this.panel2.TabIndex = 2;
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
            // chkClean
            // 
            this.chkClean.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkClean.AutoSize = true;
            this.chkClean.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkClean.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkClean.Location = new System.Drawing.Point(3, 3);
            this.chkClean.Name = "chkClean";
            this.chkClean.Size = new System.Drawing.Size(110, 27);
            this.chkClean.TabIndex = 3;
            this.chkClean.Text = "Clean Facilities";
            this.chkClean.UseVisualStyleBackColor = true;
            this.chkClean.CheckedChanged += new System.EventHandler(this.chkClean_CheckedChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.chkClean);
            this.flowLayoutPanel1.Controls.Add(this.chkStaff);
            this.flowLayoutPanel1.Controls.Add(this.chkCrowded);
            this.flowLayoutPanel1.Controls.Add(this.chkInfo);
            this.flowLayoutPanel1.Controls.Add(this.chkAccess);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(26, 139);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(508, 31);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // chkCrowded
            // 
            this.chkCrowded.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkCrowded.AutoSize = true;
            this.chkCrowded.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkCrowded.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCrowded.Location = new System.Drawing.Point(221, 3);
            this.chkCrowded.Name = "chkCrowded";
            this.chkCrowded.Size = new System.Drawing.Size(75, 27);
            this.chkCrowded.TabIndex = 5;
            this.chkCrowded.Text = "Crowded";
            this.chkCrowded.UseVisualStyleBackColor = true;
            // 
            // chkStaff
            // 
            this.chkStaff.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkStaff.AutoSize = true;
            this.chkStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkStaff.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStaff.Location = new System.Drawing.Point(119, 3);
            this.chkStaff.Name = "chkStaff";
            this.chkStaff.Size = new System.Drawing.Size(96, 27);
            this.chkStaff.TabIndex = 6;
            this.chkStaff.Text = "Helpful Staff";
            this.chkStaff.UseVisualStyleBackColor = true;
            // 
            // chkInfo
            // 
            this.chkInfo.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkInfo.AutoSize = true;
            this.chkInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkInfo.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInfo.Location = new System.Drawing.Point(302, 3);
            this.chkInfo.Name = "chkInfo";
            this.chkInfo.Size = new System.Drawing.Size(103, 27);
            this.chkInfo.TabIndex = 7;
            this.chkInfo.Text = "Accurate Info";
            this.chkInfo.UseVisualStyleBackColor = true;
            // 
            // chkAccess
            // 
            this.chkAccess.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkAccess.AutoSize = true;
            this.chkAccess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkAccess.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAccess.Location = new System.Drawing.Point(411, 3);
            this.chkAccess.Name = "chkAccess";
            this.chkAccess.Size = new System.Drawing.Size(93, 27);
            this.chkAccess.TabIndex = 8;
            this.chkAccess.Text = "Easy Access";
            this.chkAccess.UseVisualStyleBackColor = true;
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
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(26, 215);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(556, 100);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "Share a short suggestion or issue";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(94)))), ((int)(((byte)(60)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAdd.Location = new System.Drawing.Point(26, 335);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(125, 37);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add Feedback";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Cambria", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Location = new System.Drawing.Point(170, 335);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(181, 37);
            this.button1.TabIndex = 8;
            this.button1.Text = "View feedback table";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // pnlTable
            // 
            this.pnlTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.pnlTable.Controls.Add(this.DGVFeedback);
            this.pnlTable.Controls.Add(this.label5);
            this.pnlTable.Location = new System.Drawing.Point(20, 494);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(1071, 247);
            this.pnlTable.TabIndex = 3;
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
            // DGVFeedback
            // 
            this.DGVFeedback.AllowUserToAddRows = false;
            this.DGVFeedback.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVFeedback.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGVFeedback.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.DGVFeedback.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVFeedback.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DGVFeedback.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVFeedback.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Destination,
            this.Rating,
            this.Tags,
            this.Comment,
            this.Actions});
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
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(235)))), ((int)(((byte)(221)))));
            this.ClientSize = new System.Drawing.Size(1103, 753);
            this.Controls.Add(this.panel1);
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

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlDestCard;
        private System.Windows.Forms.Label pnlMain;
        private System.Windows.Forms.PictureBox picDest;
        private System.Windows.Forms.Label lblDestName;
        private System.Windows.Forms.Label lblReviews;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblDestSub;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkClean;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.CheckBox chkAccess;
        private System.Windows.Forms.CheckBox chkInfo;
        private System.Windows.Forms.CheckBox chkStaff;
        private System.Windows.Forms.CheckBox chkCrowded;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel pnlTable;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView DGVFeedback;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Destination;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rating;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tags;
        private System.Windows.Forms.DataGridViewTextBoxColumn Comment;
        private System.Windows.Forms.DataGridViewButtonColumn Actions;
    }
}