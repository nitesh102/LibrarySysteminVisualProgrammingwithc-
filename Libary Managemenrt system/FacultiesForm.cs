using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class FacultiesForm : Form
    {
        private bool _newRecord = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public FacultiesForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvFaculties.AutoGenerateColumns = false;
            colFacultyId.Name = "FacultyId"; colFacultyId.DataPropertyName = "FacultyId"; colFacultyId.Visible = false;
            colFacultyCode.Name = "FacultyCode"; colFacultyCode.DataPropertyName = "FacultyCode";
            colFacultyName.Name = "FacultyName"; colFacultyName.DataPropertyName = "FacultyName";
            colDescription.Name = "Description"; colDescription.DataPropertyName = "Description";

            Theme.SetupSearch(txtSearch, btnSearch, "Search by Faculty Name or Code", LoadData);
            Theme.StyleDGV(dgvFaculties);
            Theme.SetupSNColumn(dgvFaculties);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += FacultiesForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvFaculties.SelectionChanged += DgvFaculties_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void FacultiesForm_Load(object? sender, EventArgs e) { LoadData(); dgvFaculties.ClearSelection(); _loading = false; }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT FacultyId, FacultyCode, FacultyName, Description FROM Faculties";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE FacultyCode LIKE @s OR FacultyName LIKE @s";
                sql += " ORDER BY FacultyName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvFaculties.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvFaculties_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvFaculties.CurrentRow == null) return;
            var row = dgvFaculties.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["FacultyId"].Value);
            txtFacultyCode.Text = row.Cells["FacultyCode"].Value?.ToString();
            txtFacultyName.Text = row.Cells["FacultyName"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            _newRecord = true;
            _editingId = 0;
            _isAdding = true;
            ClearFields();
            EnableFields(true);
            txtFacultyCode.Focus();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _newRecord = false;
            _isAdding = false;
            EnableFields(true);
            txtFacultyCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtFacultyCode.Text.Trim();
            var name = txtFacultyName.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Faculty Code and Name are required.", "Validation"); return;
            }
            if (code.Length > 20) { MessageBox.Show("Faculty Code cannot exceed 20 characters.", "Validation"); return; }
            if (name.Length > 100) { MessageBox.Show("Faculty Name cannot exceed 100 characters.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_newRecord)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO Faculties (FacultyCode, FacultyName, Description) VALUES (@c, @n, @d)", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        "UPDATE Faculties SET FacultyCode=@c, FacultyName=@n, Description=@d WHERE FacultyId=@id", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false;
                EnableFields(false);
                LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Duplicate Faculty Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this faculty?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Faculties WHERE FacultyId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _editingId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _editingId = 0;
                ClearFields();
                LoadData();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Cannot delete: linked to other records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            _isAdding = false;
            EnableFields(false);
            ClearFields();
            _editingId = 0;
        }

        private void ClearFields()
        {
            txtFacultyCode.Clear();
            txtFacultyName.Clear();
            txtDescription.Clear();
        }

        private void EnableFields(bool enable)
        {
            txtFacultyCode.Enabled = enable;
            txtFacultyName.Enabled = enable;
            txtDescription.Enabled = enable;
            btnSave.Enabled = enable;
            btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable;
            btnEdit.Enabled = !enable;
            btnDelete.Enabled = !enable;
        }
    }
}
