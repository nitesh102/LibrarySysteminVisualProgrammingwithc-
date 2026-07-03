using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class LibrarySettingsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public LibrarySettingsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvSettings.AutoGenerateColumns = false;
            colSettingId.Name = "SettingId"; colSettingId.DataPropertyName = "SettingId"; colSettingId.Visible = false;
            colSettingKey.Name = "SettingKey"; colSettingKey.DataPropertyName = "SettingKey";
            colSettingValue.Name = "SettingValue"; colSettingValue.DataPropertyName = "SettingValue";
            colDescription.Name = "Description"; colDescription.DataPropertyName = "Description";
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Setting Key or Value", LoadData);
            Theme.StyleDGV(dgvSettings);
            Theme.SetupSNColumn(dgvSettings);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += LibrarySettingsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvSettings.SelectionChanged += DgvSettings_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void LibrarySettingsForm_Load(object? sender, EventArgs e) { LoadData(); dgvSettings.ClearSelection(); _loading = false; }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT SettingId, SettingKey, SettingValue, Description FROM LibrarySettings";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE SettingKey LIKE @s OR SettingValue LIKE @s OR Description LIKE @s";
                sql += " ORDER BY SettingKey";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvSettings.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvSettings_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvSettings.CurrentRow == null) return;
            var row = dgvSettings.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["SettingId"].Value);
            txtSettingKey.Text = row.Cells["SettingKey"].Value?.ToString();
            txtSettingValue.Text = row.Cells["SettingValue"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true); txtSettingKey.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtSettingKey.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var key = txtSettingKey.Text.Trim();
            var value = txtSettingValue.Text.Trim();
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
            { MessageBox.Show("Setting Key and Value are required.", "Validation"); return; }
            if (key.Length > 100) { MessageBox.Show("Setting Key cannot exceed 100 characters.", "Validation"); return; }
            if (value.Length > 500) { MessageBox.Show("Setting Value cannot exceed 500 characters.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO LibrarySettings (SettingKey, SettingValue, Description) VALUES (@k, @v, @d)", conn);
                    cmd.Parameters.AddWithValue("@k", key);
                    cmd.Parameters.AddWithValue("@v", value);
                    cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        "UPDATE LibrarySettings SET SettingKey=@k, SettingValue=@v, Description=@d WHERE SettingId=@id", conn);
                    cmd.Parameters.AddWithValue("@k", key);
                    cmd.Parameters.AddWithValue("@v", value);
                    cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Setting Key. Please use a unique key.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this setting?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM LibrarySettings WHERE SettingId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _editingId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _editingId = 0; ClearFields(); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _isAdding = false; EnableFields(false); ClearFields(); _editingId = 0; }
        private void ClearFields() { txtSettingKey.Clear(); txtSettingValue.Clear(); txtDescription.Clear(); }

        private void EnableFields(bool enable)
        {
            txtSettingKey.Enabled = enable; txtSettingValue.Enabled = enable; txtDescription.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
