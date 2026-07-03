using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class UsersForm : Form
    {
        public UsersForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvUsers.AutoGenerateColumns = false;
            colUserId.Name = "UserId"; colUserId.DataPropertyName = "UserId"; colUserId.Visible = false;
            colUsername.Name = "Username"; colUsername.DataPropertyName = "Username";
            colFullName.Name = "FullName"; colFullName.DataPropertyName = "FullName";
            colEmail.Name = "Email"; colEmail.DataPropertyName = "Email";
            colRole.Name = "Role"; colRole.DataPropertyName = "Role";
            colIsActive.Name = "IsActive"; colIsActive.DataPropertyName = "IsActive";
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Username, Name, Email or Role", LoadData);
            Theme.StyleDGV(dgvUsers);
            Theme.SetupSNColumn(dgvUsers);
            Load += UsersForm_Load;
            btnSearch.Click += BtnSearch_Click;
        }

        private void UsersForm_Load(object? sender, EventArgs e) { LoadData(); }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT UserId, Username, FullName, Email, Role, IsActive FROM Users";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE Username LIKE @s OR FullName LIKE @s OR Email LIKE @s OR Role LIKE @s";
                sql += " ORDER BY FullName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvUsers.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }
    }
}
