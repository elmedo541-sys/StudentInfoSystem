using System;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    public partial class StudentForm : Form
    {
        private int selectedID = 0;
        private bool isLoading = true;

        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            GridStyle.Apply(dgvStudents);
            dtpBirthdate.MaxDate = DateTime.Today;
            LoadCourseLists();
            cboFilterYear.SelectedIndex = 0;
            isLoading = false;

            ClearFields();
            LoadStudents();
        }

        #region Load Data

        private void LoadCourseLists()
        {
            try
            {
                cboCourse.DisplayMember = "Display";
                cboCourse.ValueMember = "CourseID";
                cboCourse.DataSource = CourseData.GetList(false);
                cboCourse.SelectedIndex = -1;

                cboFilterCourse.DisplayMember = "Display";
                cboFilterCourse.ValueMember = "CourseID";
                cboFilterCourse.DataSource = CourseData.GetList(true);
                cboFilterCourse.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void LoadStudents()
        {
            if (isLoading) return;

            try
            {
                int courseID = Convert.ToInt32(cboFilterCourse.SelectedValue);
                int year = cboFilterYear.SelectedIndex;

                dgvStudents.DataSource = StudentData.Search(txtSearch.Text.Trim(), courseID, year);
                dgvStudents.Columns["StudentID"].Visible = false;
                lblCount.Text = "Records found: " + dgvStudents.Rows.Count;
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        #endregion

        #region Form Fields

        private void ClearFields()
        {
            selectedID = 0;
            txtStudentNo.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cboGender.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Today;
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            cboCourse.SelectedIndex = -1;
            cboYearLevel.SelectedIndex = -1;
            txtSection.Clear();
            txtSchoolYear.Text = GetSchoolYear();
            cboSemester.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;

            txtStudentNo.Enabled = true;
            dgvStudents.ClearSelection();
            txtStudentNo.Focus();
        }

        // school year starts in June
        private string GetSchoolYear()
        {
            int year = DateTime.Today.Year;
            if (DateTime.Today.Month >= 6)
                return year + "-" + (year + 1);
            return (year - 1) + "-" + year;
        }

        private Student GetStudentFromForm()
        {
            Student s = new Student();
            s.StudentID = selectedID;
            s.StudentNo = txtStudentNo.Text.Trim();
            s.FirstName = txtFirstName.Text.Trim();
            s.MiddleName = txtMiddleName.Text.Trim();
            s.LastName = txtLastName.Text.Trim();
            s.Gender = cboGender.Text;
            s.Birthdate = dtpBirthdate.Value.Date;
            s.Address = txtAddress.Text.Trim();
            s.ContactNo = txtContact.Text.Trim();
            s.Email = txtEmail.Text.Trim();
            s.CourseID = Convert.ToInt32(cboCourse.SelectedValue);
            s.YearLevel = cboYearLevel.SelectedIndex + 1;
            s.Section = txtSection.Text.Trim();
            s.SchoolYear = txtSchoolYear.Text.Trim();
            s.Semester = cboSemester.Text;
            s.Status = cboStatus.Text;
            return s;
        }

        private void ShowStudent(Student s)
        {
            selectedID = s.StudentID;
            txtStudentNo.Text = s.StudentNo;
            txtFirstName.Text = s.FirstName;
            txtMiddleName.Text = s.MiddleName;
            txtLastName.Text = s.LastName;
            cboGender.Text = s.Gender;
            dtpBirthdate.Value = s.Birthdate;
            txtAddress.Text = s.Address;
            txtContact.Text = s.ContactNo;
            txtEmail.Text = s.Email;

            cboCourse.SelectedValue = s.CourseID;
            cboYearLevel.SelectedIndex = s.YearLevel - 1;
            txtSection.Text = s.Section;
            txtSchoolYear.Text = s.SchoolYear;
            cboSemester.Text = s.Semester;
            cboStatus.Text = s.Status;

            txtStudentNo.Enabled = false;
        }

        private bool IsValid()
        {
            if (txtStudentNo.Text.Trim() == "")
            {
                Msg.Warning("Please enter the student number.");
                txtStudentNo.Focus();
                return false;
            }
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                Msg.Warning("Please enter the first name and last name.");
                txtFirstName.Focus();
                return false;
            }
            if (cboGender.SelectedIndex == -1)
            {
                Msg.Warning("Please select the gender.");
                cboGender.Focus();
                return false;
            }
            if (dtpBirthdate.Value.Date > DateTime.Today.AddYears(-10))
            {
                Msg.Warning("Please enter a valid birthdate.");
                dtpBirthdate.Focus();
                return false;
            }
            if (txtEmail.Text.Trim() != "" && (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains(".")))
            {
                Msg.Warning("Please enter a valid email address.");
                txtEmail.Focus();
                return false;
            }
            if (cboCourse.SelectedIndex == -1)
            {
                Msg.Warning("Please select the course.");
                cboCourse.Focus();
                return false;
            }
            if (cboYearLevel.SelectedIndex == -1)
            {
                Msg.Warning("Please select the year level.");
                cboYearLevel.Focus();
                return false;
            }
            return true;
        }

        #endregion

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;

            try
            {
                if (StudentData.StudentNoExists(txtStudentNo.Text.Trim()))
                {
                    Msg.Warning("Student number already exists.");
                    return;
                }

                selectedID = 0;
                StudentData.Add(GetStudentFromForm());
                Msg.Info("Student registered successfully.");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                Msg.Warning("Please select a student from the list first.");
                return;
            }
            if (!IsValid()) return;

            try
            {
                StudentData.Update(GetStudentFromForm());
                Msg.Info("Student record updated successfully.");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                Msg.Warning("Please select a student from the list first.");
                return;
            }

            string name = txtLastName.Text + ", " + txtFirstName.Text + " (" + txtStudentNo.Text + ")";
            if (!Msg.Confirm("Delete the record of " + name + "?")) return;

            try
            {
                StudentData.Delete(selectedID);
                Msg.Info("Student record deleted.");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnViewProfile_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                Msg.Warning("Please select a student from the list first.");
                return;
            }

            Student s = GetStudentFromForm();

            string profile =
                "STUDENT PROFILE\n" +
                "----------------------------------------\n" +
                "Student No.:  " + s.StudentNo + "\n" +
                "Name:  " + s.FullName + "\n" +
                "Gender:  " + s.Gender + "\n" +
                "Birthdate:  " + s.Birthdate.ToString("MMMM dd, yyyy") + "  (Age " + s.Age + ")\n" +
                "Address:  " + s.Address + "\n" +
                "Contact No.:  " + s.ContactNo + "\n" +
                "Email:  " + s.Email + "\n\n" +
                "ENROLLMENT\n" +
                "----------------------------------------\n" +
                "Course:  " + cboCourse.Text + "\n" +
                "Year and Section:  " + cboYearLevel.Text + " - " + s.Section + "\n" +
                "School Year:  " + s.SchoolYear + ", " + s.Semester + "\n" +
                "Status:  " + s.Status;

            MessageBox.Show(profile, "Student Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Table, Search and Filter

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int id = Convert.ToInt32(dgvStudents.Rows[e.RowIndex].Cells["StudentID"].Value);
                Student s = StudentData.GetByID(id);
                if (s != null)
                    ShowStudent(s);
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void cboFilterCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void cboFilterYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        // numbers only
        private void txtContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        #endregion
    }
}
