using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class ReturnTransactionsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public ReturnTransactionsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvReturns.AutoGenerateColumns = false;
            colReturnId.Name = "ReturnId"; colReturnId.DataPropertyName = "ReturnId"; colReturnId.Visible = false;
            colIssueNumber.Name = "IssueNumber"; colIssueNumber.DataPropertyName = "IssueNumber";
            colStudent.Name = "Student"; colStudent.DataPropertyName = "Student";
            colBook.Name = "Book"; colBook.DataPropertyName = "Book";
            colReturnDate.Name = "ReturnDate"; colReturnDate.DataPropertyName = "ReturnDate";
            colFineAmount.Name = "FineAmount"; colFineAmount.DataPropertyName = "FineAmount";
            colFinePaid.Name = "FinePaid"; colFinePaid.DataPropertyName = "FinePaid";
            txtFineAmount.KeyPress += Theme.Decimal_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Issue No, Student or Book Title", LoadData);
            Theme.StyleDGV(dgvReturns);
            Theme.SetupSNColumn(dgvReturns);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += ReturnTransactionsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvReturns.SelectionChanged += DgvReturns_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void ReturnTransactionsForm_Load(object? sender, EventArgs e) { LoadData(); dgvReturns.ClearSelection(); _loading = false; }

        private void LoadIssues()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var da = new SqlDataAdapter(
                    @"SELECT it.IssueId, it.IssueNumber + ' - ' + s.FirstName + ' ' + s.LastName + ' - ' + b.Title AS Display
                      FROM IssueTransactions it
                      JOIN Students s ON it.StudentId = s.StudentId
                      JOIN BookCopies c ON it.CopyId = c.CopyId
                      JOIN Books b ON c.BookId = b.BookId
                      WHERE it.Status IN ('Issued','Overdue')
                      ORDER BY it.IssueNumber", conn);
                var dt = new DataTable(); da.Fill(dt);
                cboIssue.DisplayMember = "Display"; cboIssue.ValueMember = "IssueId"; cboIssue.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading issues: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT rt.ReturnId, it.IssueNumber,
                                   s.FirstName + ' ' + s.LastName AS Student,
                                   b.Title AS Book,
                                   CONVERT(NVARCHAR(10), rt.ReturnDate, 103) AS ReturnDate,
                                   rt.FineAmount, rt.FinePaid
                            FROM ReturnTransactions rt
                            JOIN IssueTransactions it ON rt.IssueId = it.IssueId
                            JOIN Students s ON it.StudentId = s.StudentId
                            JOIN BookCopies c ON it.CopyId = c.CopyId
                            JOIN Books b ON c.BookId = b.BookId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE it.IssueNumber LIKE @s OR s.FirstName LIKE @s OR s.LastName LIKE @s OR b.Title LIKE @s";
                sql += " ORDER BY rt.ReturnDate DESC";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvReturns.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvReturns_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvReturns.CurrentRow == null) return;
            LoadIssues();
            var row = dgvReturns.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["ReturnId"].Value);
            txtFineAmount.Text = row.Cells["FineAmount"].Value?.ToString();
            var fp = row.Cells["FinePaid"].Value; chkFinePaid.Checked = fp is bool b ? b : fp?.ToString() == "1";
            LoadFullReturn(_editingId);
        }

        private void LoadFullReturn(int returnId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT IssueId, ReturnDate, Remarks FROM ReturnTransactions WHERE ReturnId=@id", conn);
                cmd.Parameters.AddWithValue("@id", returnId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    if (r["IssueId"] != DBNull.Value) cboIssue.SelectedValue = r["IssueId"];
                    dtpReturnDate.Value = r["ReturnDate"] is DateTime rd ? rd : DateTime.Now;
                    txtRemarks.Text = r["Remarks"]?.ToString();
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true);
            LoadIssues(); dtpReturnDate.Value = DateTime.Now;
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboIssue.SelectedValue == null)
            { MessageBox.Show("Issue Transaction is required.", "Validation"); return; }
            var fine = txtFineAmount.Text.Trim();
            if (!string.IsNullOrWhiteSpace(fine) && (!decimal.TryParse(fine, out decimal fv) || fv < 0))
            { MessageBox.Show("Fine Amount must be a valid non-negative number.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using (var chk = new SqlCommand("SELECT Status FROM IssueTransactions WHERE IssueId=@i", conn))
                    {
                        chk.Parameters.AddWithValue("@i", cboIssue.SelectedValue);
                        var status = chk.ExecuteScalar()?.ToString();
                        if (status != "Issued" && status != "Overdue")
                        {
                            MessageBox.Show("This book has already been returned and cannot be returned again.", "Already Returned", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    using var cmd = new SqlCommand(
                        @"INSERT INTO ReturnTransactions (IssueId, ReturnDate, ReceivedByUserId, FineAmount, FinePaid, Remarks)
                          VALUES (@i, @rd, 1, @f, @fp, @r)", conn);
                    SetReturnParams(cmd);
                    cmd.ExecuteNonQuery();
                    using var upd = new SqlCommand("UPDATE IssueTransactions SET Status='Returned' WHERE IssueId=@i", conn);
                    upd.Parameters.AddWithValue("@i", cboIssue.SelectedValue);
                    upd.ExecuteNonQuery();
                    using var upd2 = new SqlCommand(
                        @"UPDATE bc SET bc.Status='Available'
                          FROM BookCopies bc
                          JOIN IssueTransactions it ON bc.CopyId = it.CopyId
                          WHERE it.IssueId=@i", conn);
                    upd2.Parameters.AddWithValue("@i", cboIssue.SelectedValue);
                    upd2.ExecuteNonQuery();
                    tsslStatus.Text = "Return recorded.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE ReturnTransactions SET IssueId=@i, ReturnDate=@rd,
                           FineAmount=@f, FinePaid=@fp, Remarks=@r WHERE ReturnId=@id", conn);
                    SetReturnParams(cmd);
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData(); LoadIssues();
            }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void SetReturnParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@i", cboIssue.SelectedValue);
            cmd.Parameters.AddWithValue("@rd", dtpReturnDate.Value);
            cmd.Parameters.AddWithValue("@f", DatabaseHelper.ParseDecimalOrNull(txtFineAmount.Text));
            cmd.Parameters.AddWithValue("@fp", chkFinePaid.Checked);
            cmd.Parameters.AddWithValue("@r", DatabaseHelper.NullIfEmpty(txtRemarks.Text));
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this return transaction?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM ReturnTransactions WHERE ReturnId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _editingId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _editingId = 0; ClearFields(); LoadData(); LoadIssues();
            }
            catch (SqlException ex) when (ex.Number == 547)
            { MessageBox.Show("Cannot delete: linked to other records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _isAdding = false; EnableFields(false); ClearFields(); _editingId = 0; }

        private void ClearFields() { txtFineAmount.Clear(); txtRemarks.Clear(); chkFinePaid.Checked = false; }

        private void EnableFields(bool enable)
        {
            cboIssue.Enabled = enable; dtpReturnDate.Enabled = enable;
            txtFineAmount.Enabled = enable; chkFinePaid.Enabled = enable; txtRemarks.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }


    }
}
