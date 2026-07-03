using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class FinePaymentsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public FinePaymentsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvFines.AutoGenerateColumns = false;
            colFineId.Name = "FineId"; colFineId.DataPropertyName = "FineId"; colFineId.Visible = false;
            colReturnId.Name = "ReturnId"; colReturnId.DataPropertyName = "ReturnId"; colReturnId.Visible = false;
            colStudent.Name = "Student"; colStudent.DataPropertyName = "Student";
            colAmount.Name = "Amount"; colAmount.DataPropertyName = "Amount";
            colPaymentDate.Name = "PaymentDate"; colPaymentDate.DataPropertyName = "PaymentDate";
            colPaymentMode.Name = "PaymentMode"; colPaymentMode.DataPropertyName = "PaymentMode";
            txtAmount.KeyPress += Theme.Decimal_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Student Name or Payment Mode", LoadData);
            Theme.StyleDGV(dgvFines);
            Theme.SetupSNColumn(dgvFines);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += FinePaymentsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvFines.SelectionChanged += DgvFines_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void FinePaymentsForm_Load(object? sender, EventArgs e) { LoadData(); dgvFines.ClearSelection(); _loading = false; }

        private void LoadReturns()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
            using var da = new SqlDataAdapter(
                @"SELECT rt.ReturnId,
                         it.IssueNumber + ' - ' + s.FirstName + ' ' + s.LastName + ' - $' + CAST(rt.FineAmount AS NVARCHAR) AS Display
                  FROM ReturnTransactions rt
                  JOIN IssueTransactions it ON rt.IssueId = it.IssueId
                  JOIN Students s ON it.StudentId = s.StudentId
                  WHERE rt.FineAmount > 0 AND rt.FinePaid = 0
                  ORDER BY it.IssueNumber", conn);
                var dt = new DataTable(); da.Fill(dt);
                cboReturn.DisplayMember = "Display"; cboReturn.ValueMember = "ReturnId"; cboReturn.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading returns: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT fp.FineId, fp.ReturnId,
                                   s.FirstName + ' ' + s.LastName AS Student,
                                   fp.Amount, CONVERT(NVARCHAR(10), fp.PaymentDate, 103) AS PaymentDate,
                                   fp.PaymentMode
                            FROM FinePayments fp
                            JOIN ReturnTransactions rt ON fp.ReturnId = rt.ReturnId
                            JOIN IssueTransactions it ON rt.IssueId = it.IssueId
                            JOIN Students s ON it.StudentId = s.StudentId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE s.FirstName LIKE @s OR s.LastName LIKE @s OR fp.PaymentMode LIKE @s";
                sql += " ORDER BY fp.PaymentDate DESC";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvFines.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvFines_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvFines.CurrentRow == null) return;
            LoadReturns();
            var row = dgvFines.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["FineId"].Value);
            txtAmount.Text = row.Cells["Amount"].Value?.ToString();
            cboPaymentMode.Text = row.Cells["PaymentMode"].Value?.ToString();
            LoadFullFine(_editingId);
        }

        private void LoadFullFine(int fineId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT ReturnId, PaymentDate, Remarks FROM FinePayments WHERE FineId=@id", conn);
                cmd.Parameters.AddWithValue("@id", fineId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    if (r["ReturnId"] != DBNull.Value) cboReturn.SelectedValue = r["ReturnId"];
                    dtpPaymentDate.Value = r["PaymentDate"] is DateTime pd ? pd : DateTime.Now;
                    txtRemarks.Text = r["Remarks"]?.ToString();
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true);
            LoadReturns(); dtpPaymentDate.Value = DateTime.Now; cboPaymentMode.SelectedIndex = 0;
            txtAmount.Focus();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboReturn.SelectedValue == null || string.IsNullOrWhiteSpace(txtAmount.Text))
            { MessageBox.Show("Return Transaction and Amount are required.", "Validation"); return; }
            var amount = txtAmount.Text.Trim();
            if (!decimal.TryParse(amount, out decimal av) || av <= 0)
            { MessageBox.Show("Amount must be a valid positive number.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO FinePayments (ReturnId, Amount, PaymentDate, PaymentMode, ReceivedByUserId, Remarks)
                          VALUES (@r, @a, @pd, @pm, 1, @rem)", conn);
                    SetFineParams(cmd);
                    cmd.ExecuteNonQuery();
                    using var upd = new SqlCommand("UPDATE ReturnTransactions SET FinePaid=1 WHERE ReturnId=@r", conn);
                    upd.Parameters.AddWithValue("@r", cboReturn.SelectedValue);
                    upd.ExecuteNonQuery();
                    tsslStatus.Text = "Payment recorded.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE FinePayments SET ReturnId=@r, Amount=@a, PaymentDate=@pd,
                           PaymentMode=@pm, Remarks=@rem WHERE FineId=@id", conn);
                    SetFineParams(cmd);
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void SetFineParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@r", cboReturn.SelectedValue);
            cmd.Parameters.AddWithValue("@a", DatabaseHelper.ParseDecimalOrNull(txtAmount.Text));
            cmd.Parameters.AddWithValue("@pd", dtpPaymentDate.Value);
            cmd.Parameters.AddWithValue("@pm", cboPaymentMode.SelectedItem?.ToString() ?? "Cash");
            cmd.Parameters.AddWithValue("@rem", DatabaseHelper.NullIfEmpty(txtRemarks.Text));
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this fine payment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM FinePayments WHERE FineId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _editingId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _editingId = 0; ClearFields(); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _isAdding = false; EnableFields(false); ClearFields(); _editingId = 0; }

        private void ClearFields() { txtAmount.Clear(); txtRemarks.Clear(); }

        private void EnableFields(bool enable)
        {
            cboReturn.Enabled = enable; txtAmount.Enabled = enable; dtpPaymentDate.Enabled = enable;
            cboPaymentMode.Enabled = enable; txtRemarks.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }


    }
}
