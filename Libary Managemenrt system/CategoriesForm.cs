using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class CategoriesForm : Form
    {
        private bool _newRecord = true;
        private int _selectedRecordId;
        private bool _inAddMode;
        private bool _loading = true;

        public CategoriesForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvCategories.AutoGenerateColumns = false;
            colCategoryId.Name = "CategoryId"; colCategoryId.DataPropertyName = "CategoryId"; colCategoryId.Visible = false;
            colCategoryCode.Name = "CategoryCode"; colCategoryCode.DataPropertyName = "CategoryCode";
            colCategoryName.Name = "CategoryName"; colCategoryName.DataPropertyName = "CategoryName";
            colDescription.Name = "Description"; colDescription.DataPropertyName = "Description";
            txtCategoryName.KeyPress += Theme.Name_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Category Name or Code", LoadData);
            Theme.StyleDGV(dgvCategories);
            Theme.SetupSNColumn(dgvCategories);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += CategoriesForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void CategoriesForm_Load(object? sender, EventArgs e) { LoadData(); dgvCategories.ClearSelection(); _loading = false; }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT CategoryId, CategoryCode, CategoryName, Description FROM Categories";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE CategoryCode LIKE @s OR CategoryName LIKE @s";
                sql += " ORDER BY CategoryName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvCategories.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_inAddMode || dgvCategories.CurrentRow == null) return;
            var row = dgvCategories.CurrentRow;
            _selectedRecordId = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtCategoryCode.Text = row.Cells["CategoryCode"].Value?.ToString();
            txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _newRecord = true; _inAddMode = true; _selectedRecordId = 0; ClearFields(); EnableFields(true); txtCategoryCode.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_selectedRecordId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _newRecord = false; _inAddMode = false; EnableFields(true); txtCategoryCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtCategoryCode.Text.Trim();
            var name = txtCategoryName.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            { MessageBox.Show("Category Code and Name are required.", "Validation"); return; }
            if (code.Length > 20) { MessageBox.Show("Category Code cannot exceed 20 characters.", "Validation"); return; }
            if (name.Length > 100) { MessageBox.Show("Category Name cannot exceed 100 characters.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_newRecord)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO Categories (CategoryCode, CategoryName, Description) VALUES (@c, @n, @d)", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        "UPDATE Categories SET CategoryCode=@c, CategoryName=@n, Description=@d WHERE CategoryId=@id", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
                    cmd.Parameters.AddWithValue("@id", _selectedRecordId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _inAddMode = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Category Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedRecordId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Categories WHERE CategoryId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _selectedRecordId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _selectedRecordId = 0; ClearFields(); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 547)
            { MessageBox.Show("Cannot delete: linked to other records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _inAddMode = false; EnableFields(false); ClearFields(); _selectedRecordId = 0; }
        private void ClearFields() { txtCategoryCode.Clear(); txtCategoryName.Clear(); txtDescription.Clear(); }

        private void EnableFields(bool enable)
        {
            txtCategoryCode.Enabled = enable; txtCategoryName.Enabled = enable; txtDescription.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
