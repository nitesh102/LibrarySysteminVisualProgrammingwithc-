using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class StudentsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public StudentsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvStudents.AutoGenerateColumns = false;
            colStudentId.Name = "StudentId"; colStudentId.DataPropertyName = "StudentId"; colStudentId.Visible = false;
            colStudentCode.Name = "StudentCode"; colStudentCode.DataPropertyName = "StudentCode";
            colRollNumber.Name = "RollNumber"; colRollNumber.DataPropertyName = "RollNumber";
            colFirstName.Name = "FirstName"; colFirstName.DataPropertyName = "FirstName";
            colLastName.Name = "LastName"; colLastName.DataPropertyName = "LastName";
            colFacultyName.Name = "FacultyName"; colFacultyName.DataPropertyName = "FacultyName";
            colBatchName.Name = "BatchName"; colBatchName.DataPropertyName = "BatchName";
            colIsActive.Name = "IsActive"; colIsActive.DataPropertyName = "IsActive";
            txtFirstName.KeyPress += Theme.Name_KeyPress;
            txtLastName.KeyPress += Theme.Name_KeyPress;
            txtPhone.KeyPress += Theme.DigitsOnly_KeyPress;
            txtPhone.MaxLength = 10;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Student Name, Code or Roll No", LoadData);
            Theme.StyleDGV(dgvStudents);
            Theme.SetupSNColumn(dgvStudents);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += StudentsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
            cboFaculty.SelectedIndexChanged += CboFaculty_SelectedIndexChanged;
        }

        private void StudentsForm_Load(object? sender, EventArgs e) { LoadData(); dgvStudents.ClearSelection(); _loading = false; }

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

        private void LoadBatches(int facultyId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("SELECT BatchId, BatchName FROM Batches WHERE FacultyId=@f ORDER BY BatchName", conn);
                cmd.Parameters.AddWithValue("@f", facultyId);
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                cboBatch.DisplayMember = "BatchName";
                cboBatch.ValueMember = "BatchId";
                cboBatch.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading batches: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CboFaculty_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboFaculty.SelectedValue is int fid)
                LoadBatches(fid);
        }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT s.StudentId, s.StudentCode, s.RollNumber, s.FirstName, s.LastName,
                                   f.FacultyName, b.BatchName, s.IsActive, s.Email, s.Phone, s.FacultyId, s.BatchId
                            FROM Students s
                            JOIN Faculties f ON s.FacultyId = f.FacultyId
                            JOIN Batches b ON s.BatchId = b.BatchId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE s.StudentCode LIKE @s OR s.RollNumber LIKE @s OR s.FirstName LIKE @s OR s.LastName LIKE @s";
                sql += " ORDER BY s.FirstName, s.LastName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvStudents.DataSource = dt;
                if (dgvStudents.Columns.Contains("FacultyId")) dgvStudents.Columns["FacultyId"]!.Visible = false;
                if (dgvStudents.Columns.Contains("BatchId")) dgvStudents.Columns["BatchId"]!.Visible = false;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvStudents_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvStudents.CurrentRow == null) return;
            LoadFaculties();
            var row = dgvStudents.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["StudentId"].Value);
            txtStudentCode.Text = row.Cells["StudentCode"].Value?.ToString();
            txtRollNumber.Text = row.Cells["RollNumber"].Value?.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            if (row.DataBoundItem is DataRowView drv)
            {
                txtEmail.Text = drv["Email"]?.ToString();
                txtPhone.Text = drv["Phone"]?.ToString();
                if (drv["FacultyId"] != null && int.TryParse(drv["FacultyId"].ToString(), out int fid))
                    cboFaculty.SelectedValue = fid;
                if (drv["BatchId"] != null && int.TryParse(drv["BatchId"].ToString(), out int bid))
                    cboBatch.SelectedValue = bid;
            }
            chkIsActive.Checked = row.Cells["IsActive"].Value is bool b && b;
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true); LoadFaculties(); txtStudentCode.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtStudentCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtStudentCode.Text.Trim();
            var roll = txtRollNumber.Text.Trim();
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            var email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(roll) ||
                string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last) ||
                cboFaculty.SelectedValue == null || cboBatch.SelectedValue == null)
            { MessageBox.Show("Code, Roll Number, Name, Faculty, and Batch are required.", "Validation"); return; }
            if (code.Length > 20) { MessageBox.Show("Student Code cannot exceed 20 characters.", "Validation"); return; }
            if (roll.Length > 20) { MessageBox.Show("Roll Number cannot exceed 20 characters.", "Validation"); return; }
            if (first.Length > 50) { MessageBox.Show("First Name cannot exceed 50 characters.", "Validation"); return; }
            if (last.Length > 50) { MessageBox.Show("Last Name cannot exceed 50 characters.", "Validation"); return; }
            if (!string.IsNullOrWhiteSpace(email) && !Theme.IsValidEmail(email))
            { MessageBox.Show("Invalid email format.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO Students (StudentCode, RollNumber, FirstName, LastName, Email, Phone, FacultyId, BatchId, IsActive)
                          VALUES (@c, @r, @f, @l, @e, @p, @fi, @bi, @a)", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@r", roll);
                    cmd.Parameters.AddWithValue("@f", first);
                    cmd.Parameters.AddWithValue("@l", last);
                    cmd.Parameters.AddWithValue("@e", DatabaseHelper.NullIfEmpty(email));
                    cmd.Parameters.AddWithValue("@p", DatabaseHelper.NullIfEmpty(txtPhone.Text));
                    cmd.Parameters.AddWithValue("@fi", cboFaculty.SelectedValue);
                    cmd.Parameters.AddWithValue("@bi", cboBatch.SelectedValue);
                    cmd.Parameters.AddWithValue("@a", chkIsActive.Checked);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE Students SET StudentCode=@c, RollNumber=@r, FirstName=@f, LastName=@l, Email=@e, Phone=@p,
                           FacultyId=@fi, BatchId=@bi, IsActive=@a WHERE StudentId=@id", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@r", roll);
                    cmd.Parameters.AddWithValue("@f", first);
                    cmd.Parameters.AddWithValue("@l", last);
                    cmd.Parameters.AddWithValue("@e", DatabaseHelper.NullIfEmpty(email));
                    cmd.Parameters.AddWithValue("@p", DatabaseHelper.NullIfEmpty(txtPhone.Text));
                    cmd.Parameters.AddWithValue("@fi", cboFaculty.SelectedValue);
                    cmd.Parameters.AddWithValue("@bi", cboBatch.SelectedValue);
                    cmd.Parameters.AddWithValue("@a", chkIsActive.Checked);
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Student Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Students WHERE StudentId=@id", conn);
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

        private void ClearFields()
        {
            txtStudentCode.Clear(); txtRollNumber.Clear(); txtFirstName.Clear(); txtLastName.Clear();
            txtEmail.Clear(); txtPhone.Clear(); chkIsActive.Checked = true;
            if (cboFaculty.Items.Count > 0) cboFaculty.SelectedIndex = -1;
            if (cboBatch.Items.Count > 0) cboBatch.SelectedIndex = -1;
        }

        private void EnableFields(bool enable)
        {
            txtStudentCode.Enabled = enable; txtRollNumber.Enabled = enable; txtFirstName.Enabled = enable;
            txtLastName.Enabled = enable; txtEmail.Enabled = enable; txtPhone.Enabled = enable;
            cboFaculty.Enabled = enable; cboBatch.Enabled = enable; chkIsActive.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
