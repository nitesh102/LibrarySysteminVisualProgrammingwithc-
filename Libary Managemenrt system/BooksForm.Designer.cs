namespace Libary_Managemenrt_system
{
    partial class BooksForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvBooks;
        private DataGridViewTextBoxColumn colBookId;
        private DataGridViewTextBoxColumn colBookCode;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colISBN;
        private DataGridViewTextBoxColumn colCategoryName;
        private DataGridViewTextBoxColumn colAuthorName;
        private DataGridViewTextBoxColumn colEdition;

        private GroupBox gbDetails;
        private Label lblBookCode;
        private TextBox txtBookCode;
        private Label lblBookTitle;
        private TextBox txtTitle;
        private Label lblISBN;
        private TextBox txtISBN;
        private Label lblEdition;
        private TextBox txtEdition;
        private Label lblCategoryId;
        private ComboBox cboCategory;
        private Label lblAuthorId;
        private ComboBox cboAuthor;
        private Label lblPublisherId;
        private ComboBox cboPublisher;
        private Label lblPublicationYear;
        private TextBox txtPublicationYear;
        private Label lblPageCount;
        private TextBox txtPageCount;
        private Label lblDescription;
        private TextBox txtDescription;

        private Button btnAdd;
        private Button btnEdit;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel tsslStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvBooks = new DataGridView();
            colBookId = new DataGridViewTextBoxColumn();
            colBookCode = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colISBN = new DataGridViewTextBoxColumn();
            colCategoryName = new DataGridViewTextBoxColumn();
            colAuthorName = new DataGridViewTextBoxColumn();
            colEdition = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblBookCode = new Label();
            txtBookCode = new TextBox();
            lblBookTitle = new Label();
            txtTitle = new TextBox();
            lblISBN = new Label();
            txtISBN = new TextBox();
            lblEdition = new Label();
            txtEdition = new TextBox();
            lblCategoryId = new Label();
            cboCategory = new ComboBox();
            lblAuthorId = new Label();
            cboAuthor = new ComboBox();
            lblPublisherId = new Label();
            cboPublisher = new ComboBox();
            lblPublicationYear = new Label();
            txtPublicationYear = new TextBox();
            lblPageCount = new Label();
            txtPageCount = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            gbDetails.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            pnlTop.BackColor = Color.FromArgb(52, 73, 94);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Size = new Size(1100, 60);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 14);
            lblTitle.Text = "Books Management";

            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(750, 18);
            txtSearch.Size = new Size(220, 25);
            btnSearch.BackColor = Color.FromArgb(22, 160, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(980, 16);
            btnSearch.Size = new Size(100, 28);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;

            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colBookId, colBookCode, colTitle, colISBN, colCategoryName, colAuthorName, colEdition });
            dgvBooks.Location = new Point(27, 75);
            dgvBooks.MultiSelect = false;
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowTemplate.Height = 30;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(672, 480);

            colBookId.HeaderText = "ID"; colBookId.Width = 50;
            colBookCode.HeaderText = "Code"; colBookCode.Width = 80;
            colTitle.HeaderText = "Title"; colTitle.Width = 180;
            colISBN.HeaderText = "ISBN"; colISBN.Width = 100;
            colCategoryName.HeaderText = "Category"; colCategoryName.Width = 100;
            colAuthorName.HeaderText = "Author"; colAuthorName.Width = 120;
            colEdition.HeaderText = "Edition"; colEdition.Width = 60;

            gbDetails.Controls.Add(lblBookCode);
            gbDetails.Controls.Add(txtBookCode);
            gbDetails.Controls.Add(lblBookTitle);
            gbDetails.Controls.Add(txtTitle);
            gbDetails.Controls.Add(lblISBN);
            gbDetails.Controls.Add(txtISBN);
            gbDetails.Controls.Add(lblEdition);
            gbDetails.Controls.Add(txtEdition);
            gbDetails.Controls.Add(lblCategoryId);
            gbDetails.Controls.Add(cboCategory);
            gbDetails.Controls.Add(lblAuthorId);
            gbDetails.Controls.Add(cboAuthor);
            gbDetails.Controls.Add(lblPublisherId);
            gbDetails.Controls.Add(cboPublisher);
            gbDetails.Controls.Add(lblPublicationYear);
            gbDetails.Controls.Add(txtPublicationYear);
            gbDetails.Controls.Add(lblPageCount);
            gbDetails.Controls.Add(txtPageCount);
            gbDetails.Controls.Add(lblDescription);
            gbDetails.Controls.Add(txtDescription);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 355);
            gbDetails.TabStop = false;
            gbDetails.Text = "Book Details";

            lblBookCode.AutoSize = true; lblBookCode.Font = new Font("Segoe UI", 9F); lblBookCode.Location = new Point(15, 30); lblBookCode.Text = "Book Code:";
            txtBookCode.Font = new Font("Segoe UI", 10F); txtBookCode.Location = new Point(120, 26); txtBookCode.Size = new Size(255, 25);

            lblBookTitle.AutoSize = true; lblBookTitle.Font = new Font("Segoe UI", 9F); lblBookTitle.Location = new Point(15, 60); lblBookTitle.Text = "Title:";
            txtTitle.Font = new Font("Segoe UI", 10F); txtTitle.Location = new Point(120, 56); txtTitle.Size = new Size(255, 25);

            lblISBN.AutoSize = true; lblISBN.Font = new Font("Segoe UI", 9F); lblISBN.Location = new Point(15, 90); lblISBN.Text = "ISBN:";
            txtISBN.Font = new Font("Segoe UI", 10F); txtISBN.Location = new Point(120, 86); txtISBN.Size = new Size(255, 25);

            lblEdition.AutoSize = true; lblEdition.Font = new Font("Segoe UI", 9F); lblEdition.Location = new Point(15, 120); lblEdition.Text = "Edition:";
            txtEdition.Font = new Font("Segoe UI", 10F); txtEdition.Location = new Point(120, 116); txtEdition.Size = new Size(255, 25);

            lblCategoryId.AutoSize = true; lblCategoryId.Font = new Font("Segoe UI", 9F); lblCategoryId.Location = new Point(15, 150); lblCategoryId.Text = "Category:";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList; cboCategory.Font = new Font("Segoe UI", 10F); cboCategory.Location = new Point(120, 146); cboCategory.Size = new Size(255, 25);

            lblAuthorId.AutoSize = true; lblAuthorId.Font = new Font("Segoe UI", 9F); lblAuthorId.Location = new Point(15, 180); lblAuthorId.Text = "Author:";
            cboAuthor.DropDownStyle = ComboBoxStyle.DropDownList; cboAuthor.Font = new Font("Segoe UI", 10F); cboAuthor.Location = new Point(120, 176); cboAuthor.Size = new Size(255, 25);

            lblPublisherId.AutoSize = true; lblPublisherId.Font = new Font("Segoe UI", 9F); lblPublisherId.Location = new Point(15, 210); lblPublisherId.Text = "Publisher:";
            cboPublisher.DropDownStyle = ComboBoxStyle.DropDownList; cboPublisher.Font = new Font("Segoe UI", 10F); cboPublisher.Location = new Point(120, 206); cboPublisher.Size = new Size(255, 25);

            lblPublicationYear.AutoSize = true; lblPublicationYear.Font = new Font("Segoe UI", 9F); lblPublicationYear.Location = new Point(15, 240); lblPublicationYear.Text = "Publication Year:";
            txtPublicationYear.Font = new Font("Segoe UI", 10F); txtPublicationYear.Location = new Point(120, 236); txtPublicationYear.Size = new Size(255, 25);

            lblPageCount.AutoSize = true; lblPageCount.Font = new Font("Segoe UI", 9F); lblPageCount.Location = new Point(15, 270); lblPageCount.Text = "Page Count:";
            txtPageCount.Font = new Font("Segoe UI", 10F); txtPageCount.Location = new Point(120, 266); txtPageCount.Size = new Size(255, 25);

            lblDescription.AutoSize = true; lblDescription.Font = new Font("Segoe UI", 9F); lblDescription.Location = new Point(15, 300); lblDescription.Text = "Description:";
            txtDescription.Font = new Font("Segoe UI", 10F); txtDescription.Location = new Point(120, 296); txtDescription.Size = new Size(255, 25);

            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnAdd.Location = new Point(705, 440); btnAdd.Size = new Size(95, 35); btnAdd.Text = "Add New";
            btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnEdit.Location = new Point(808, 440); btnEdit.Size = new Size(95, 35); btnEdit.Text = "Edit";
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnSave.Location = new Point(705, 490); btnSave.Size = new Size(95, 35); btnSave.Text = "Save";
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnDelete.Location = new Point(808, 490); btnDelete.Size = new Size(95, 35); btnDelete.Text = "Delete";
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnCancel.Location = new Point(911, 490); btnCancel.Size = new Size(95, 35); btnCancel.Text = "Cancel";

            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 610);
            statusStrip.Size = new Size(1100, 22);
            tsslStatus.Text = "Ready";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1100, 632);
            Controls.Add(pnlTop);
            Controls.Add(dgvBooks);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BooksForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Books";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
