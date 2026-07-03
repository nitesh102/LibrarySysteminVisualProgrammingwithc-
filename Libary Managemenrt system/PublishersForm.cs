using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class PublishersForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public PublishersForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvPublishers.AutoGenerateColumns = false;
            colPublisherId.Name = "PublisherId"; colPublisherId.DataPropertyName = "PublisherId"; colPublisherId.Visible = false;
            colPublisherCode.Name = "PublisherCode"; colPublisherCode.DataPropertyName = "PublisherCode";
            colPublisherName.Name = "PublisherName"; colPublisherName.DataPropertyName = "PublisherName";
            colPhone.Name = "Phone"; colPhone.DataPropertyName = "Phone";
            colEmail.Name = "Email"; colEmail.DataPropertyName = "Email";
            txtPublisherName.KeyPress += Theme.Name_KeyPress;
            txtPhone.KeyPress += Theme.DigitsOnly_KeyPress;
            txtPhone.MaxLength = 10;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Publisher Name, Code or Email", LoadData);
            Theme.StyleDGV(dgvPublishers);
            Theme.SetupSNColumn(dgvPublishers);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += PublishersForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvPublishers.SelectionChanged += DgvPublishers_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void PublishersForm_Load(object? sender, EventArgs e) { LoadData(); dgvPublishers.ClearSelection(); _loading = false; }

        private void LoadData(string? search = null)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var sql = @"SELECT PublisherId, PublisherCode, PublisherName, Phone, Email, Address FROM Publishers";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE PublisherCode LIKE @s OR PublisherName LIKE @s OR Email LIKE @s";
                sql += " ORDER BY PublisherName";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvPublishers.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvPublishers_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvPublishers.CurrentRow == null) return;
            var row = dgvPublishers.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["PublisherId"].Value);
            txtPublisherCode.Text = row.Cells["PublisherCode"].Value?.ToString();
            txtPublisherName.Text = row.Cells["PublisherName"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            if (row.DataBoundItem is DataRowView drv)
                txtAddress.Text = drv["Address"]?.ToString();
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true); txtPublisherCode.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtPublisherCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtPublisherCode.Text.Trim();
            var name = txtPublisherName.Text.Trim();
            var email = txtEmail.Text.Trim();
            if (code == null || code.Trim().Length == 0 || string.IsNullOrWhiteSpace(name))
            { MessageBox.Show("Publisher Code and Name are required.", "Validation"); return; }
            if (code.Length > 20) { MessageBox.Show("Publisher Code cannot exceed 20 characters.", "Validation"); return; }
            if (name.Length > 100) { MessageBox.Show("Publisher Name cannot exceed 100 characters.", "Validation"); return; }
            if (!string.IsNullOrWhiteSpace(email) && !Theme.IsValidEmail(email))
            { MessageBox.Show("Invalid email format.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO Publishers (PublisherCode, PublisherName, Address, Phone, Email) VALUES (@c, @n, @a, @p, @e)", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@a", DatabaseHelper.NullIfEmpty(txtAddress.Text));
                    cmd.Parameters.AddWithValue("@p", DatabaseHelper.NullIfEmpty(txtPhone.Text));
                    cmd.Parameters.AddWithValue("@e", DatabaseHelper.NullIfEmpty(email));
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        "UPDATE Publishers SET PublisherCode=@c, PublisherName=@n, Address=@a, Phone=@p, Email=@e WHERE PublisherId=@id", conn);
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@a", DatabaseHelper.NullIfEmpty(txtAddress.Text));
                    cmd.Parameters.AddWithValue("@p", DatabaseHelper.NullIfEmpty(txtPhone.Text));
                    cmd.Parameters.AddWithValue("@e", DatabaseHelper.NullIfEmpty(email));
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Publisher Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this publisher?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Publishers WHERE PublisherId=@id", conn);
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
        private void ClearFields() { txtPublisherCode.Clear(); txtPublisherName.Clear(); txtAddress.Clear(); txtPhone.Clear(); txtEmail.Clear(); }

        private void EnableFields(bool enable)
        {
            txtPublisherCode.Enabled = enable; txtPublisherName.Enabled = enable; txtAddress.Enabled = enable;
            txtPhone.Enabled = enable; txtEmail.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }
    }
}
