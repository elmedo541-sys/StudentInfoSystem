using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    public partial class ReportForm : Form
    {
        private int printRow = 0;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            GridStyle.Apply(dgvReport);
            try
            {
                cboCourse.DisplayMember = "Display";
                cboCourse.ValueMember = "CourseID";
                cboCourse.DataSource = CourseData.GetList(true);
                cboCourse.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }

            cboYear.SelectedIndex = 0;
            cboReport.SelectedIndex = 0;
            GenerateReport();
        }

        private bool IsStudentListReport()
        {
            return cboReport.SelectedIndex <= 2;
        }

        private void cboReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboCourse.Enabled = IsStudentListReport();
            cboYear.Enabled = IsStudentListReport();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        #region Generate Report

        private void GenerateReport()
        {
            try
            {
                int courseID = Convert.ToInt32(cboCourse.SelectedValue);
                int year = cboYear.SelectedIndex;
                DataTable dt = null;

                switch (cboReport.SelectedIndex)
                {
                    case 0: dt = ReportData.StudentList(courseID, year, false, false); break;
                    case 1: dt = ReportData.StudentList(courseID, year, true, false); break;
                    case 2: dt = ReportData.StudentList(courseID, year, false, true); break;
                    case 3: dt = ReportData.SummaryPerCourse(); break;
                    case 4: dt = ReportData.GenderSummary(); break;
                }

                dgvReport.DataSource = dt;
                lblReportTitle.Text = GetReportTitle(courseID, year);
                lblSummary.Text = GetSummary(dt);
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private string GetReportTitle(int courseID, int year)
        {
            string title = cboReport.Text;
            if (IsStudentListReport())
            {
                if (courseID != 0) title += "  |  " + cboCourse.Text;
                if (year != 0) title += "  |  " + cboYear.Text;
            }
            return title;
        }

        private string GetSummary(DataTable dt)
        {
            if (IsStudentListReport())
            {
                int male = 0, female = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Gender"].ToString() == "Male") male++;
                    else female++;
                }
                return "Total: " + dt.Rows.Count + " student(s)     Male: " + male + "     Female: " + female;
            }

            int total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToInt32(row["Total"]);
            return "Total number of students: " + total;
        }

        #endregion

        #region Export to CSV

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                Msg.Info("There is no data to export.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "CSV File (*.csv)|*.csv";
            save.FileName = cboReport.Text.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExportToCsv(save.FileName);
                Msg.Info("Report exported successfully.");
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
            }
        }

        private void ExportToCsv(string fileName)
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                sw.WriteLine(lblReportTitle.Text);
                sw.WriteLine("Generated on " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt") + " by " + Program.CurrentUser);
                sw.WriteLine();

                string[] headers = new string[dgvReport.Columns.Count];
                for (int i = 0; i < dgvReport.Columns.Count; i++)
                    headers[i] = CsvValue(dgvReport.Columns[i].HeaderText);
                sw.WriteLine(string.Join(",", headers));

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    string[] values = new string[dgvReport.Columns.Count];
                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                        values[i] = CsvValue(Convert.ToString(row.Cells[i].Value));
                    sw.WriteLine(string.Join(",", values));
                }

                sw.WriteLine();
                sw.WriteLine(CsvValue(lblSummary.Text));
            }
        }

        private string CsvValue(string text)
        {
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        #endregion

        #region Print

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                Msg.Info("There is no data to print.");
                return;
            }

            PrintDocument doc = new PrintDocument();
            doc.DefaultPageSettings.Landscape = true;
            doc.BeginPrint += delegate { printRow = 0; };
            doc.PrintPage += PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = doc;
            preview.Width = 1000;
            preview.Height = 700;
            preview.ShowDialog();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 9, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 9);
            Graphics g = e.Graphics;

            int left = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;
            int colWidth = e.MarginBounds.Width / dgvReport.Columns.Count;
            int rowHeight = 22;

            // header
            int textLeft = left;
            if (File.Exists("logo.png"))
            {
                using (Image logo = Image.FromFile("logo.png"))
                    g.DrawImage(logo, left, y, 60, 60);
                textLeft = left + 70;
            }
            g.DrawString("University of Cebu Lapu-Lapu and Mandaue", titleFont, Brushes.Maroon, textLeft, y);
            g.DrawString("College of Engineering - Student Information Management System", headerFont, Brushes.Black, textLeft, y + 28);
            g.DrawString("Printed on " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"), bodyFont, Brushes.Gray, textLeft, y + 46);
            y += 76;
            g.DrawString(lblReportTitle.Text, headerFont, Brushes.Black, left, y);
            y += 25;

            // column headers
            for (int i = 0; i < dgvReport.Columns.Count; i++)
            {
                Rectangle cell = new Rectangle(left + i * colWidth, y, colWidth, rowHeight);
                g.FillRectangle(Brushes.LightGray, cell);
                g.DrawRectangle(Pens.Black, cell);
                g.DrawString(dgvReport.Columns[i].HeaderText, headerFont, Brushes.Black, cell.X + 3, cell.Y + 4);
            }
            y += rowHeight;

            // rows
            while (printRow < dgvReport.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                for (int i = 0; i < dgvReport.Columns.Count; i++)
                {
                    Rectangle cell = new Rectangle(left + i * colWidth, y, colWidth, rowHeight);
                    g.DrawRectangle(Pens.Black, cell);
                    string value = Convert.ToString(dgvReport.Rows[printRow].Cells[i].Value);
                    g.DrawString(value, bodyFont, Brushes.Black, new RectangleF(cell.X + 3, cell.Y + 4, cell.Width - 6, cell.Height - 4));
                }
                y += rowHeight;
                printRow++;
            }

            g.DrawString(lblSummary.Text, headerFont, Brushes.Black, left, y + 10);
            e.HasMorePages = false;
        }

        #endregion
    }
}
