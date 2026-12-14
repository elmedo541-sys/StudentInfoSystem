using System;
using System.Data.SqlClient;

namespace StudentInfoSystem
{
    public static class UserData
    {
        public static bool Login(string username, string password)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE Username = @user AND Password = @pass";
            int count = Convert.ToInt32(DBHelper.GetValue(sql,
                new SqlParameter("@user", username),
                new SqlParameter("@pass", password)));
            return count > 0;
        }
    }
}
