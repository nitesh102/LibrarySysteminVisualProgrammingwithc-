using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class AuditLogsForm : Form
    {
        public AuditLogsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvLogs.AutoGenerateColumns = false;
            colLogId.Name = "LogId"; colLogId.DataPropertyName = "LogId"; colLogId.Visible = false;
            colUser.Name = "User"; colUser.DataPropertyName = "User";
            colAction.Name = "Action"; colAction.DataPropertyName = "Action";
            colEntityType.Name = "EntityType"; colEntityType.DataPropertyName = "EntityType";
            colEntityId.Name = "EntityId"; colEntityId.DataPropertyName = "EntityId"; colEntityId.Visible = false;
            colTimestamp.Name = "Timestamp"; colTimestamp.DataPropertyName = "Timestamp";
            Theme.SetupSearch(txtSearch, btnSearch, "Search by User, Action or Entity", LoadData);
            Theme.StyleDGV(dgvLogs);
            Theme.SetupSNColumn(dgvLogs);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Theme.StyleActionButton(btnRefresh, Theme.Action.Primary);
            Load += AuditLogsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            btnRefresh.Click += BtnRefresh_Click;
            dgvLogs.SelectionChanged += DgvLogs_SelectionChanged;
        }

        private void AuditLogsForm_Load(object? sender, EventArgs e) { LoadData(); }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT al.LogId, u.FullName AS [User], al.Action, al.EntityType, al.EntityId,
                                   CONVERT(NVARCHAR(19), al.Timestamp, 120) AS Timestamp
                            FROM AuditLogs al
                            LEFT JOIN Users u ON al.UserId = u.UserId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE u.FullName LIKE @s OR al.Action LIKE @s OR al.EntityType LIKE @s";
                sql += " ORDER BY al.Timestamp DESC";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvLogs.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} log(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }
        private void BtnRefresh_Click(object? sender, EventArgs e) { LoadData(); }

        private void DgvLogs_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLogs.CurrentRow == null) return;
            var row = dgvLogs.CurrentRow;
            txtLogId.Text = row.Cells["LogId"].Value?.ToString();
            txtUser.Text = row.Cells["User"].Value?.ToString();
            txtAction.Text = row.Cells["Action"].Value?.ToString();
            txtEntityType.Text = row.Cells["EntityType"].Value?.ToString();
            txtEntityId.Text = row.Cells["EntityId"].Value?.ToString();
            txtTimestamp.Text = row.Cells["Timestamp"].Value?.ToString();
        }
    }
}
