namespace StudentInfoSystem
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.pnlOptions = new System.Windows.Forms.Panel();
            this.lblReport = new System.Windows.Forms.Label();
            this.cboReport = new System.Windows.Forms.ComboBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.cboYear = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlOptions.SuspendLayout();
            this.pnlReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.BackColor = System.Drawing.Color.Maroon;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1100, 60);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 8);
            this.lblTitle.Size = new System.Drawing.Size(300, 28);
            this.lblTitle.Text = "Student Reports";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 1;
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.lblSub.Location = new System.Drawing.Point(22, 36);
            this.lblSub.Size = new System.Drawing.Size(300, 17);
            this.lblSub.Text = "Generate, export and print student reports";
            this.lblSub.Name = "lblSub";
            this.lblSub.TabIndex = 2;
            //
            // pnlOptions
            //
            this.pnlOptions.Controls.Add(this.btnPrint);
            this.pnlOptions.Controls.Add(this.btnExport);
            this.pnlOptions.Controls.Add(this.btnGenerate);
            this.pnlOptions.Controls.Add(this.cboYear);
            this.pnlOptions.Controls.Add(this.lblYear);
            this.pnlOptions.Controls.Add(this.cboCourse);
            this.pnlOptions.Controls.Add(this.lblCourse);
            this.pnlOptions.Controls.Add(this.cboReport);
            this.pnlOptions.Controls.Add(this.lblReport);
            this.pnlOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.pnlOptions.BackColor = System.Drawing.Color.White;
            this.pnlOptions.Location = new System.Drawing.Point(20, 80);
            this.pnlOptions.Size = new System.Drawing.Size(1060, 100);
            this.pnlOptions.Name = "pnlOptions";
            this.pnlOptions.TabIndex = 3;
            //
            // lblReport
            //
            this.lblReport.AutoSize = true;
            this.lblReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblReport.Location = new System.Drawing.Point(15, 15);
            this.lblReport.Size = new System.Drawing.Size(88, 17);
            this.lblReport.Text = "Report Type";
            this.lblReport.Name = "lblReport";
            this.lblReport.TabIndex = 4;
            //
            // cboReport
            //
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboReport.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboReport.FormattingEnabled = true;
            this.cboReport.Location = new System.Drawing.Point(15, 37);
            this.cboReport.Size = new System.Drawing.Size(270, 27);
            this.cboReport.Items.AddRange(new object[] {
            "Master List of Students",
            "Enrolled Students",
            "Students by Course and Year Level",
            "Summary per Course",
            "Gender Summary per Course"});
            this.cboReport.Name = "cboReport";
            this.cboReport.TabIndex = 5;
            this.cboReport.SelectedIndexChanged += new System.EventHandler(this.cboReport_SelectedIndexChanged);
            //
            // lblCourse
            //
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCourse.Location = new System.Drawing.Point(300, 15);
            this.lblCourse.Size = new System.Drawing.Size(48, 17);
            this.lblCourse.Text = "Course";
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.TabIndex = 6;
            //
            // cboCourse
            //
            this.cboCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCourse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCourse.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboCourse.FormattingEnabled = true;
            this.cboCourse.Location = new System.Drawing.Point(300, 37);
            this.cboCourse.Size = new System.Drawing.Size(190, 27);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.TabIndex = 7;
            //
            // lblYear
            //
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblYear.Location = new System.Drawing.Point(505, 15);
            this.lblYear.Size = new System.Drawing.Size(80, 17);
            this.lblYear.Text = "Year Level";
            this.lblYear.Name = "lblYear";
            this.lblYear.TabIndex = 8;
            //
            // cboYear
            //
            this.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboYear.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboYear.FormattingEnabled = true;
            this.cboYear.Location = new System.Drawing.Point(505, 37);
            this.cboYear.Size = new System.Drawing.Size(140, 27);
            this.cboYear.Items.AddRange(new object[] {
            "All Years",
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year",
            "5th Year"});
            this.cboYear.Name = "cboYear";
            this.cboYear.TabIndex = 9;
            //
            // btnGenerate
            //
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.BackColor = System.Drawing.Color.Maroon;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(665, 33);
            this.btnGenerate.Size = new System.Drawing.Size(115, 36);
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.TabIndex = 10;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // btnExport
            //
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(115)))), ((int)(((byte)(70)))));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(790, 33);
            this.btnExport.Size = new System.Drawing.Size(120, 36);
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 11;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // btnPrint
            //
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(110)))), ((int)(((byte)(160)))));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(920, 33);
            this.btnPrint.Size = new System.Drawing.Size(120, 36);
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.TabIndex = 12;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            //
            // pnlReport
            //
            this.pnlReport.Controls.Add(this.lblSummary);
            this.pnlReport.Controls.Add(this.dgvReport);
            this.pnlReport.Controls.Add(this.lblReportTitle);
            this.pnlReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)) | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.pnlReport.BackColor = System.Drawing.Color.White;
            this.pnlReport.Location = new System.Drawing.Point(20, 195);
            this.pnlReport.Size = new System.Drawing.Size(1060, 465);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.TabIndex = 13;
            //
            // lblReportTitle
            //
            this.lblReportTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblReportTitle.Location = new System.Drawing.Point(15, 12);
            this.lblReportTitle.Size = new System.Drawing.Size(1030, 20);
            this.lblReportTitle.Text = "Report";
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.TabIndex = 14;
            //
            // dgvReport
            //
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)) | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(15, 45);
            this.dgvReport.MultiSelect = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(1030, 370);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.TabIndex = 15;
            //
            // lblSummary
            //
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.Maroon;
            this.lblSummary.Location = new System.Drawing.Point(15, 425);
            this.lblSummary.Size = new System.Drawing.Size(1030, 25);
            this.lblSummary.Text = "";
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 16;
            //
            // ReportForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1116, 719);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Student Reports";
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.pnlOptions);
            this.Controls.Add(this.pnlHeader);
            this.Name = "ReportForm";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlOptions.ResumeLayout(false);
            this.pnlOptions.PerformLayout();
            this.pnlReport.ResumeLayout(false);
            this.pnlReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlOptions;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.ComboBox cboReport;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.ComboBox cboYear;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel pnlReport;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblSummary;
    }
}
