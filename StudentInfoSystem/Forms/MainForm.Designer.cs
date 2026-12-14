namespace StudentInfoSystem
{
    partial class MainForm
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.lblMenu = new System.Windows.Forms.Label();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnCourses = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.stripTotal = new System.Windows.Forms.Panel();
            this.lblCapTotal = new System.Windows.Forms.Label();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.pnlEnrolled = new System.Windows.Forms.Panel();
            this.stripEnrolled = new System.Windows.Forms.Panel();
            this.lblCapEnrolled = new System.Windows.Forms.Label();
            this.lblEnrolled = new System.Windows.Forms.Label();
            this.pnlNotEnrolled = new System.Windows.Forms.Panel();
            this.stripNotEnrolled = new System.Windows.Forms.Panel();
            this.lblCapNotEnrolled = new System.Windows.Forms.Label();
            this.lblNotEnrolled = new System.Windows.Forms.Label();
            this.pnlCourses = new System.Windows.Forms.Panel();
            this.stripCourses = new System.Windows.Forms.Panel();
            this.lblCapCourses = new System.Windows.Forms.Label();
            this.lblTotalCourses = new System.Windows.Forms.Label();
            this.pnlChartCard = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.pnlRecentCard = new System.Windows.Forms.Panel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.pnlSummaryCard = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlMenu.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.stripTotal.SuspendLayout();
            this.pnlEnrolled.SuspendLayout();
            this.stripEnrolled.SuspendLayout();
            this.pnlNotEnrolled.SuspendLayout();
            this.stripNotEnrolled.SuspendLayout();
            this.pnlCourses.SuspendLayout();
            this.stripCourses.SuspendLayout();
            this.pnlChartCard.SuspendLayout();
            this.pnlChart.SuspendLayout();
            this.pnlRecentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlSummaryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblDate);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.BackColor = System.Drawing.Color.Maroon;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1184, 75);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.ImageLocation = "logo.png";
            this.picLogo.Location = new System.Drawing.Point(15, 8);
            this.picLogo.Size = new System.Drawing.Size(60, 60);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Name = "picLogo";
            this.picLogo.TabIndex = 1;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(85, 10);
            this.lblTitle.Size = new System.Drawing.Size(420, 30);
            this.lblTitle.Text = "Student Information Management System";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 2;
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(88, 45);
            this.lblWelcome.Size = new System.Drawing.Size(220, 19);
            this.lblWelcome.Text = "UCLM - College of Engineering";
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 3;
            //
            // lblDate
            //
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(860, 45);
            this.lblDate.Size = new System.Drawing.Size(300, 19);
            this.lblDate.Text = "Date";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 4;
            //
            // pnlMenu
            //
            this.pnlMenu.Controls.Add(this.btnLogout);
            this.pnlMenu.Controls.Add(this.btnRefresh);
            this.pnlMenu.Controls.Add(this.btnReports);
            this.pnlMenu.Controls.Add(this.btnCourses);
            this.pnlMenu.Controls.Add(this.btnStudents);
            this.pnlMenu.Controls.Add(this.lblMenu);
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 75);
            this.pnlMenu.Size = new System.Drawing.Size(220, 586);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.TabIndex = 5;
            //
            // lblMenu
            //
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(176)))), ((int)(((byte)(65)))));
            this.lblMenu.Location = new System.Drawing.Point(20, 20);
            this.lblMenu.Size = new System.Drawing.Size(50, 15);
            this.lblMenu.Text = "MENU";
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.TabIndex = 6;
            //
            // btnStudents
            //
            this.btnStudents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnStudents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.btnStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnStudents.ForeColor = System.Drawing.Color.White;
            this.btnStudents.Location = new System.Drawing.Point(0, 45);
            this.btnStudents.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnStudents.Size = new System.Drawing.Size(220, 48);
            this.btnStudents.Text = "Students";
            this.btnStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.UseVisualStyleBackColor = false;
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.TabIndex = 7;
            this.btnStudents.Click += new System.EventHandler(this.btnStudents_Click);
            //
            // btnCourses
            //
            this.btnCourses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnCourses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCourses.FlatAppearance.BorderSize = 0;
            this.btnCourses.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.btnCourses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCourses.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCourses.ForeColor = System.Drawing.Color.White;
            this.btnCourses.Location = new System.Drawing.Point(0, 93);
            this.btnCourses.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCourses.Size = new System.Drawing.Size(220, 48);
            this.btnCourses.Text = "Courses / Programs";
            this.btnCourses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCourses.UseVisualStyleBackColor = false;
            this.btnCourses.Name = "btnCourses";
            this.btnCourses.TabIndex = 8;
            this.btnCourses.Click += new System.EventHandler(this.btnCourses_Click);
            //
            // btnReports
            //
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 141);
            this.btnReports.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 48);
            this.btnReports.Text = "Student Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Name = "btnReports";
            this.btnReports.TabIndex = 9;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(0, 189);
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnRefresh.Size = new System.Drawing.Size(220, 48);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnLogout
            //
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 530);
            this.btnLogout.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(220, 48);
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // pnlTotal
            //
            this.pnlTotal.Controls.Add(this.lblTotalStudents);
            this.pnlTotal.Controls.Add(this.lblCapTotal);
            this.pnlTotal.Controls.Add(this.stripTotal);
            this.pnlTotal.BackColor = System.Drawing.Color.White;
            this.pnlTotal.Location = new System.Drawing.Point(240, 95);
            this.pnlTotal.Size = new System.Drawing.Size(210, 100);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.TabIndex = 12;
            //
            // stripTotal
            //
            this.stripTotal.BackColor = System.Drawing.Color.Maroon;
            this.stripTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripTotal.Location = new System.Drawing.Point(0, 0);
            this.stripTotal.Size = new System.Drawing.Size(6, 100);
            this.stripTotal.Name = "stripTotal";
            this.stripTotal.TabIndex = 13;
            //
            // lblCapTotal
            //
            this.lblCapTotal.AutoSize = true;
            this.lblCapTotal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCapTotal.ForeColor = System.Drawing.Color.Gray;
            this.lblCapTotal.Location = new System.Drawing.Point(22, 15);
            this.lblCapTotal.Size = new System.Drawing.Size(120, 19);
            this.lblCapTotal.Text = "Total Students";
            this.lblCapTotal.Name = "lblCapTotal";
            this.lblCapTotal.TabIndex = 14;
            //
            // lblTotalStudents
            //
            this.lblTotalStudents.AutoSize = true;
            this.lblTotalStudents.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalStudents.ForeColor = System.Drawing.Color.Maroon;
            this.lblTotalStudents.Location = new System.Drawing.Point(18, 40);
            this.lblTotalStudents.Size = new System.Drawing.Size(40, 47);
            this.lblTotalStudents.Text = "0";
            this.lblTotalStudents.Name = "lblTotalStudents";
            this.lblTotalStudents.TabIndex = 15;
            //
            // pnlEnrolled
            //
            this.pnlEnrolled.Controls.Add(this.lblEnrolled);
            this.pnlEnrolled.Controls.Add(this.lblCapEnrolled);
            this.pnlEnrolled.Controls.Add(this.stripEnrolled);
            this.pnlEnrolled.BackColor = System.Drawing.Color.White;
            this.pnlEnrolled.Location = new System.Drawing.Point(465, 95);
            this.pnlEnrolled.Size = new System.Drawing.Size(210, 100);
            this.pnlEnrolled.Name = "pnlEnrolled";
            this.pnlEnrolled.TabIndex = 16;
            //
            // stripEnrolled
            //
            this.stripEnrolled.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.stripEnrolled.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripEnrolled.Location = new System.Drawing.Point(0, 0);
            this.stripEnrolled.Size = new System.Drawing.Size(6, 100);
            this.stripEnrolled.Name = "stripEnrolled";
            this.stripEnrolled.TabIndex = 17;
            //
            // lblCapEnrolled
            //
            this.lblCapEnrolled.AutoSize = true;
            this.lblCapEnrolled.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCapEnrolled.ForeColor = System.Drawing.Color.Gray;
            this.lblCapEnrolled.Location = new System.Drawing.Point(22, 15);
            this.lblCapEnrolled.Size = new System.Drawing.Size(120, 19);
            this.lblCapEnrolled.Text = "Enrolled";
            this.lblCapEnrolled.Name = "lblCapEnrolled";
            this.lblCapEnrolled.TabIndex = 18;
            //
            // lblEnrolled
            //
            this.lblEnrolled.AutoSize = true;
            this.lblEnrolled.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblEnrolled.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.lblEnrolled.Location = new System.Drawing.Point(18, 40);
            this.lblEnrolled.Size = new System.Drawing.Size(40, 47);
            this.lblEnrolled.Text = "0";
            this.lblEnrolled.Name = "lblEnrolled";
            this.lblEnrolled.TabIndex = 19;
            //
            // pnlNotEnrolled
            //
            this.pnlNotEnrolled.Controls.Add(this.lblNotEnrolled);
            this.pnlNotEnrolled.Controls.Add(this.lblCapNotEnrolled);
            this.pnlNotEnrolled.Controls.Add(this.stripNotEnrolled);
            this.pnlNotEnrolled.BackColor = System.Drawing.Color.White;
            this.pnlNotEnrolled.Location = new System.Drawing.Point(690, 95);
            this.pnlNotEnrolled.Size = new System.Drawing.Size(210, 100);
            this.pnlNotEnrolled.Name = "pnlNotEnrolled";
            this.pnlNotEnrolled.TabIndex = 20;
            //
            // stripNotEnrolled
            //
            this.stripNotEnrolled.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.stripNotEnrolled.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripNotEnrolled.Location = new System.Drawing.Point(0, 0);
            this.stripNotEnrolled.Size = new System.Drawing.Size(6, 100);
            this.stripNotEnrolled.Name = "stripNotEnrolled";
            this.stripNotEnrolled.TabIndex = 21;
            //
            // lblCapNotEnrolled
            //
            this.lblCapNotEnrolled.AutoSize = true;
            this.lblCapNotEnrolled.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCapNotEnrolled.ForeColor = System.Drawing.Color.Gray;
            this.lblCapNotEnrolled.Location = new System.Drawing.Point(22, 15);
            this.lblCapNotEnrolled.Size = new System.Drawing.Size(120, 19);
            this.lblCapNotEnrolled.Text = "Not Enrolled / Others";
            this.lblCapNotEnrolled.Name = "lblCapNotEnrolled";
            this.lblCapNotEnrolled.TabIndex = 22;
            //
            // lblNotEnrolled
            //
            this.lblNotEnrolled.AutoSize = true;
            this.lblNotEnrolled.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblNotEnrolled.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.lblNotEnrolled.Location = new System.Drawing.Point(18, 40);
            this.lblNotEnrolled.Size = new System.Drawing.Size(40, 47);
            this.lblNotEnrolled.Text = "0";
            this.lblNotEnrolled.Name = "lblNotEnrolled";
            this.lblNotEnrolled.TabIndex = 23;
            //
            // pnlCourses
            //
            this.pnlCourses.Controls.Add(this.lblTotalCourses);
            this.pnlCourses.Controls.Add(this.lblCapCourses);
            this.pnlCourses.Controls.Add(this.stripCourses);
            this.pnlCourses.BackColor = System.Drawing.Color.White;
            this.pnlCourses.Location = new System.Drawing.Point(915, 95);
            this.pnlCourses.Size = new System.Drawing.Size(210, 100);
            this.pnlCourses.Name = "pnlCourses";
            this.pnlCourses.TabIndex = 24;
            //
            // stripCourses
            //
            this.stripCourses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.stripCourses.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripCourses.Location = new System.Drawing.Point(0, 0);
            this.stripCourses.Size = new System.Drawing.Size(6, 100);
            this.stripCourses.Name = "stripCourses";
            this.stripCourses.TabIndex = 25;
            //
            // lblCapCourses
            //
            this.lblCapCourses.AutoSize = true;
            this.lblCapCourses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCapCourses.ForeColor = System.Drawing.Color.Gray;
            this.lblCapCourses.Location = new System.Drawing.Point(22, 15);
            this.lblCapCourses.Size = new System.Drawing.Size(120, 19);
            this.lblCapCourses.Text = "Courses / Programs";
            this.lblCapCourses.Name = "lblCapCourses";
            this.lblCapCourses.TabIndex = 26;
            //
            // lblTotalCourses
            //
            this.lblTotalCourses.AutoSize = true;
            this.lblTotalCourses.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.lblTotalCourses.Location = new System.Drawing.Point(18, 40);
            this.lblTotalCourses.Size = new System.Drawing.Size(40, 47);
            this.lblTotalCourses.Text = "0";
            this.lblTotalCourses.Name = "lblTotalCourses";
            this.lblTotalCourses.TabIndex = 27;
            //
            // pnlChartCard
            //
            this.pnlChartCard.Controls.Add(this.pnlChart);
            this.pnlChartCard.Controls.Add(this.lblChartTitle);
            this.pnlChartCard.BackColor = System.Drawing.Color.White;
            this.pnlChartCard.Location = new System.Drawing.Point(240, 210);
            this.pnlChartCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlChartCard.Size = new System.Drawing.Size(450, 200);
            this.pnlChartCard.Name = "pnlChartCard";
            this.pnlChartCard.TabIndex = 28;
            //
            // lblChartTitle
            //
            this.lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblChartTitle.Location = new System.Drawing.Point(12, 12);
            this.lblChartTitle.Size = new System.Drawing.Size(426, 32);
            this.lblChartTitle.Text = "Students per Course";
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.TabIndex = 29;
            //
            // pnlChart
            //
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.TabIndex = 30;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            //
            // pnlRecentCard
            //
            this.pnlRecentCard.Controls.Add(this.dgvRecent);
            this.pnlRecentCard.Controls.Add(this.lblRecentTitle);
            this.pnlRecentCard.BackColor = System.Drawing.Color.White;
            this.pnlRecentCard.Location = new System.Drawing.Point(705, 210);
            this.pnlRecentCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRecentCard.Size = new System.Drawing.Size(455, 200);
            this.pnlRecentCard.Name = "pnlRecentCard";
            this.pnlRecentCard.TabIndex = 31;
            //
            // lblRecentTitle
            //
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblRecentTitle.Location = new System.Drawing.Point(12, 12);
            this.lblRecentTitle.Size = new System.Drawing.Size(431, 32);
            this.lblRecentTitle.Text = "Recently Registered Students";
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.TabIndex = 32;
            //
            // dgvRecent
            //
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.AllowUserToAddRows = false;
            this.dgvRecent.AllowUserToDeleteRows = false;
            this.dgvRecent.AllowUserToResizeRows = false;
            this.dgvRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecent.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecent.MultiSelect = false;
            this.dgvRecent.ReadOnly = true;
            this.dgvRecent.RowHeadersVisible = false;
            this.dgvRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.TabIndex = 33;
            //
            // pnlSummaryCard
            //
            this.pnlSummaryCard.Controls.Add(this.dgvSummary);
            this.pnlSummaryCard.Controls.Add(this.lblSummaryTitle);
            this.pnlSummaryCard.BackColor = System.Drawing.Color.White;
            this.pnlSummaryCard.Location = new System.Drawing.Point(240, 425);
            this.pnlSummaryCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlSummaryCard.Size = new System.Drawing.Size(920, 215);
            this.pnlSummaryCard.Name = "pnlSummaryCard";
            this.pnlSummaryCard.TabIndex = 34;
            //
            // lblSummaryTitle
            //
            this.lblSummaryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblSummaryTitle.Location = new System.Drawing.Point(12, 12);
            this.lblSummaryTitle.Size = new System.Drawing.Size(896, 32);
            this.lblSummaryTitle.Text = "Number of Students per Course and Year Level";
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.TabIndex = 35;
            //
            // dgvSummary
            //
            this.dgvSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSummary.AllowUserToAddRows = false;
            this.dgvSummary.AllowUserToDeleteRows = false;
            this.dgvSummary.AllowUserToResizeRows = false;
            this.dgvSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSummary.BackgroundColor = System.Drawing.Color.White;
            this.dgvSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSummary.MultiSelect = false;
            this.dgvSummary.ReadOnly = true;
            this.dgvSummary.RowHeadersVisible = false;
            this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSummary.Name = "dgvSummary";
            this.dgvSummary.TabIndex = 36;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UCLM College of Engineering - Student Information Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Controls.Add(this.pnlSummaryCard);
            this.Controls.Add(this.pnlRecentCard);
            this.Controls.Add(this.pnlChartCard);
            this.Controls.Add(this.pnlCourses);
            this.Controls.Add(this.pnlNotEnrolled);
            this.Controls.Add(this.pnlEnrolled);
            this.Controls.Add(this.pnlTotal);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.stripTotal.ResumeLayout(false);
            this.stripTotal.PerformLayout();
            this.pnlEnrolled.ResumeLayout(false);
            this.pnlEnrolled.PerformLayout();
            this.stripEnrolled.ResumeLayout(false);
            this.stripEnrolled.PerformLayout();
            this.pnlNotEnrolled.ResumeLayout(false);
            this.pnlNotEnrolled.PerformLayout();
            this.stripNotEnrolled.ResumeLayout(false);
            this.stripNotEnrolled.PerformLayout();
            this.pnlCourses.ResumeLayout(false);
            this.pnlCourses.PerformLayout();
            this.stripCourses.ResumeLayout(false);
            this.stripCourses.PerformLayout();
            this.pnlChartCard.ResumeLayout(false);
            this.pnlChartCard.PerformLayout();
            this.pnlChart.ResumeLayout(false);
            this.pnlChart.PerformLayout();
            this.pnlRecentCard.ResumeLayout(false);
            this.pnlRecentCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlSummaryCard.ResumeLayout(false);
            this.pnlSummaryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Panel stripTotal;
        private System.Windows.Forms.Label lblCapTotal;
        private System.Windows.Forms.Label lblTotalStudents;
        private System.Windows.Forms.Panel pnlEnrolled;
        private System.Windows.Forms.Panel stripEnrolled;
        private System.Windows.Forms.Label lblCapEnrolled;
        private System.Windows.Forms.Label lblEnrolled;
        private System.Windows.Forms.Panel pnlNotEnrolled;
        private System.Windows.Forms.Panel stripNotEnrolled;
        private System.Windows.Forms.Label lblCapNotEnrolled;
        private System.Windows.Forms.Label lblNotEnrolled;
        private System.Windows.Forms.Panel pnlCourses;
        private System.Windows.Forms.Panel stripCourses;
        private System.Windows.Forms.Label lblCapCourses;
        private System.Windows.Forms.Label lblTotalCourses;
        private System.Windows.Forms.Panel pnlChartCard;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Panel pnlRecentCard;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.Panel pnlSummaryCard;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.DataGridView dgvSummary;
    }
}
