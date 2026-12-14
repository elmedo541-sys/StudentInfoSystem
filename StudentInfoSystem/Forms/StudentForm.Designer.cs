namespace StudentInfoSystem
{
    partial class StudentForm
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
            this.pnlPersonal = new System.Windows.Forms.Panel();
            this.lblPersonal = new System.Windows.Forms.Label();
            this.lblStudentNo = new System.Windows.Forms.Label();
            this.txtStudentNo = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblBirthdate = new System.Windows.Forms.Label();
            this.dtpBirthdate = new System.Windows.Forms.DateTimePicker();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.pnlEnrollment = new System.Windows.Forms.Panel();
            this.lblEnrollment = new System.Windows.Forms.Label();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.lblYearLevel = new System.Windows.Forms.Label();
            this.cboYearLevel = new System.Windows.Forms.ComboBox();
            this.lblSection = new System.Windows.Forms.Label();
            this.txtSection = new System.Windows.Forms.TextBox();
            this.lblSchoolYear = new System.Windows.Forms.Label();
            this.txtSchoolYear = new System.Windows.Forms.TextBox();
            this.lblSemester = new System.Windows.Forms.Label();
            this.cboSemester = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.lblActions = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnViewProfile = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lblList = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilterCourse = new System.Windows.Forms.Label();
            this.cboFilterCourse = new System.Windows.Forms.ComboBox();
            this.lblFilterYear = new System.Windows.Forms.Label();
            this.cboFilterYear = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlPersonal.SuspendLayout();
            this.pnlEnrollment.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.BackColor = System.Drawing.Color.Maroon;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1184, 60);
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
            this.lblTitle.Text = "Student Registration and Records";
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
            this.lblSub.Text = "Register, update and search student records";
            this.lblSub.Name = "lblSub";
            this.lblSub.TabIndex = 2;
            //
            // pnlPersonal
            //
            this.pnlPersonal.Controls.Add(this.txtAddress);
            this.pnlPersonal.Controls.Add(this.lblAddress);
            this.pnlPersonal.Controls.Add(this.txtEmail);
            this.pnlPersonal.Controls.Add(this.lblEmail);
            this.pnlPersonal.Controls.Add(this.txtContact);
            this.pnlPersonal.Controls.Add(this.lblContact);
            this.pnlPersonal.Controls.Add(this.dtpBirthdate);
            this.pnlPersonal.Controls.Add(this.lblBirthdate);
            this.pnlPersonal.Controls.Add(this.txtLastName);
            this.pnlPersonal.Controls.Add(this.lblLastName);
            this.pnlPersonal.Controls.Add(this.txtMiddleName);
            this.pnlPersonal.Controls.Add(this.lblMiddleName);
            this.pnlPersonal.Controls.Add(this.txtFirstName);
            this.pnlPersonal.Controls.Add(this.lblFirstName);
            this.pnlPersonal.Controls.Add(this.cboGender);
            this.pnlPersonal.Controls.Add(this.lblGender);
            this.pnlPersonal.Controls.Add(this.txtStudentNo);
            this.pnlPersonal.Controls.Add(this.lblStudentNo);
            this.pnlPersonal.Controls.Add(this.lblPersonal);
            this.pnlPersonal.BackColor = System.Drawing.Color.White;
            this.pnlPersonal.Location = new System.Drawing.Point(20, 80);
            this.pnlPersonal.Size = new System.Drawing.Size(560, 330);
            this.pnlPersonal.Name = "pnlPersonal";
            this.pnlPersonal.TabIndex = 3;
            //
            // lblPersonal
            //
            this.lblPersonal.AutoSize = true;
            this.lblPersonal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPersonal.ForeColor = System.Drawing.Color.Maroon;
            this.lblPersonal.Location = new System.Drawing.Point(15, 12);
            this.lblPersonal.Size = new System.Drawing.Size(180, 20);
            this.lblPersonal.Text = "Personal Information";
            this.lblPersonal.Name = "lblPersonal";
            this.lblPersonal.TabIndex = 4;
            //
            // lblStudentNo
            //
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStudentNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStudentNo.Location = new System.Drawing.Point(15, 45);
            this.lblStudentNo.Size = new System.Drawing.Size(224, 17);
            this.lblStudentNo.Text = "Student No. (ex. 2024-00001)";
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.TabIndex = 5;
            //
            // txtStudentNo
            //
            this.txtStudentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStudentNo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtStudentNo.Location = new System.Drawing.Point(15, 66);
            this.txtStudentNo.MaxLength = 20;
            this.txtStudentNo.Size = new System.Drawing.Size(255, 26);
            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.TabIndex = 6;
            //
            // lblGender
            //
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblGender.Location = new System.Drawing.Point(290, 45);
            this.lblGender.Size = new System.Drawing.Size(48, 17);
            this.lblGender.Text = "Gender";
            this.lblGender.Name = "lblGender";
            this.lblGender.TabIndex = 7;
            //
            // cboGender
            //
            this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboGender.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboGender.FormattingEnabled = true;
            this.cboGender.Location = new System.Drawing.Point(290, 66);
            this.cboGender.Size = new System.Drawing.Size(255, 27);
            this.cboGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cboGender.Name = "cboGender";
            this.cboGender.TabIndex = 8;
            //
            // lblFirstName
            //
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblFirstName.Location = new System.Drawing.Point(15, 100);
            this.lblFirstName.Size = new System.Drawing.Size(80, 17);
            this.lblFirstName.Text = "First Name";
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 9;
            //
            // txtFirstName
            //
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtFirstName.Location = new System.Drawing.Point(15, 121);
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Size = new System.Drawing.Size(255, 26);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.TabIndex = 10;
            //
            // lblMiddleName
            //
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMiddleName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMiddleName.Location = new System.Drawing.Point(290, 100);
            this.lblMiddleName.Size = new System.Drawing.Size(88, 17);
            this.lblMiddleName.Text = "Middle Name";
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.TabIndex = 11;
            //
            // txtMiddleName
            //
            this.txtMiddleName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMiddleName.Location = new System.Drawing.Point(290, 121);
            this.txtMiddleName.MaxLength = 50;
            this.txtMiddleName.Size = new System.Drawing.Size(255, 26);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.TabIndex = 12;
            //
            // lblLastName
            //
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblLastName.Location = new System.Drawing.Point(15, 155);
            this.lblLastName.Size = new System.Drawing.Size(72, 17);
            this.lblLastName.Text = "Last Name";
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 13;
            //
            // txtLastName
            //
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtLastName.Location = new System.Drawing.Point(15, 176);
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Size = new System.Drawing.Size(255, 26);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.TabIndex = 14;
            //
            // lblBirthdate
            //
            this.lblBirthdate.AutoSize = true;
            this.lblBirthdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBirthdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblBirthdate.Location = new System.Drawing.Point(290, 155);
            this.lblBirthdate.Size = new System.Drawing.Size(72, 17);
            this.lblBirthdate.Text = "Birthdate";
            this.lblBirthdate.Name = "lblBirthdate";
            this.lblBirthdate.TabIndex = 15;
            //
            // dtpBirthdate
            //
            this.dtpBirthdate.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthdate.Location = new System.Drawing.Point(290, 176);
            this.dtpBirthdate.Size = new System.Drawing.Size(255, 26);
            this.dtpBirthdate.Name = "dtpBirthdate";
            this.dtpBirthdate.TabIndex = 16;
            //
            // lblContact
            //
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblContact.Location = new System.Drawing.Point(15, 210);
            this.lblContact.Size = new System.Drawing.Size(88, 17);
            this.lblContact.Text = "Contact No.";
            this.lblContact.Name = "lblContact";
            this.lblContact.TabIndex = 17;
            //
            // txtContact
            //
            this.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtContact.Location = new System.Drawing.Point(15, 231);
            this.txtContact.MaxLength = 11;
            this.txtContact.Size = new System.Drawing.Size(255, 26);
            this.txtContact.Name = "txtContact";
            this.txtContact.TabIndex = 18;
            this.txtContact.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContact_KeyPress);
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblEmail.Location = new System.Drawing.Point(290, 210);
            this.lblEmail.Size = new System.Drawing.Size(40, 17);
            this.lblEmail.Text = "Email";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 19;
            //
            // txtEmail
            //
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEmail.Location = new System.Drawing.Point(290, 231);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Size = new System.Drawing.Size(255, 26);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 20;
            //
            // lblAddress
            //
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblAddress.Location = new System.Drawing.Point(15, 265);
            this.lblAddress.Size = new System.Drawing.Size(56, 17);
            this.lblAddress.Text = "Address";
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.TabIndex = 21;
            //
            // txtAddress
            //
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtAddress.Location = new System.Drawing.Point(15, 286);
            this.txtAddress.MaxLength = 200;
            this.txtAddress.Size = new System.Drawing.Size(530, 26);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.TabIndex = 22;
            //
            // pnlEnrollment
            //
            this.pnlEnrollment.Controls.Add(this.cboStatus);
            this.pnlEnrollment.Controls.Add(this.lblStatus);
            this.pnlEnrollment.Controls.Add(this.cboSemester);
            this.pnlEnrollment.Controls.Add(this.lblSemester);
            this.pnlEnrollment.Controls.Add(this.txtSchoolYear);
            this.pnlEnrollment.Controls.Add(this.lblSchoolYear);
            this.pnlEnrollment.Controls.Add(this.txtSection);
            this.pnlEnrollment.Controls.Add(this.lblSection);
            this.pnlEnrollment.Controls.Add(this.cboYearLevel);
            this.pnlEnrollment.Controls.Add(this.lblYearLevel);
            this.pnlEnrollment.Controls.Add(this.cboCourse);
            this.pnlEnrollment.Controls.Add(this.lblCourse);
            this.pnlEnrollment.Controls.Add(this.lblEnrollment);
            this.pnlEnrollment.BackColor = System.Drawing.Color.White;
            this.pnlEnrollment.Location = new System.Drawing.Point(595, 80);
            this.pnlEnrollment.Size = new System.Drawing.Size(390, 330);
            this.pnlEnrollment.Name = "pnlEnrollment";
            this.pnlEnrollment.TabIndex = 23;
            //
            // lblEnrollment
            //
            this.lblEnrollment.AutoSize = true;
            this.lblEnrollment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEnrollment.ForeColor = System.Drawing.Color.Maroon;
            this.lblEnrollment.Location = new System.Drawing.Point(15, 12);
            this.lblEnrollment.Size = new System.Drawing.Size(198, 20);
            this.lblEnrollment.Text = "Enrollment Information";
            this.lblEnrollment.Name = "lblEnrollment";
            this.lblEnrollment.TabIndex = 24;
            //
            // lblCourse
            //
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCourse.Location = new System.Drawing.Point(15, 45);
            this.lblCourse.Size = new System.Drawing.Size(128, 17);
            this.lblCourse.Text = "Course / Program";
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.TabIndex = 25;
            //
            // cboCourse
            //
            this.cboCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCourse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCourse.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboCourse.FormattingEnabled = true;
            this.cboCourse.Location = new System.Drawing.Point(15, 66);
            this.cboCourse.Size = new System.Drawing.Size(360, 27);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.TabIndex = 26;
            //
            // lblYearLevel
            //
            this.lblYearLevel.AutoSize = true;
            this.lblYearLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblYearLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblYearLevel.Location = new System.Drawing.Point(15, 100);
            this.lblYearLevel.Size = new System.Drawing.Size(80, 17);
            this.lblYearLevel.Text = "Year Level";
            this.lblYearLevel.Name = "lblYearLevel";
            this.lblYearLevel.TabIndex = 27;
            //
            // cboYearLevel
            //
            this.cboYearLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYearLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboYearLevel.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboYearLevel.FormattingEnabled = true;
            this.cboYearLevel.Location = new System.Drawing.Point(15, 121);
            this.cboYearLevel.Size = new System.Drawing.Size(170, 27);
            this.cboYearLevel.Items.AddRange(new object[] {
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year",
            "5th Year"});
            this.cboYearLevel.Name = "cboYearLevel";
            this.cboYearLevel.TabIndex = 28;
            //
            // lblSection
            //
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSection.Location = new System.Drawing.Point(205, 100);
            this.lblSection.Size = new System.Drawing.Size(56, 17);
            this.lblSection.Text = "Section";
            this.lblSection.Name = "lblSection";
            this.lblSection.TabIndex = 29;
            //
            // txtSection
            //
            this.txtSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSection.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSection.Location = new System.Drawing.Point(205, 121);
            this.txtSection.MaxLength = 10;
            this.txtSection.Size = new System.Drawing.Size(170, 26);
            this.txtSection.Name = "txtSection";
            this.txtSection.TabIndex = 30;
            //
            // lblSchoolYear
            //
            this.lblSchoolYear.AutoSize = true;
            this.lblSchoolYear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSchoolYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSchoolYear.Location = new System.Drawing.Point(15, 155);
            this.lblSchoolYear.Size = new System.Drawing.Size(88, 17);
            this.lblSchoolYear.Text = "School Year";
            this.lblSchoolYear.Name = "lblSchoolYear";
            this.lblSchoolYear.TabIndex = 31;
            //
            // txtSchoolYear
            //
            this.txtSchoolYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSchoolYear.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSchoolYear.Location = new System.Drawing.Point(15, 176);
            this.txtSchoolYear.MaxLength = 20;
            this.txtSchoolYear.Size = new System.Drawing.Size(170, 26);
            this.txtSchoolYear.Name = "txtSchoolYear";
            this.txtSchoolYear.TabIndex = 32;
            //
            // lblSemester
            //
            this.lblSemester.AutoSize = true;
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSemester.Location = new System.Drawing.Point(205, 155);
            this.lblSemester.Size = new System.Drawing.Size(64, 17);
            this.lblSemester.Text = "Semester";
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.TabIndex = 33;
            //
            // cboSemester
            //
            this.cboSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSemester.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboSemester.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboSemester.FormattingEnabled = true;
            this.cboSemester.Location = new System.Drawing.Point(205, 176);
            this.cboSemester.Size = new System.Drawing.Size(170, 27);
            this.cboSemester.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "Summer"});
            this.cboSemester.Name = "cboSemester";
            this.cboSemester.TabIndex = 34;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblStatus.Location = new System.Drawing.Point(15, 210);
            this.lblStatus.Size = new System.Drawing.Size(48, 17);
            this.lblStatus.Text = "Status";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 35;
            //
            // cboStatus
            //
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(15, 231);
            this.cboStatus.Size = new System.Drawing.Size(170, 27);
            this.cboStatus.Items.AddRange(new object[] {
            "Enrolled",
            "Not Enrolled",
            "Graduated",
            "Dropped"});
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.TabIndex = 36;
            //
            // pnlButtons
            //
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Controls.Add(this.btnViewProfile);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.btnUpdate);
            this.pnlButtons.Controls.Add(this.btnAdd);
            this.pnlButtons.Controls.Add(this.lblActions);
            this.pnlButtons.BackColor = System.Drawing.Color.White;
            this.pnlButtons.Location = new System.Drawing.Point(1000, 80);
            this.pnlButtons.Size = new System.Drawing.Size(165, 330);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.TabIndex = 37;
            //
            // lblActions
            //
            this.lblActions.AutoSize = true;
            this.lblActions.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblActions.ForeColor = System.Drawing.Color.Maroon;
            this.lblActions.Location = new System.Drawing.Point(15, 12);
            this.lblActions.Size = new System.Drawing.Size(63, 20);
            this.lblActions.Text = "Actions";
            this.lblActions.Name = "lblActions";
            this.lblActions.TabIndex = 38;
            //
            // btnAdd
            //
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(115)))), ((int)(((byte)(70)))));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(15, 45);
            this.btnAdd.Size = new System.Drawing.Size(135, 44);
            this.btnAdd.Text = "Register";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 39;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(110)))), ((int)(((byte)(160)))));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(15, 100);
            this.btnUpdate.Size = new System.Drawing.Size(135, 44);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.TabIndex = 40;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(45)))), ((int)(((byte)(35)))));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(15, 155);
            this.btnDelete.Size = new System.Drawing.Size(135, 44);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnViewProfile
            //
            this.btnViewProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewProfile.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnViewProfile.BackColor = System.Drawing.Color.Maroon;
            this.btnViewProfile.FlatAppearance.BorderSize = 0;
            this.btnViewProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.btnViewProfile.ForeColor = System.Drawing.Color.White;
            this.btnViewProfile.Location = new System.Drawing.Point(15, 210);
            this.btnViewProfile.Size = new System.Drawing.Size(135, 44);
            this.btnViewProfile.Text = "View Profile";
            this.btnViewProfile.UseVisualStyleBackColor = false;
            this.btnViewProfile.Name = "btnViewProfile";
            this.btnViewProfile.TabIndex = 42;
            this.btnViewProfile.Click += new System.EventHandler(this.btnViewProfile_Click);
            //
            // btnClear
            //
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClear.Location = new System.Drawing.Point(15, 265);
            this.btnClear.Size = new System.Drawing.Size(135, 44);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 43;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // pnlList
            //
            this.pnlList.Controls.Add(this.dgvStudents);
            this.pnlList.Controls.Add(this.lblCount);
            this.pnlList.Controls.Add(this.cboFilterYear);
            this.pnlList.Controls.Add(this.lblFilterYear);
            this.pnlList.Controls.Add(this.cboFilterCourse);
            this.pnlList.Controls.Add(this.lblFilterCourse);
            this.pnlList.Controls.Add(this.txtSearch);
            this.pnlList.Controls.Add(this.lblSearch);
            this.pnlList.Controls.Add(this.lblList);
            this.pnlList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)) | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.pnlList.BackColor = System.Drawing.Color.White;
            this.pnlList.Location = new System.Drawing.Point(20, 425);
            this.pnlList.Size = new System.Drawing.Size(1145, 316);
            this.pnlList.Name = "pnlList";
            this.pnlList.TabIndex = 44;
            //
            // lblList
            //
            this.lblList.AutoSize = true;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblList.ForeColor = System.Drawing.Color.Maroon;
            this.lblList.Location = new System.Drawing.Point(15, 12);
            this.lblList.Size = new System.Drawing.Size(108, 20);
            this.lblList.Text = "Student List";
            this.lblList.Name = "lblList";
            this.lblList.TabIndex = 45;
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSearch.Location = new System.Drawing.Point(15, 50);
            this.lblSearch.Size = new System.Drawing.Size(56, 17);
            this.lblSearch.Text = "Search:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 46;
            //
            // txtSearch
            //
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(80, 46);
            this.txtSearch.Size = new System.Drawing.Size(300, 26);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 47;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblFilterCourse
            //
            this.lblFilterCourse.AutoSize = true;
            this.lblFilterCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblFilterCourse.Location = new System.Drawing.Point(400, 50);
            this.lblFilterCourse.Size = new System.Drawing.Size(56, 17);
            this.lblFilterCourse.Text = "Course:";
            this.lblFilterCourse.Name = "lblFilterCourse";
            this.lblFilterCourse.TabIndex = 48;
            //
            // cboFilterCourse
            //
            this.cboFilterCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCourse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFilterCourse.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboFilterCourse.FormattingEnabled = true;
            this.cboFilterCourse.Location = new System.Drawing.Point(465, 46);
            this.cboFilterCourse.Size = new System.Drawing.Size(170, 27);
            this.cboFilterCourse.Name = "cboFilterCourse";
            this.cboFilterCourse.TabIndex = 49;
            this.cboFilterCourse.SelectedIndexChanged += new System.EventHandler(this.cboFilterCourse_SelectedIndexChanged);
            //
            // lblFilterYear
            //
            this.lblFilterYear.AutoSize = true;
            this.lblFilterYear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblFilterYear.Location = new System.Drawing.Point(655, 50);
            this.lblFilterYear.Size = new System.Drawing.Size(40, 17);
            this.lblFilterYear.Text = "Year:";
            this.lblFilterYear.Name = "lblFilterYear";
            this.lblFilterYear.TabIndex = 50;
            //
            // cboFilterYear
            //
            this.cboFilterYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFilterYear.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboFilterYear.FormattingEnabled = true;
            this.cboFilterYear.Location = new System.Drawing.Point(700, 46);
            this.cboFilterYear.Size = new System.Drawing.Size(140, 27);
            this.cboFilterYear.Items.AddRange(new object[] {
            "All Years",
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year",
            "5th Year"});
            this.cboFilterYear.Name = "cboFilterYear";
            this.cboFilterYear.TabIndex = 51;
            this.cboFilterYear.SelectedIndexChanged += new System.EventHandler(this.cboFilterYear_SelectedIndexChanged);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblCount.Location = new System.Drawing.Point(915, 50);
            this.lblCount.Size = new System.Drawing.Size(215, 17);
            this.lblCount.Text = "Records found: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCount.Name = "lblCount";
            this.lblCount.TabIndex = 52;
            //
            // dgvStudents
            //
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)) | System.Windows.Forms.AnchorStyles.Left)) | System.Windows.Forms.AnchorStyles.Right));
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(15, 85);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(1115, 216);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.TabIndex = 53;
            this.dgvStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellClick);
            //
            // StudentForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1200, 800);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Student Information";
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlEnrollment);
            this.Controls.Add(this.pnlPersonal);
            this.Controls.Add(this.pnlHeader);
            this.Name = "StudentForm";
            this.Load += new System.EventHandler(this.StudentForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlPersonal.ResumeLayout(false);
            this.pnlPersonal.PerformLayout();
            this.pnlEnrollment.ResumeLayout(false);
            this.pnlEnrollment.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlPersonal;
        private System.Windows.Forms.Label lblPersonal;
        private System.Windows.Forms.Label lblStudentNo;
        private System.Windows.Forms.TextBox txtStudentNo;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblBirthdate;
        private System.Windows.Forms.DateTimePicker dtpBirthdate;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Panel pnlEnrollment;
        private System.Windows.Forms.Label lblEnrollment;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Label lblYearLevel;
        private System.Windows.Forms.ComboBox cboYearLevel;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.TextBox txtSection;
        private System.Windows.Forms.Label lblSchoolYear;
        private System.Windows.Forms.TextBox txtSchoolYear;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.ComboBox cboSemester;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Label lblActions;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnViewProfile;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilterCourse;
        private System.Windows.Forms.ComboBox cboFilterCourse;
        private System.Windows.Forms.Label lblFilterYear;
        private System.Windows.Forms.ComboBox cboFilterYear;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvStudents;
    }
}
