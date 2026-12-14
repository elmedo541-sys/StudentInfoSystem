using System;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    public partial class LoginForm : Form
    {
        private int attempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                Msg.Warning("Please enter your username and password.");
                return;
            }

            try
            {
                if (UserData.Login(username, password))
                {
                    Program.CurrentUser = username;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                attempts++;
                Msg.Error("Invalid username or password. Attempt " + attempts + " of 3.");
                txtPassword.Clear();
                txtPassword.Focus();

                if (attempts >= 3)
                {
                    Msg.Error("Too many failed attempts. The program will now close.");
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
            catch (Exception ex)
            {
                Msg.Error("Cannot connect to the database.\n\n" + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }
    }
}
