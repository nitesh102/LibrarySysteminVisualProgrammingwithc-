using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Libary_Managemenrt_system
{
    public partial class 
        LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.StyleActionButton(btnLogin, Theme.Action.Primary);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            AcceptButton = btnLogin;
            CancelButton = btnCancel;
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Please enter username and password.";
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand(
                    "SELECT UserId, FullName, Role, PasswordHash FROM Users WHERE Username = @u AND IsActive = 1",
                    conn);
                cmd.Parameters.AddWithValue("@u", username);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var storedHash = reader["PasswordHash"]?.ToString() ?? "";
                    var userId = Convert.ToInt32(reader["UserId"]);

                    var passwordOk = false;
                    if (storedHash.Contains(':'))
                    {
                        passwordOk = Theme.VerifyPassword(password, storedHash);
                    }
                    else
                    {
                        passwordOk = storedHash == password;
                        if (passwordOk)
                        {
                            reader.Close();
                            using var updateCmd = new SqlCommand(
                                "UPDATE Users SET PasswordHash = @p WHERE UserId = @id", conn);
                            updateCmd.Parameters.AddWithValue("@p", Theme.HashPassword(password));
                            updateCmd.Parameters.AddWithValue("@id", userId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }

                    if (passwordOk)
                    {
                        lblStatus.Text = "Login successful.";
                        var dashboard = new Dashboard();
                        dashboard.FormClosed += (_, _) => Application.Exit();
                        dashboard.Show();
                        Hide();
                    }
                    else
                    {
                        lblStatus.Text = "Invalid username or password.";
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
                else
                {
                    lblStatus.Text = "Invalid username or password.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Connection error.";
                MessageBox.Show("Database error: " + ex.Message, "Connection Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblStatus.Text = string.Empty;
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
