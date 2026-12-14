using System.Data;
using System.Data.SqlClient;

namespace StudentInfoSystem
{
    public static class ReportData
    {
        public static DataTable StudentList(int courseID, int yearLevel, bool enrolledOnly, bool sortByCourse)
        {
            string sql = "SELECT s.StudentNo AS [Student No], " +
                         "s.LastName + ', ' + s.FirstName + ' ' + ISNULL(s.MiddleName, '') AS [Full Name], " +
                         "s.Gender, c.CourseCode AS [Course], s.YearLevel AS [Year], s.Section, " +
                         "s.SchoolYear AS [School Year], s.Semester, s.Status " +
                         "FROM Students s INNER JOIN Courses c ON s.CourseID = c.CourseID " +
                         "WHERE (@course = 0 OR s.CourseID = @course) AND (@year = 0 OR s.YearLevel = @year) ";

            if (enrolledOnly)
                sql += "AND s.Status = 'Enrolled' ";

            if (sortByCourse)
                sql += "ORDER BY c.CourseCode, s.YearLevel, s.Section, s.LastName";
            else
                sql += "ORDER BY s.LastName, s.FirstName";

            return DBHelper.GetData(sql,
                new SqlParameter("@course", courseID),
                new SqlParameter("@year", yearLevel));
        }

        public static DataTable SummaryPerCourse()
        {
            string sql = "SELECT c.CourseCode AS [Code], c.CourseName AS [Course Name], " +
                         "SUM(CASE WHEN s.YearLevel = 1 THEN 1 ELSE 0 END) AS [1st Year], " +
                         "SUM(CASE WHEN s.YearLevel = 2 THEN 1 ELSE 0 END) AS [2nd Year], " +
                         "SUM(CASE WHEN s.YearLevel = 3 THEN 1 ELSE 0 END) AS [3rd Year], " +
                         "SUM(CASE WHEN s.YearLevel = 4 THEN 1 ELSE 0 END) AS [4th Year], " +
                         "SUM(CASE WHEN s.YearLevel = 5 THEN 1 ELSE 0 END) AS [5th Year], " +
                         "COUNT(s.StudentID) AS [Total] " +
                         "FROM Courses c LEFT JOIN Students s ON c.CourseID = s.CourseID " +
                         "GROUP BY c.CourseCode, c.CourseName ORDER BY c.CourseCode";
            return DBHelper.GetData(sql);
        }

        public static DataTable GenderSummary()
        {
            string sql = "SELECT c.CourseCode AS [Code], c.CourseName AS [Course Name], " +
                         "SUM(CASE WHEN s.Gender = 'Male' THEN 1 ELSE 0 END) AS [Male], " +
                         "SUM(CASE WHEN s.Gender = 'Female' THEN 1 ELSE 0 END) AS [Female], " +
                         "COUNT(s.StudentID) AS [Total] " +
                         "FROM Courses c LEFT JOIN Students s ON c.CourseID = s.CourseID " +
                         "GROUP BY c.CourseCode, c.CourseName ORDER BY c.CourseCode";
            return DBHelper.GetData(sql);
        }
    }
}
