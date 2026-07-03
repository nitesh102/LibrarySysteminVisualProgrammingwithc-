using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class BatchesForm : Form
    {
        private bool _addingNew = true;
        private int _currentId;
        private bool _editingMode;
        private bool _loading = true;

        public BatchesForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvBatches.AutoGenerateColumns = false;
            colBatchId.Name = "BatchId"; colBatchId.DataPropertyName = "BatchId"; colBatchId.Visible = false;
            colBatchCode.Name = "BatchCode"; colBatchCode.DataPropertyName = "BatchCode";
            colBatchName.Name = "BatchName"; colBatchName.DataPropertyName = "BatchName";
            colFacultyName.Name = "FacultyName"; colFacultyName.DataPropertyName = "FacultyName";
            colStartYear.Name = "StartYear"; colStartYear.DataPropertyName = "StartYear";
            colEndYear.Name = "EndYear"; colEndYear.DataPropertyName = "EndYear";

            txtStartYear.KeyPress += Theme.DigitsOnly_KeyPress;
            txtEndYear.KeyPress += Theme.DigitsOnly_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Batch Name, Code or Faculty", LoadData);
            Theme.StyleDGV(dgvBatches);
            Theme.SetupSNColumn(dgvBatches);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += BatchesForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvBatches.SelectionChanged += DgvBatches_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BatchesForm_Load(object? sender, EventArgs e) { LoadData(); dgvBatches.ClearSelection(); _loading = false; }

        private void LoadFaculties()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("SELECT FacultyId, FacultyName FROM Faculties ORDER BY FacultyName", conn);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                cboFaculty.DisplayMember = "FacultyName";
                cboFaculty.ValueMember = "FacultyId";
                cboFaculty.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading faculties: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT b.BatchId, b.BatchCode, b.BatchName, f.FacultyName, b.StartYear, b.EndYear, b.FacultyId
                            FROM Batches b JOIN Faculties f ON b.FacultyId = f.FacultyId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE b.BatchCode LIKE @s OR b.BatchName LIKE @s OR f.FacultyName LIKE @s";
                sql += " ORDER BY b.BatchName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvBatches.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvBatches_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_editingMode || dgvBatches.CurrentRow == null) return;
            LoadFaculties();
            var row = dgvBatches.CurrentRow;
            _currentId = Convert.ToInt32(row.Cells["BatchId"].Value);
            txtBatchCode.Text = row.Cells["BatchCode"].Value?.ToString();
            txtBatchName.Text = row.Cells["BatchName"].Value?.ToString();
            if (row.DataBoundItem is DataRowView drv && drv["FacultyId"] != null && int.TryParse(drv["FacultyId"].ToString(), out int fid))
                cboFaculty.SelectedValue = fid;
            txtStartYear.Text = row.Cells["StartYear"].Value?.ToString();
            txtEndYear.Text = row.Cells["EndYear"].Value?.ToString();
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _addingNew = true; _editingMode = true; _currentId = 0; ClearFields(); EnableFields(true); LoadFaculties(); txtBatchCode.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_currentId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _addingNew = false; _editingMode = false; EnableFields(true); txtBatchCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtBatchCode.Text.Trim();
            var name = txtBatchName.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || cboFaculty.SelectedValue == null)
            { MessageBox.Show("Batch Code, Name, and Faculty are required.", "Validation"); return; }
            if (code.Length > 20) { MessageBox.Show("Batch Code cannot exceed 20 characters.", "Validation"); return; }
            if (name.Length > 100) { MessageBox.Show("Batch Name cannot exceed 100 characters.", "Validation"); return; }
            var sy = txtStartYear.Text.Trim();
            var ey = txtEndYear.Text.Trim();
            if (!string.IsNullOrWhiteSpace(sy) && !Theme.IsValidYear(sy, out _))
            { MessageBox.Show("Start Year must be a valid year (1900-2100).", "Validation"); return; }
            if (!string.IsNullOrWhiteSpace(ey) && !Theme.IsValidYear(ey, out _))
            { MessageBox.Show("End Year must be a valid year (1900-2100).", "Validation"); return; }
            if (!string.IsNullOrWhiteSpace(sy) && !string.IsNullOrWhiteSpace(ey) &&
                int.TryParse(sy, out int syi) && int.TryParse(ey, out int eyi) && syi > eyi)
            { MessageBox.Show("Start Year cannot be later than End Year.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_addingNew)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO Batches (BatchCode, BatchName, FacultyId, StartYear, EndYear) VALUES (@c, @n, @f, @s, @e)", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@f", cboFaculty.SelectedValue);
                    cmd.Parameters.AddWithValue("@s", DatabaseHelper.ParseIntOrNull(sy));
                    cmd.Parameters.AddWithValue("@e", DatabaseHelper.ParseIntOrNull(ey));
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        "UPDATE Batches SET BatchCode=@c, BatchName=@n, FacultyId=@f, StartYear=@s, EndYear=@e WHERE BatchId=@id", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@f", cboFaculty.SelectedValue);
                    cmd.Parameters.AddWithValue("@s", DatabaseHelper.ParseIntOrNull(sy));
                    cmd.Parameters.AddWithValue("@e", DatabaseHelper.ParseIntOrNull(ey));
                    cmd.Parameters.AddWithValue("@id", _currentId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _editingMode = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Batch Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_currentId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this batch?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Batches WHERE BatchId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _currentId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _currentId = 0; ClearFields(); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 547)
            { MessageBox.Show("Cannot delete: linked to other records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _editingMode = false; EnableFields(false); ClearFields(); _currentId = 0; }

        private void ClearFields() { txtBatchCode.Clear(); txtBatchName.Clear(); txtStartYear.Clear(); txtEndYear.Clear(); if (cboFaculty.Items.Count > 0) cboFaculty.SelectedIndex = -1; }

        private void EnableFields(bool enable)
        {
            txtBatchCode.Enabled = enable; txtBatchName.Enabled = enable; cboFaculty.Enabled = enable;
            txtStartYear.Enabled = enable; txtEndYear.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }


    }
}
