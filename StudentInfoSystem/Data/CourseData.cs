using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentInfoSystem
{
    public static class CourseData
    {
        public static DataTable GetAll()
        {
            string sql = "SELECT CourseID AS [ID], CourseCode AS [Code], CourseName AS [Course Name], Department " +
                         "FROM Courses ORDER BY CourseCode";
            return DBHelper.GetData(sql);
        }

        // list for combobox. if includeAll is true, adds "-- All Courses --" with ID 0
        public static DataTable GetList(bool includeAll)
        {
            string sql;
            if (includeAll)
                sql = "SELECT 0 AS CourseID, '-- All Courses --' AS Display " +
                      "UNION ALL SELECT CourseID, CourseCode FROM Courses ORDER BY CourseID";
            else
                sql = "SELECT CourseID, CourseCode + ' - ' + CourseName AS Display FROM Courses ORDER BY CourseCode";

            return DBHelper.GetData(sql);
        }

        public static bool CodeExists(string code, int excludeID)
        {
            string sql = "SELECT COUNT(*) FROM Courses WHERE CourseCode = @code AND CourseID <> @id";
            int count = Convert.ToInt32(DBHelper.GetValue(sql,
                new SqlParameter("@code", code),
                new SqlParameter("@id", excludeID)));
            return count > 0;
        }

        public static void Add(Course c)
        {
            string sql = "INSERT INTO Courses (CourseCode, CourseName, Department) VALUES (@code, @name, @dept)";
            DBHelper.Execute(sql,
                new SqlParameter("@code", c.CourseCode),
                new SqlParameter("@name", c.CourseName),
                new SqlParameter("@dept", c.Department));
        }

        public static void Update(Course c)
        {
            string sql = "UPDATE Courses SET CourseCode = @code, CourseName = @name, Department = @dept WHERE CourseID = @id";
            DBHelper.Execute(sql,
                new SqlParameter("@code", c.CourseCode),
                new SqlParameter("@name", c.CourseName),
                new SqlParameter("@dept", c.Department),
                new SqlParameter("@id", c.CourseID));
        }

        public static void Delete(int courseID)
        {
            DBHelper.Execute("DELETE FROM Courses WHERE CourseID = @id", new SqlParameter("@id", courseID));
        }

        public static int CountStudents(int courseID)
        {
            return Convert.ToInt32(DBHelper.GetValue("SELECT COUNT(*) FROM Students WHERE CourseID = @id",
                new SqlParameter("@id", courseID)));
        }

        public static int CountAll()
        {
            return Convert.ToInt32(DBHelper.GetValue("SELECT COUNT(*) FROM Courses"));
        }
    }
}
