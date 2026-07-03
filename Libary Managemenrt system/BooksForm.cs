using System.Data;
using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public partial class BooksForm : Form
    {
        private bool _isNew = true;
        private int _editingId;
        private bool _isAdding;
        private bool _loading = true;

        public BooksForm()
        {
            InitializeComponent();
            Theme.InjectSidebar(this);
            dgvBooks.AutoGenerateColumns = false;
            colBookId.Name = "BookId"; colBookId.DataPropertyName = "BookId"; colBookId.Visible = false;
            colBookCode.Name = "BookCode"; colBookCode.DataPropertyName = "BookCode";
            colTitle.Name = "Title"; colTitle.DataPropertyName = "Title";
            colISBN.Name = "ISBN"; colISBN.DataPropertyName = "ISBN";
            colCategoryName.Name = "CategoryName"; colCategoryName.DataPropertyName = "CategoryName";
            colAuthorName.Name = "AuthorName"; colAuthorName.DataPropertyName = "AuthorName";
            colEdition.Name = "Edition"; colEdition.DataPropertyName = "Edition";
            txtPublicationYear.KeyPress += Theme.DigitsOnly_KeyPress;
            txtPageCount.KeyPress += Theme.DigitsOnly_KeyPress;
            Theme.SetupSearch(txtSearch, btnSearch, "Search by Book Title, Code or ISBN", LoadData);
            Theme.StyleDGV(dgvBooks);
            Theme.SetupSNColumn(dgvBooks);
            Theme.StyleActionButton(btnAdd, Theme.Action.Add);
            Theme.StyleActionButton(btnEdit, Theme.Action.Edit);
            Theme.StyleActionButton(btnSave, Theme.Action.Save);
            Theme.StyleActionButton(btnDelete, Theme.Action.Delete);
            Theme.StyleActionButton(btnCancel, Theme.Action.Cancel);
            Theme.StyleActionButton(btnSearch, Theme.Action.Search);
            Load += BooksForm_Load;
            btnSearch.Click += BtnSearch_Click;
            dgvBooks.SelectionChanged += DgvBooks_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BooksForm_Load(object? sender, EventArgs e) { LoadData(); dgvBooks.ClearSelection(); _loading = false; }

        private void LoadLookups()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                using (var da = new SqlDataAdapter("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName", conn))
                { var dtCat = new DataTable(); da.Fill(dtCat); cboCategory.DisplayMember = "CategoryName"; cboCategory.ValueMember = "CategoryId"; cboCategory.DataSource = dtCat; }

                using (var da = new SqlDataAdapter("SELECT AuthorId, FirstName + ' ' + LastName AS FullName FROM Authors ORDER BY LastName, FirstName", conn))
                { var dtAuth = new DataTable(); da.Fill(dtAuth); cboAuthor.DisplayMember = "FullName"; cboAuthor.ValueMember = "AuthorId"; cboAuthor.DataSource = dtAuth; }

                using (var da = new SqlDataAdapter("SELECT PublisherId, PublisherName FROM Publishers ORDER BY PublisherName", conn))
                { var dtPub = new DataTable(); da.Fill(dtPub); cboPublisher.DisplayMember = "PublisherName"; cboPublisher.ValueMember = "PublisherId"; cboPublisher.DataSource = dtPub; }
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
                var sql = @"SELECT b.BookId, b.BookCode, b.Title, b.ISBN, c.CategoryName, a.FirstName + ' ' + a.LastName AS AuthorName, b.Edition
                            FROM Books b
                            JOIN Categories c ON b.CategoryId = c.CategoryId
                            JOIN Authors a ON b.AuthorId = a.AuthorId
                            JOIN Publishers p ON b.PublisherId = p.PublisherId";
                if (!string.IsNullOrWhiteSpace(search))
                    sql += " WHERE b.BookCode LIKE @s OR b.Title LIKE @s OR b.ISBN LIKE @s";
                sql += " ORDER BY b.Title";
                using var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvBooks.DataSource = dt;
                tsslStatus.Text = $"Loaded {dt.Rows.Count} record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }

        private void DgvBooks_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            if (_isAdding || dgvBooks.CurrentRow == null) return;
            LoadLookups();
            var row = dgvBooks.CurrentRow;
            _editingId = Convert.ToInt32(row.Cells["BookId"].Value);
            txtBookCode.Text = row.Cells["BookCode"].Value?.ToString();
            txtTitle.Text = row.Cells["Title"].Value?.ToString();
            txtISBN.Text = row.Cells["ISBN"].Value?.ToString();
            txtEdition.Text = row.Cells["Edition"].Value?.ToString();
            LoadFullBook(_editingId);
        }

        private void LoadFullBook(int bookId)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"SELECT PublicationYear, PageCount, Description, CategoryId, AuthorId, PublisherId
                      FROM Books WHERE BookId=@id", conn);
                cmd.Parameters.AddWithValue("@id", bookId);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtPublicationYear.Text = r["PublicationYear"]?.ToString();
                    txtPageCount.Text = r["PageCount"]?.ToString();
                    txtDescription.Text = r["Description"]?.ToString();
                    if (r["CategoryId"] != DBNull.Value) cboCategory.SelectedValue = r["CategoryId"];
                    if (r["AuthorId"] != DBNull.Value) cboAuthor.SelectedValue = r["AuthorId"];
                    if (r["PublisherId"] != DBNull.Value) cboPublisher.SelectedValue = r["PublisherId"];
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object? sender, EventArgs e) { _isNew = true; _isAdding = true; _editingId = 0; ClearFields(); EnableFields(true); LoadLookups(); txtBookCode.Focus(); }
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            _isNew = false; _isAdding = false; EnableFields(true); txtBookCode.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var code = txtBookCode.Text.Trim();
            var title = txtTitle.Text.Trim();
            var isbn = txtISBN.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(title) ||
                cboCategory.SelectedValue == null || cboAuthor.SelectedValue == null || cboPublisher.SelectedValue == null)
            { MessageBox.Show("Code, Title, Category, Author, and Publisher are required.", "Validation"); return; }
            if (code.Length > 20) { MessageBox.Show("Book Code cannot exceed 20 characters.", "Validation"); return; }
            if (title.Length > 200) { MessageBox.Show("Title cannot exceed 200 characters.", "Validation"); return; }
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var clean = isbn.Replace("-", "").Replace(" ", "");
                if (clean.Length != 10 && clean.Length != 13)
                { MessageBox.Show("ISBN must be 10 or 13 digits (with or without hyphens).", "Validation"); return; }
            }
            var pubYear = txtPublicationYear.Text.Trim();
            if (!string.IsNullOrWhiteSpace(pubYear) && !Theme.IsValidYear(pubYear, out _))
            { MessageBox.Show("Publication Year must be a valid year (1900-2100).", "Validation"); return; }
            var pages = txtPageCount.Text.Trim();
            if (!string.IsNullOrWhiteSpace(pages) && (!int.TryParse(pages, out int pgi) || pgi <= 0))
            { MessageBox.Show("Page Count must be a positive number.", "Validation"); return; }
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                if (_isNew)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO Books (BookCode, Title, ISBN, Edition, PublicationYear, CategoryId, AuthorId, PublisherId, PageCount, Description)
                          VALUES (@c, @t, @i, @e, @y, @cg, @a, @p, @pc, @d)", conn);
                    SetBookParams(cmd);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record added.";
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"UPDATE Books SET BookCode=@c, Title=@t, ISBN=@i, Edition=@e, PublicationYear=@y,
                           CategoryId=@cg, AuthorId=@a, PublisherId=@p, PageCount=@pc, Description=@d WHERE BookId=@id", conn);
                    SetBookParams(cmd);
                    cmd.Parameters.AddWithValue("@id", _editingId);
                    cmd.ExecuteNonQuery();
                    tsslStatus.Text = "Record updated.";
                }
                _isAdding = false; EnableFields(false); LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("Duplicate Book Code. Please use a unique code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void SetBookParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@c", txtBookCode.Text.Trim());
            cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
            cmd.Parameters.AddWithValue("@i", DatabaseHelper.NullIfEmpty(txtISBN.Text));
            cmd.Parameters.AddWithValue("@e", DatabaseHelper.NullIfEmpty(txtEdition.Text));
            cmd.Parameters.AddWithValue("@y", DatabaseHelper.ParseIntOrNull(txtPublicationYear.Text));
            cmd.Parameters.AddWithValue("@cg", cboCategory.SelectedValue);
            cmd.Parameters.AddWithValue("@a", cboAuthor.SelectedValue);
            cmd.Parameters.AddWithValue("@p", cboPublisher.SelectedValue);
            cmd.Parameters.AddWithValue("@pc", DatabaseHelper.ParseIntOrNull(txtPageCount.Text));
            cmd.Parameters.AddWithValue("@d", DatabaseHelper.NullIfEmpty(txtDescription.Text));
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Select a record first.", "Info"); return; }
            if (MessageBox.Show("Delete this book?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Books WHERE BookId=@id", conn);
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
            txtBookCode.Clear(); txtTitle.Clear(); txtISBN.Clear(); txtEdition.Clear();
            txtPublicationYear.Clear(); txtPageCount.Clear(); txtDescription.Clear();
        }

        private void EnableFields(bool enable)
        {
            txtBookCode.Enabled = enable; txtTitle.Enabled = enable; txtISBN.Enabled = enable;
            txtEdition.Enabled = enable; txtPublicationYear.Enabled = enable;
            cboCategory.Enabled = enable; cboAuthor.Enabled = enable; cboPublisher.Enabled = enable;
            txtPageCount.Enabled = enable; txtDescription.Enabled = enable;
            btnSave.Enabled = enable; btnCancel.Enabled = enable;
            btnAdd.Enabled = !enable; btnEdit.Enabled = !enable; btnDelete.Enabled = !enable;
        }


    }
}
