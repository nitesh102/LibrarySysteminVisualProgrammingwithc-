namespace Libary_Managemenrt_system
{
    partial class BookCopiesForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvBookCopies;
        private DataGridViewTextBoxColumn colCopyId;
        private DataGridViewTextBoxColumn colAccessionNumber;
        private DataGridViewTextBoxColumn colBarcode;
        private DataGridViewTextBoxColumn colBookTitle;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colShelfLocation;

        private GroupBox gbDetails;
        private Label lblAccessionNumber;
        private TextBox txtAccessionNumber;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblBookId;
        private ComboBox cboBook;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblShelfLocation;
        private TextBox txtShelfLocation;
        private Label lblPurchaseDate;
        private DateTimePicker dtpPurchaseDate;
        private Label lblPrice;
        private TextBox txtPrice;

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
            dgvBookCopies = new DataGridView();
            colCopyId = new DataGridViewTextBoxColumn();
            colAccessionNumber = new DataGridViewTextBoxColumn();
            colBarcode = new DataGridViewTextBoxColumn();
            colBookTitle = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colShelfLocation = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblAccessionNumber = new Label();
            txtAccessionNumber = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblBookId = new Label();
            cboBook = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblShelfLocation = new Label();
            txtShelfLocation = new TextBox();
            lblPurchaseDate = new Label();
            dtpPurchaseDate = new DateTimePicker();
            lblPrice = new Label();
            txtPrice = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookCopies).BeginInit();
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
            lblTitle.Text = "Book Copies Management";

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

            dgvBookCopies.AllowUserToAddRows = false;
            dgvBookCopies.AllowUserToDeleteRows = false;
            dgvBookCopies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookCopies.EnableHeadersVisualStyles = false;
            dgvBookCopies.Columns.AddRange(new DataGridViewColumn[] { colCopyId, colAccessionNumber, colBarcode, colBookTitle, colStatus, colShelfLocation });
            dgvBookCopies.Location = new Point(27, 75);
            dgvBookCopies.MultiSelect = false;
            dgvBookCopies.ReadOnly = true;
            dgvBookCopies.RowHeadersVisible = false;
            dgvBookCopies.RowTemplate.Height = 30;
            dgvBookCopies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookCopies.Size = new Size(672, 480);

            colCopyId.HeaderText = "ID"; colCopyId.Width = 50;
            colAccessionNumber.HeaderText = "Accession No"; colAccessionNumber.Width = 100;
            colBarcode.HeaderText = "Barcode"; colBarcode.Width = 100;
            colBookTitle.HeaderText = "Book Title"; colBookTitle.Width = 200;
            colStatus.HeaderText = "Status"; colStatus.Width = 80;
            colShelfLocation.HeaderText = "Shelf"; colShelfLocation.Width = 100;

            gbDetails.Controls.Add(lblAccessionNumber);
            gbDetails.Controls.Add(txtAccessionNumber);
            gbDetails.Controls.Add(lblBarcode);
            gbDetails.Controls.Add(txtBarcode);
            gbDetails.Controls.Add(lblBookId);
            gbDetails.Controls.Add(cboBook);
            gbDetails.Controls.Add(lblStatus);
            gbDetails.Controls.Add(cboStatus);
            gbDetails.Controls.Add(lblShelfLocation);
            gbDetails.Controls.Add(txtShelfLocation);
            gbDetails.Controls.Add(lblPurchaseDate);
            gbDetails.Controls.Add(dtpPurchaseDate);
            gbDetails.Controls.Add(lblPrice);
            gbDetails.Controls.Add(txtPrice);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 265);
            gbDetails.TabStop = false;
            gbDetails.Text = "Copy Details";

            lblAccessionNumber.AutoSize = true; lblAccessionNumber.Font = new Font("Segoe UI", 9F); lblAccessionNumber.Location = new Point(15, 30); lblAccessionNumber.Text = "Accession No:";
            txtAccessionNumber.Font = new Font("Segoe UI", 10F); txtAccessionNumber.Location = new Point(120, 26); txtAccessionNumber.Size = new Size(255, 25);

            lblBarcode.AutoSize = true; lblBarcode.Font = new Font("Segoe UI", 9F); lblBarcode.Location = new Point(15, 60); lblBarcode.Text = "Barcode:";
            txtBarcode.Font = new Font("Segoe UI", 10F); txtBarcode.Location = new Point(120, 56); txtBarcode.Size = new Size(255, 25);

            lblBookId.AutoSize = true; lblBookId.Font = new Font("Segoe UI", 9F); lblBookId.Location = new Point(15, 90); lblBookId.Text = "Book:";
            cboBook.DropDownStyle = ComboBoxStyle.DropDownList; cboBook.Font = new Font("Segoe UI", 10F); cboBook.Location = new Point(120, 86); cboBook.Size = new Size(255, 25);

            lblStatus.AutoSize = true; lblStatus.Font = new Font("Segoe UI", 9F); lblStatus.Location = new Point(15, 120); lblStatus.Text = "Status:";
            cboStatus.Font = new Font("Segoe UI", 10F); cboStatus.Location = new Point(120, 116); cboStatus.Size = new Size(255, 25);

            lblShelfLocation.AutoSize = true; lblShelfLocation.Font = new Font("Segoe UI", 9F); lblShelfLocation.Location = new Point(15, 150); lblShelfLocation.Text = "Shelf Location:";
            txtShelfLocation.Font = new Font("Segoe UI", 10F); txtShelfLocation.Location = new Point(120, 146); txtShelfLocation.Size = new Size(255, 25);

            lblPurchaseDate.AutoSize = true; lblPurchaseDate.Font = new Font("Segoe UI", 9F); lblPurchaseDate.Location = new Point(15, 180); lblPurchaseDate.Text = "Purchase Date:";
            dtpPurchaseDate.Font = new Font("Segoe UI", 10F); dtpPurchaseDate.Location = new Point(120, 176); dtpPurchaseDate.Size = new Size(255, 25);

            lblPrice.AutoSize = true; lblPrice.Font = new Font("Segoe UI", 9F); lblPrice.Location = new Point(15, 210); lblPrice.Text = "Price:";
            txtPrice.Font = new Font("Segoe UI", 10F); txtPrice.Location = new Point(120, 206); txtPrice.Size = new Size(255, 25);

            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnAdd.Location = new Point(705, 350); btnAdd.Size = new Size(95, 35); btnAdd.Text = "Add New";
            btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnEdit.Location = new Point(808, 350); btnEdit.Size = new Size(95, 35); btnEdit.Text = "Edit";
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnSave.Location = new Point(705, 400); btnSave.Size = new Size(95, 35); btnSave.Text = "Save";
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnDelete.Location = new Point(808, 400); btnDelete.Size = new Size(95, 35); btnDelete.Text = "Delete";
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnCancel.Location = new Point(911, 400); btnCancel.Size = new Size(95, 35); btnCancel.Text = "Cancel";

            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 520);
            statusStrip.Size = new Size(1100, 22);
            tsslStatus.Text = "Ready";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1100, 542);
            Controls.Add(pnlTop);
            Controls.Add(dgvBookCopies);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BookCopiesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Book Copies";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookCopies).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
