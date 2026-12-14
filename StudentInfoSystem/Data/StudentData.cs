using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentInfoSystem
{
    public static class StudentData
    {
        // courseID = 0 means all courses, yearLevel = 0 means all years
        public static DataTable Search(string keyword, int courseID, int yearLevel)
        {
            string sql = "SELECT s.StudentID, s.StudentNo AS [Student No], s.LastName AS [Last Name], " +
                         "s.FirstName AS [First Name], s.MiddleName AS [Middle Name], s.Gender, " +
                         "c.CourseCode AS [Course], s.YearLevel AS [Year], s.Section, s.Status, s.ContactNo AS [Contact No] " +
                         "FROM Students s INNER JOIN Courses c ON s.CourseID = c.CourseID " +
                         "WHERE (s.StudentNo LIKE @key OR s.FirstName LIKE @key OR s.LastName LIKE @key) " +
                         "AND (@course = 0 OR s.CourseID = @course) " +
                         "AND (@year = 0 OR s.YearLevel = @year) " +
                         "ORDER BY s.LastName, s.FirstName";

            return DBHelper.GetData(sql,
                new SqlParameter("@key", "%" + keyword + "%"),
                new SqlParameter("@course", courseID),
                new SqlParameter("@year", yearLevel));
        }

        public static Student GetByID(int studentID)
        {
            DataTable dt = DBHelper.GetData("SELECT * FROM Students WHERE StudentID = @id",
                new SqlParameter("@id", studentID));

            if (dt.Rows.Count == 0)
                return null;

            DataRow r = dt.Rows[0];
            Student s = new Student();
            s.StudentID = Convert.ToInt32(r["StudentID"]);
            s.StudentNo = r["StudentNo"].ToString();
            s.FirstName = r["FirstName"].ToString();
            s.MiddleName = r["MiddleName"].ToString();
            s.LastName = r["LastName"].ToString();
            s.Gender = r["Gender"].ToString();
            s.Birthdate = Convert.ToDateTime(r["Birthdate"]);
            s.Address = r["Address"].ToString();
            s.ContactNo = r["ContactNo"].ToString();
            s.Email = r["Email"].ToString();
            s.CourseID = Convert.ToInt32(r["CourseID"]);
            s.YearLevel = Convert.ToInt32(r["YearLevel"]);
            s.Section = r["Section"].ToString();
            s.SchoolYear = r["SchoolYear"].ToString();
            s.Semester = r["Semester"].ToString();
            s.Status = r["Status"].ToString();
            return s;
        }

        public static bool StudentNoExists(string studentNo)
        {
            int count = Convert.ToInt32(DBHelper.GetValue("SELECT COUNT(*) FROM Students WHERE StudentNo = @no",
                new SqlParameter("@no", studentNo)));
            return count > 0;
        }

        public static void Add(Student s)
        {
            string sql = "INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, Birthdate, Address, " +
                         "ContactNo, Email, CourseID, YearLevel, Section, SchoolYear, Semester, Status) " +
                         "VALUES (@no, @first, @middle, @last, @gender, @birth, @address, " +
                         "@contact, @email, @course, @year, @section, @sy, @sem, @status)";
            DBHelper.Execute(sql, GetParameters(s));
        }

        public static void Update(Student s)
        {
            string sql = "UPDATE Students SET FirstName = @first, MiddleName = @middle, LastName = @last, Gender = @gender, " +
                         "Birthdate = @birth, Address = @address, ContactNo = @contact, Email = @email, CourseID = @course, " +
                         "YearLevel = @year, Section = @section, SchoolYear = @sy, Semester = @sem, Status = @status " +
                         "WHERE StudentID = @id";
            DBHelper.Execute(sql, GetParameters(s));
        }

        public static void Delete(int studentID)
        {
            DBHelper.Execute("DELETE FROM Students WHERE StudentID = @id", new SqlParameter("@id", studentID));
        }

        public static DataTable GetRecent(int count)
        {
            string sql = "SELECT TOP (@count) s.StudentNo AS [Student No], s.LastName + ', ' + s.FirstName AS [Name], " +
                         "c.CourseCode AS [Course], s.YearLevel AS [Year], s.DateRegistered AS [Date Registered] " +
                         "FROM Students s INNER JOIN Courses c ON s.CourseID = c.CourseID " +
                         "ORDER BY s.DateRegistered DESC, s.StudentID DESC";
            return DBHelper.GetData(sql, new SqlParameter("@count", count));
        }

        public static int CountAll()
        {
            return Convert.ToInt32(DBHelper.GetValue("SELECT COUNT(*) FROM Students"));
        }

        public static int CountEnrolled()
        {
            return Convert.ToInt32(DBHelper.GetValue("SELECT COUNT(*) FROM Students WHERE Status = 'Enrolled'"));
        }

        public static int CountNotEnrolled()
        {
            return Convert.ToInt32(DBHelper.GetValue("SELECT COUNT(*) FROM Students WHERE Status <> 'Enrolled'"));
        }

        private static SqlParameter[] GetParameters(Student s)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@id", s.StudentID),
                new SqlParameter("@no", s.StudentNo),
                new SqlParameter("@first", s.FirstName),
                new SqlParameter("@middle", s.MiddleName),
                new SqlParameter("@last", s.LastName),
                new SqlParameter("@gender", s.Gender),
                new SqlParameter("@birth", s.Birthdate),
                new SqlParameter("@address", s.Address),
                new SqlParameter("@contact", s.ContactNo),
                new SqlParameter("@email", s.Email),
                new SqlParameter("@course", s.CourseID),
                new SqlParameter("@year", s.YearLevel),
                new SqlParameter("@section", s.Section),
                new SqlParameter("@sy", s.SchoolYear),
                new SqlParameter("@sem", s.Semester),
                new SqlParameter("@status", s.Status)
            };
        }
    }
}
