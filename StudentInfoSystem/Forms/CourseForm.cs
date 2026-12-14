using System;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    public partial class CourseForm : Form
    {
        private int selectedID = 0;

        public CourseForm()
        {
            InitializeComponent();
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            GridStyle.Apply(dgvCourses);
            LoadCourses();
            ClearFields();
        }

        private void LoadCourses()
        {
            try
            {
                dgvCourses.DataSource = CourseData.GetAll();
                dgvCourses.Columns["ID"].Visible = false;
                dgvCourses.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvCourses.Columns["Code"].Width = 80;
                dgvCourses.Columns["Course Name"].FillWeight = 250;
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void ClearFields()
        {
            selectedID = 0;
            txtCode.Clear();
            txtName.Clear();
            txtDepartment.Text = "College of Engineering";
            dgvCourses.ClearSelection();
            txtCode.Focus();
        }

        private bool IsValid()
        {
            if (txtCode.Text.Trim() == "")
            {
                Msg.Warning("Please enter the course code.");
                txtCode.Focus();
                return false;
            }
            if (txtName.Text.Trim() == "")
            {
                Msg.Warning("Please enter the course name.");
                txtName.Focus();
                return false;
            }
            if (CourseData.CodeExists(txtCode.Text.Trim(), selectedID))
            {
                Msg.Warning("This course code already exists.");
                txtCode.Focus();
                return false;
            }
            return true;
        }

        private Course GetCourseFromForm()
        {
            Course c = new Course();
            c.CourseID = selectedID;
            c.CourseCode = txtCode.Text.Trim();
            c.CourseName = txtName.Text.Trim();
            c.Department = txtDepartment.Text.Trim();
            return c;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                selectedID = 0;
                if (!IsValid()) return;

                CourseData.Add(GetCourseFromForm());
                Msg.Info("Course added successfully.");
                LoadCourses();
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
                Msg.Warning("Please select a course from the list first.");
                return;
            }

            try
            {
                if (!IsValid()) return;

                CourseData.Update(GetCourseFromForm());
                Msg.Info("Course updated successfully.");
                LoadCourses();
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
                Msg.Warning("Please select a course from the list first.");
                return;
            }

            try
            {
                int students = CourseData.CountStudents(selectedID);
                if (students > 0)
                {
                    Msg.Warning("Cannot delete. There are " + students + " student(s) under this course.");
                    return;
                }

                if (Msg.Confirm("Are you sure you want to delete this course?"))
                {
                    CourseData.Delete(selectedID);
                    Msg.Info("Course deleted.");
                    LoadCourses();
                    ClearFields();
                }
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

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];
            selectedID = Convert.ToInt32(row.Cells["ID"].Value);
            txtCode.Text = row.Cells["Code"].Value.ToString();
            txtName.Text = row.Cells["Course Name"].Value.ToString();
            txtDepartment.Text = row.Cells["Department"].Value.ToString();
        }
    }
}
