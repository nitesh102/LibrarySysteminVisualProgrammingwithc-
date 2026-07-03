using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class ReservationsForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public ReservationsForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvReservations.AutoGenerateColumns = false;
            colReservationId.Name = "ReservationId"; colReservationId.DataPropertyName = "ReservationId"; colReservationId.Visible = false;
            colStudent.Name = "Student"; colStudent.DataPropertyName = "Student";
            colBook.Name = "Book"; colBook.DataPropertyName = "Book";
            colReservationDate.Name = "ReservationDate"; colReservationDate.DataPropertyName = "ReservationDate";
            colExpiryDate.Name = "ExpiryDate"; colExpiryDate.DataPropertyName = "ExpiryDate";
            colStatus.Name = "Status"; colStatus.DataPropertyName = "Status";
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Student, Book Title or Status", LoadData);
            Theme.StyleDGV(dgvReservations);
            Theme.SetupSNColumn(dgvReservations);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += ReservationsForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvReservations.SelectionChanged += DgvReservations_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void ReservationsForm_Load(object? sender, EventArgs e) { LoadData(); dgvReservations.ClearSelection(); _loading = false; }

        private void LoadLookups()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using (var da = new SqlDataAdapter(
                    "SELECT StudentId, StudentCode + ' - ' + FirstName + ' ' + LastName AS Display FROM Students WHERE IsActive=1 ORDER BY FirstName", conn))
                { var dt = new DataTable(); da.Fill(dt); cboStudent.DisplayMember = "Display"; cboStudent.ValueMember = "StudentId"; cboStudent.DataSource = dt; }

                using (var da = new SqlDataAdapter("SELECT BookId, Title FROM Books ORDER BY Title", conn))
                { var dt = new DataTable(); da.Fill(dt); cboBook.DisplayMember = "Title"; cboBook.ValueMember = "BookId"; cboBook.DataSource = dt; }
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
                var sql = @"SELECT r.ReservationId,
                                   s.FirstName + ' ' + s.LastName AS Student,
                                   b.Title AS Book,
                                   CONVERT(NVARCHAR(10), r.ReservationDate, 103) AS ReservationDate,
                                   CONVERT(NVARCHAR(10), r.ExpiryDate, 103) AS ExpiryDate,
                                   r.Status
                            FROM Reservations r
                            JOIN Students s ON r.StudentId = s.StudentId
                            JOIN Books b ON r.BookId = b.BookId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE s.FirstName LIKE @s OR s.LastName LIKE @s OR b.Title LIKE @s OR r.Status LIKE @s";
                sql += " ORDER BY r.ReservationDate DESC";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvReservations.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvReservations_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvReservations.CurrentRow == null) return;
            LoadLookups();
            var row = dgvReservations.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["ReservationId"].Value);
            cboStatus.Text = row.Cells["Status"].Value?.ToString();
            LoadFullReservation(_editingId);
        }

        private void LoadFullReservation(int reservationId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT StudentId, BookId, ReservationDate, ExpiryDate, Notes FROM Reservations WHERE ReservationId=@id", conn);
                cmd.Parameters.AddWithValue("@id", reservationId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    if (r["StudentId"] != DBNull.Value) cboStudent.SelectedValue = r["StudentId"];
                    if (r["BookId"] != DBNull.Value) cboBook.SelectedValue = r["BookId"];
                    dtpReservationDate.Value = r["ReservationDate"] is DateTime rd ? rd : DateTime.Now;
                    dtpExpiryDate.Value = r["ExpiryDate"] is DateTime ed ? ed : DateTime.Now.AddDays(7);
                    txtNotes.Text = r["Notes"]?.ToString();
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true);
            LoadLookups(); dtpReservationDate.Value = DateTime.Now;
            dtpExpiryDate.Value = DateTime.Now.AddDays(7);
            cboStudent.Focus();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboStudent.SelectedValue == null || cboBook.SelectedValue == null)
            { MessageBox.Show("Student and Book are required.", "Validation"); return; }
            if (dtpExpiryDate.Value.Date < dtpReservationDate.Value.Date)
            { MessageBox.Show("Expiry Date cannot be earlier than Reservation Date.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO Reservations (StudentId, BookId, ReservationDate, ExpiryDate, Status, Notes)
                          VALUES (@s, @b, @rd, @ed, @st, @n)", conn);
                    SetResParams(cmd);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE Reservations SET StudentId=@s, BookId=@b, ReservationDate=@rd,
                           ExpiryDate=@ed, Status=@st, Notes=@n WHERE ReservationId=@id", conn);
                    SetResParams(cmd);
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void SetResParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@s", cboStudent.SelectedValue);
            cmd.Parameters.AddWithValue("@b", cboBook.SelectedValue);
            cmd.Parameters.AddWithValue("@rd", dtpReservationDate.Value);
            cmd.Parameters.AddWithValue("@ed", (object)dtpExpiryDate.Value);
            cmd.Parameters.AddWithValue("@st", cboStatus.SelectedItem?.ToString() ?? "Active");
            cmd.Parameters.AddWithValue("@n", DatabaseHelper.NullIfEmpty(txtNotes.Text));
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this reservation?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Reservations WHERE ReservationId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _editingId);
                cmd.ExecuteNonQuery();
                tsslStatus.Text = "Record deleted.";
                _editingId = 0; ClearFields(); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e) { _isAdding = false; EnableFields(false); ClearFields(); _editingId = 0; }

        private void ClearFields() { txtNotes.Clear(); cboStatus.SelectedIndex = 0; }

        private void EnableFields(bool enable)
        {
            cboStudent.Enabled = enable; cboBook.Enabled = enable;
            dtpReservationDate.Enabled = enable; dtpExpiryDate.Enabled = enable;
            cboStatus.Enabled = enable; txtNotes.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
