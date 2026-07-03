using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class BookCopiesForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public BookCopiesForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvBookCopies.AutoGenerateColumns = false;
            colCopyId.Name = "CopyId"; colCopyId.DataPropertyName = "CopyId"; colCopyId.Visible = false;
            colAccessionNumber.Name = "AccessionNumber"; colAccessionNumber.DataPropertyName = "AccessionNumber";
            colBarcode.Name = "Barcode"; colBarcode.DataPropertyName = "Barcode";
            colBookTitle.Name = "BookTitle"; colBookTitle.DataPropertyName = "BookTitle";
            colStatus.Name = "Status"; colStatus.DataPropertyName = "Status";
            colShelfLocation.Name = "ShelfLocation"; colShelfLocation.DataPropertyName = "ShelfLocation";
            txtPrice.KeyPress += Theme.Decimal_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Accession No, Barcode or Book Title", LoadData);
            Theme.StyleDGV(dgvBookCopies);
            Theme.SetupSNColumn(dgvBookCopies);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += BookCopiesForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvBookCopies.SelectionChanged += DgvBookCopies_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BookCopiesForm_Load(object? sender, EventArgs e) { LoadData(); dgvBookCopies.ClearSelection(); _loading = false; }

        private void LoadBooks()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var da = new SqlDataAdapter("SELECT BookId, Title FROM Books ORDER BY Title", conn);
                var dt = new DataTable(); da.Fill(dt);
                cboBook.DisplayMember = "Title"; cboBook.ValueMember = "BookId"; cboBook.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT c.CopyId, c.AccessionNumber, c.Barcode, b.Title AS BookTitle, c.Status, c.ShelfLocation
                            FROM BookCopies c JOIN Books b ON c.BookId = b.BookId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE c.AccessionNumber LIKE @s OR c.Barcode LIKE @s OR b.Title LIKE @s";
                sql += " ORDER BY c.AccessionNumber";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvBookCopies.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvBookCopies_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvBookCopies.CurrentRow == null) return;
            LoadBooks();
            var row = dgvBookCopies.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["CopyId"].Value);
            txtAccessionNumber.Text = row.Cells["AccessionNumber"].Value?.ToString();
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            txtShelfLocation.Text = row.Cells["ShelfLocation"].Value?.ToString();
            cboStatus.Text = row.Cells["Status"].Value?.ToString();
            LoadFullCopy(_editingId);
        }

        private void LoadFullCopy(int copyId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT BookId, PurchaseDate, Price FROM BookCopies WHERE CopyId=@id", conn);
                cmd.Parameters.AddWithValue("@id", copyId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    if (r["BookId"] != DBNull.Value) cboBook.SelectedValue = r["BookId"];
                    dtpPurchaseDate.Value = r["PurchaseDate"] is DateTime pd ? pd : DateTime.Today;
                    txtPrice.Text = r["Price"]?.ToString();
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true); LoadBooks(); txtAccessionNumber.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtAccessionNumber.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var acc = txtAccessionNumber.Text.Trim();
            var barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrWhiteSpace(acc) || string.IsNullOrWhiteSpace(barcode) || cboBook.SelectedValue == null)
            { MessageBox.Show("Accession Number, Barcode, and Book are required.", "Validation"); return; }
            if (acc.Length > 50) { MessageBox.Show("Accession Number cannot exceed 50 characters.", "Validation"); return; }
            if (barcode.Length > 50) { MessageBox.Show("Barcode cannot exceed 50 characters.", "Validation"); return; }
            var price = txtPrice.Text.Trim();
            if (!string.IsNullOrWhiteSpace(price) && (!decimal.TryParse(price, out decimal pv) || pv < 0))
            { MessageBox.Show("Price must be a valid non-negative number.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO BookCopies (BookId, AccessionNumber, Barcode, ShelfLocation, Status, PurchaseDate, Price)
                          VALUES (@b, @a, @r, @s, @st, @pd, @p)", conn);
                    SetCopyParams(cmd);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE BookCopies SET BookId=@b, AccessionNumber=@a, Barcode=@r, ShelfLocation=@s,
                           Status=@st, PurchaseDate=@pd, Price=@p WHERE CopyId=@id", conn);
                    SetCopyParams(cmd);
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Accession Number or Barcode. Please use unique values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void SetCopyParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@b", cboBook.SelectedValue);
            cmd.Parameters.AddWithValue("@a", txtAccessionNumber.Text.Trim());
            cmd.Parameters.AddWithValue("@r", txtBarcode.Text.Trim());
            cmd.Parameters.AddWithValue("@s", DatabaseHelper.NullIfEmpty(txtShelfLocation.Text));
            cmd.Parameters.AddWithValue("@st", cboStatus.SelectedItem?.ToString() ?? "Available");
            cmd.Parameters.AddWithValue("@pd", dtpPurchaseDate.Value.Date);
            cmd.Parameters.AddWithValue("@p", DatabaseHelper.ParseDecimalOrNull(txtPrice.Text));
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this copy?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM BookCopies WHERE CopyId=@id", conn);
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
            txtAccessionNumber.Clear(); txtBarcode.Clear(); txtShelfLocation.Clear();
            txtPrice.Clear(); cboStatus.SelectedIndex = 0; dtpPurchaseDate.Value = DateTime.Today;
        }

        private void EnableFields(bool enable)
        {
            txtAccessionNumber.Enabled = enable; txtBarcode.Enabled = enable; txtShelfLocation.Enabled = enable;
            cboBook.Enabled = enable; cboStatus.Enabled = enable; dtpPurchaseDate.Enabled = enable; txtPrice.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }


    }
}
