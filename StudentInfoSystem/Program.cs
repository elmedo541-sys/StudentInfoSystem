using System;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    static class Program
    {
        public static string CurrentUser = "";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // show login again after logout
            while (true)
            {
                LoginForm login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                    break;

                MainForm main = new MainForm();
                Application.Run(main);

                if (!main.IsLogout)
                    break;
            }
        }
    }
}
