using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class IssueTransactionsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public IssueTransactionsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvIssues.AutoGenerateColumns = false;
            colIssueId.Name = "IssueId"; colIssueId.DataPropertyName = "IssueId"; colIssueId.Visible = false;
            colIssueNumber.Name = "IssueNumber"; colIssueNumber.DataPropertyName = "IssueNumber";
            colStudent.Name = "Student"; colStudent.DataPropertyName = "Student";
            colBook.Name = "Book"; colBook.DataPropertyName = "Book";
            colIssueDate.Name = "IssueDate"; colIssueDate.DataPropertyName = "IssueDate";
            colDueDate.Name = "DueDate"; colDueDate.DataPropertyName = "DueDate";
            colStatus.Name = "Status"; colStatus.DataPropertyName = "Status";
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Issue No, Student or Book Title", LoadData);
            Theme.StyleDGV(dgvIssues);
            Theme.SetupSNColumn(dgvIssues);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += IssueTransactionsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvIssues.SelectionChanged += DgvIssues_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void IssueTransactionsForm_Load(object? sender, EventArgs e) { LoadData(); dgvIssues.ClearSelection(); _loading = false; }

        private void LoadLookups()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using (var da = new SqlDataAdapter(
                    "SELECT StudentId, StudentCode + ' - ' + FirstName + ' ' + LastName AS Display FROM Students WHERE IsActive=1 ORDER BY FirstName", conn))
                { var dt = new DataTable(); da.Fill(dt); cboStudent.DisplayMember = "Display"; cboStudent.ValueMember = "StudentId"; cboStudent.DataSource = dt; }

                using (var da = new SqlDataAdapter(
                    @"SELECT c.CopyId, c.AccessionNumber + ' - ' + b.Title AS Display
                      FROM BookCopies c JOIN Books b ON c.BookId = b.BookId
                      WHERE c.Status = 'Available' ORDER BY b.Title", conn))
                { var dt = new DataTable(); da.Fill(dt); cboCopy.DisplayMember = "Display"; cboCopy.ValueMember = "CopyId"; cboCopy.DataSource = dt; }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lookups: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT it.IssueId, it.IssueNumber,
                                   s.FirstName + ' ' + s.LastName AS Student,
                                   b.Title AS Book,
                                   CONVERT(NVARCHAR(10), it.IssueDate, 103) AS IssueDate,
                                   CONVERT(NVARCHAR(10), it.DueDate, 103) AS DueDate,
                                   it.Status
                            FROM IssueTransactions it
                            JOIN Students s ON it.StudentId = s.StudentId
                            JOIN BookCopies c ON it.CopyId = c.CopyId
                            JOIN Books b ON c.BookId = b.BookId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE it.IssueNumber LIKE @s OR s.FirstName LIKE @s OR s.LastName LIKE @s OR b.Title LIKE @s";
                sql += " ORDER BY it.IssueDate DESC";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvIssues.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvIssues_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvIssues.CurrentRow == null) return;
            LoadLookups();
            var row = dgvIssues.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["IssueId"].Value);
            txtIssueNumber.Text = row.Cells["IssueNumber"].Value?.ToString();
            cboStatus.Text = row.Cells["Status"].Value?.ToString();
            LoadFullIssue(_editingId);
        }

        private void LoadFullIssue(int issueId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"SELECT StudentId, CopyId, IssueDate, DueDate, Remarks FROM IssueTransactions WHERE IssueId=@id", conn);
                cmd.Parameters.AddWithValue("@id", issueId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    if (r["StudentId"] != DBNull.Value) cboStudent.SelectedValue = r["StudentId"];
                    if (r["CopyId"] != DBNull.Value) cboCopy.SelectedValue = r["CopyId"];
                    dtpIssueDate.Value = r["IssueDate"] is DateTime id ? id : DateTime.Now;
                    dtpDueDate.Value = r["DueDate"] is DateTime dd ? dd : DateTime.Now.AddDays(14);
                    txtRemarks.Text = r["Remarks"]?.ToString();
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true);
            LoadLookups(); dtpIssueDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14);
            txtIssueNumber.Focus();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtIssueNumber.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var issueNo = txtIssueNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(issueNo) || cboStudent.SelectedValue == null || cboCopy.SelectedValue == null)
            { MessageBox.Show("Issue Number, Student, and Book Copy are required.", "Validation"); return; }
            if (issueNo.Length > 50) { MessageBox.Show("Issue Number cannot exceed 50 characters.", "Validation"); return; }
            if (dtpDueDate.Value.Date < dtpIssueDate.Value.Date)
            { MessageBox.Show("Due Date cannot be earlier than Issue Date.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using (var chkBook = new SqlCommand(@"
                        SELECT COUNT(*) FROM IssueTransactions it
                        JOIN BookCopies bc ON it.CopyId = bc.CopyId
                        WHERE it.StudentId = @s AND bc.BookId = (SELECT BookId FROM BookCopies WHERE CopyId = @c)
                          AND it.Status IN ('Issued','Overdue')", conn))
                    {
                        chkBook.Parameters.AddWithValue("@s", cboStudent.SelectedValue);
                        chkBook.Parameters.AddWithValue("@c", cboCopy.SelectedValue);
                        if ((int)chkBook.ExecuteScalar()! > 0)
                        {
                            MessageBox.Show("This student already has an active issue for this book.", "Validation"); return;
                        }
                    }
                    using (var chk = new SqlCommand("SELECT Status FROM BookCopies WHERE CopyId=@c", conn))
                    {
                        chk.Parameters.AddWithValue("@c", cboCopy.SelectedValue);
                        var status = chk.ExecuteScalar()?.ToString();
                        if (status != "Available")
                        {
                            MessageBox.Show("This book copy is already issued and cannot be issued again.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    using var cmd = new SqlCommand(
                        @"INSERT INTO IssueTransactions (IssueNumber, StudentId, CopyId, IssueDate, DueDate, IssuedByUserId, Status, Remarks)
                          VALUES (@n, @s, @c, @id, @dd, 1, @st, @r)", conn);
                    SetIssueParams(cmd);
                    cmd.ExecuteNonQuery();
                    using var upd = new SqlCommand("UPDATE BookCopies SET Status='Issued' WHERE CopyId=@c", conn);
                    upd.Parameters.AddWithValue("@c", cboCopy.SelectedValue);
                    upd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE IssueTransactions SET IssueNumber=@n, StudentId=@s, CopyId=@c,
                           IssueDate=@id, DueDate=@dd, Status=@st, Remarks=@r WHERE IssueId=@iid", conn);
                    SetIssueParams(cmd);
                    cmd.Parameters.AddWithValue("@iid", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData(); LoadLookups();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Issue Number. Please use a unique number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void SetIssueParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@n", txtIssueNumber.Text.Trim());
            cmd.Parameters.AddWithValue("@s", cboStudent.SelectedValue);
            cmd.Parameters.AddWithValue("@c", cboCopy.SelectedValue);
            cmd.Parameters.AddWithValue("@id", dtpIssueDate.Value);
            cmd.Parameters.AddWithValue("@dd", dtpDueDate.Value);
            cmd.Parameters.AddWithValue("@st", cboStatus.SelectedItem?.ToString() ?? "Issued");
            cmd.Parameters.AddWithValue("@r", DatabaseHelper.NullIfEmpty(txtRemarks.Text));
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this issue transaction?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM IssueTransactions WHERE IssueId=@id", conn);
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
            txtIssueNumber.Clear(); txtRemarks.Clear();
            dtpIssueDate.Value = DateTime.Now; dtpDueDate.Value = DateTime.Now.AddDays(14);
            cboStatus.SelectedIndex = 0;
        }

        private void EnableFields(bool enable)
        {
            txtIssueNumber.Enabled = enable; cboStudent.Enabled = enable; cboCopy.Enabled = enable;
            dtpIssueDate.Enabled = enable; dtpDueDate.Enabled = enable;
            cboStatus.Enabled = enable; txtRemarks.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
