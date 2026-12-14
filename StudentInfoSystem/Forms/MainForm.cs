using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    public partial class MainForm : Form
    {
        public bool IsLogout = false;
        private DataTable summary = new DataTable();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "UCLM - College of Engineering  |  Welcome, " + Program.CurrentUser + "!";
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");

            GridStyle.Apply(dgvRecent);
            GridStyle.Apply(dgvSummary);

            ArrangeLayout();
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                lblTotalStudents.Text = StudentData.CountAll().ToString();
                lblEnrolled.Text = StudentData.CountEnrolled().ToString();
                lblNotEnrolled.Text = StudentData.CountNotEnrolled().ToString();
                lblTotalCourses.Text = CourseData.CountAll().ToString();

                summary = ReportData.SummaryPerCourse();
                dgvSummary.DataSource = summary;
                dgvSummary.Columns["Course Name"].FillWeight = 300;

                dgvRecent.DataSource = StudentData.GetRecent(8);
                dgvRecent.Columns["Date Registered"].DefaultCellStyle.Format = "MMM dd, yyyy";
                dgvRecent.Columns["Year"].FillWeight = 50;

                pnlChart.Invalidate(); // redraw the chart
            }
            catch (Exception ex)
            {
                Msg.Error("Error loading dashboard: " + ex.Message);
            }
        }

        #region Layout

        private void MainForm_Resize(object sender, EventArgs e)
        {
            ArrangeLayout();
        }

        // positions the cards based on the window size
        private void ArrangeLayout()
        {
            int gap = 15;
            int left = pnlMenu.Width + 20;
            int top = pnlHeader.Height + 20;
            int width = ClientSize.Width - left - 20;
            int bottom = ClientSize.Height - 20;
            if (width < 400) return;

            // row 1: stat cards
            Panel[] cards = { pnlTotal, pnlEnrolled, pnlNotEnrolled, pnlCourses };
            int cardWidth = (width - gap * 3) / 4;
            int cardHeight = 100;
            for (int i = 0; i < cards.Length; i++)
                cards[i].SetBounds(left + i * (cardWidth + gap), top, cardWidth, cardHeight);

            // row 2: chart and recent students
            int row2Top = top + cardHeight + gap;
            int row2Height = (bottom - row2Top - gap) / 2;
            int chartWidth = (width - gap) / 2;
            pnlChartCard.SetBounds(left, row2Top, chartWidth, row2Height);
            pnlRecentCard.SetBounds(left + chartWidth + gap, row2Top, width - chartWidth - gap, row2Height);

            // row 3: summary table
            int row3Top = row2Top + row2Height + gap;
            pnlSummaryCard.SetBounds(left, row3Top, width, bottom - row3Top);

            pnlChart.Invalidate();
        }

        #endregion

        #region Chart

        // simple horizontal bar chart of students per course
        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (summary.Rows.Count == 0)
            {
                g.DrawString("No data", Font, Brushes.Gray, 10, 10);
                return;
            }

            int max = 1;
            foreach (DataRow row in summary.Rows)
                max = Math.Max(max, Convert.ToInt32(row["Total"]));

            Font labelFont = new Font("Segoe UI", 10, FontStyle.Bold);
            Font valueFont = new Font("Segoe UI", 9);
            Color[] colors = { Color.Maroon, Color.FromArgb(245, 176, 65) };

            int labelWidth = 70;
            int barSpace = pnlChart.Width - labelWidth - 50;
            int rowHeight = Math.Min(40, pnlChart.Height / summary.Rows.Count);
            int barHeight = (int)(rowHeight * 0.6);

            for (int i = 0; i < summary.Rows.Count; i++)
            {
                string code = summary.Rows[i]["Code"].ToString();
                int total = Convert.ToInt32(summary.Rows[i]["Total"]);
                int y = i * rowHeight;
                int barWidth = (int)((double)total / max * barSpace);

                g.DrawString(code, labelFont, Brushes.DimGray, 0, y + (rowHeight - 18) / 2);

                // light background bar then the colored bar
                g.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), labelWidth, y + (rowHeight - barHeight) / 2, barSpace, barHeight);
                g.FillRectangle(new SolidBrush(colors[i % 2]), labelWidth, y + (rowHeight - barHeight) / 2, barWidth, barHeight);

                g.DrawString(total.ToString(), valueFont, Brushes.Black, labelWidth + barSpace + 8, y + (rowHeight - 16) / 2);
            }
        }

        #endregion

        #region Menu Buttons

        private void btnStudents_Click(object sender, EventArgs e)
        {
            new StudentForm().ShowDialog();
            LoadDashboard();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            new CourseForm().ShowDialog();
            LoadDashboard();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportForm().ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (Msg.Confirm("Are you sure you want to logout?"))
            {
                IsLogout = true;
                Close();
            }
        }

        #endregion
    }
}
