using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class AuthorsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public AuthorsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvAuthors.AutoGenerateColumns = false;
            colAuthorId.Name = "AuthorId"; colAuthorId.DataPropertyName = "AuthorId"; colAuthorId.Visible = false;
            colAuthorCode.Name = "AuthorCode"; colAuthorCode.DataPropertyName = "AuthorCode";
            colFirstName.Name = "FirstName"; colFirstName.DataPropertyName = "FirstName";
            colLastName.Name = "LastName"; colLastName.DataPropertyName = "LastName";
            txtFirstName.KeyPress += Theme.Name_KeyPress;
            txtLastName.KeyPress += Theme.Name_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Author Name or Code", LoadData);
            Theme.StyleDGV(dgvAuthors);
            Theme.SetupSNColumn(dgvAuthors);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += AuthorsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvAuthors.SelectionChanged += DgvAuthors_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void AuthorsForm_Load(object? sender, EventArgs e) { LoadData(); dgvAuthors.ClearSelection(); _loading = false; }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT AuthorId, AuthorCode, FirstName, LastName, Biography FROM Authors";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE AuthorCode LIKE @s OR FirstName LIKE @s OR LastName LIKE @s";
                sql += " ORDER BY LastName, FirstName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvAuthors.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvAuthors_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvAuthors.CurrentRow == null) return;
            var row = dgvAuthors.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["AuthorId"].Value);
            txtAuthorCode.Text = row.Cells["AuthorCode"].Value?.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            if (row.DataBoundItem is DataRowView drv)
                txtBiography.Text = drv["Biography"]?.ToString();
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true); txtAuthorCode.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtAuthorCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtAuthorCode.Text.Trim();
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            { MessageBox.Show("Code, First Name, and Last Name are required.", "Validation"); return; }
            if (code.Length > 20) { MessageBox.Show("Author Code cannot exceed 20 characters.", "Validation"); return; }
            if (first.Length > 50) { MessageBox.Show("First Name cannot exceed 50 characters.", "Validation"); return; }
            if (last.Length > 50) { MessageBox.Show("Last Name cannot exceed 50 characters.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO Authors (AuthorCode, FirstName, LastName, Biography) VALUES (@c, @f, @l, @b)", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@f", first);
                    cmd.Parameters.AddWithValue("@l", last);
                    cmd.Parameters.AddWithValue("@b", DatabaseHelper.NullIfEmpty(txtBiography.Text));
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        "UPDATE Authors SET AuthorCode=@c, FirstName=@f, LastName=@l, Biography=@b WHERE AuthorId=@id", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@f", first);
                    cmd.Parameters.AddWithValue("@l", last);
                    cmd.Parameters.AddWithValue("@b", DatabaseHelper.NullIfEmpty(txtBiography.Text));
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Author Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this author?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Authors WHERE AuthorId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _editingId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _editingId = 0; ClearFields(); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 547)
            { MessageBox.Show("Cannot delete: linked to other records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _isAdding = false; EnableFields(false); ClearFields(); _editingId = 0; }
        private void ClearFields() { txtAuthorCode.Clear(); txtFirstName.Clear(); txtLastName.Clear(); txtBiography.Clear(); }

        private void EnableFields(bool enable)
        {
            txtAuthorCode.Enabled = enable; txtFirstName.Enabled = enable; txtLastName.Enabled = enable; txtBiography.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
