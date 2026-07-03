namespace Libary_Managemenrt_system
{
    partial class IssueTransactionsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvIssues;
        private DataGridViewTextBoxColumn colIssueId;
        private DataGridViewTextBoxColumn colIssueNumber;
        private DataGridViewTextBoxColumn colStudent;
        private DataGridViewTextBoxColumn colBook;
        private DataGridViewTextBoxColumn colIssueDate;
        private DataGridViewTextBoxColumn colDueDate;
        private DataGridViewTextBoxColumn colStatus;

        private GroupBox gbDetails;
        private Label lblIssueNumber;
        private TextBox txtIssueNumber;
        private Label lblStudentId;
        private ComboBox cboStudent;
        private Label lblCopyId;
        private ComboBox cboCopy;
        private Label lblIssueDate;
        private DateTimePicker dtpIssueDate;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblRemarks;
        private TextBox txtRemarks;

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
            dgvIssues = new DataGridView();
            colIssueId = new DataGridViewTextBoxColumn();
            colIssueNumber = new DataGridViewTextBoxColumn();
            colStudent = new DataGridViewTextBoxColumn();
            colBook = new DataGridViewTextBoxColumn();
            colIssueDate = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblIssueNumber = new Label();
            txtIssueNumber = new TextBox();
            lblStudentId = new Label();
            cboStudent = new ComboBox();
            lblCopyId = new Label();
            cboCopy = new ComboBox();
            lblIssueDate = new Label();
            dtpIssueDate = new DateTimePicker();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblRemarks = new Label();
            txtRemarks = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIssues).BeginInit();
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
            lblTitle.Text = "Issue Transactions Management";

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

            dgvIssues.AllowUserToAddRows = false;
            dgvIssues.AllowUserToDeleteRows = false;
            dgvIssues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIssues.EnableHeadersVisualStyles = false;
            dgvIssues.Columns.AddRange(new DataGridViewColumn[] { colIssueId, colIssueNumber, colStudent, colBook, colIssueDate, colDueDate, colStatus });
            dgvIssues.Location = new Point(27, 75);
            dgvIssues.MultiSelect = false;
            dgvIssues.ReadOnly = true;
            dgvIssues.RowHeadersVisible = false;
            dgvIssues.RowTemplate.Height = 30;
            dgvIssues.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIssues.Size = new Size(672, 480);

            colIssueId.HeaderText = "ID"; colIssueId.Width = 50;
            colIssueNumber.HeaderText = "Issue No"; colIssueNumber.Width = 100;
            colStudent.HeaderText = "Student"; colStudent.Width = 120;
            colBook.HeaderText = "Book"; colBook.Width = 150;
            colIssueDate.HeaderText = "Issue Date"; colIssueDate.Width = 100;
            colDueDate.HeaderText = "Due Date"; colDueDate.Width = 100;
            colStatus.HeaderText = "Status"; colStatus.Width = 80;

            gbDetails.Controls.Add(lblIssueNumber);
            gbDetails.Controls.Add(txtIssueNumber);
            gbDetails.Controls.Add(lblStudentId);
            gbDetails.Controls.Add(cboStudent);
            gbDetails.Controls.Add(lblCopyId);
            gbDetails.Controls.Add(cboCopy);
            gbDetails.Controls.Add(lblIssueDate);
            gbDetails.Controls.Add(dtpIssueDate);
            gbDetails.Controls.Add(lblDueDate);
            gbDetails.Controls.Add(dtpDueDate);
            gbDetails.Controls.Add(lblStatus);
            gbDetails.Controls.Add(cboStatus);
            gbDetails.Controls.Add(lblRemarks);
            gbDetails.Controls.Add(txtRemarks);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 265);
            gbDetails.TabStop = false;
            gbDetails.Text = "Issue Details";

            lblIssueNumber.AutoSize = true; lblIssueNumber.Font = new Font("Segoe UI", 9F); lblIssueNumber.Location = new Point(15, 30); lblIssueNumber.Text = "Issue Number:";
            txtIssueNumber.Font = new Font("Segoe UI", 10F); txtIssueNumber.Location = new Point(120, 26); txtIssueNumber.Size = new Size(255, 25);

            lblStudentId.AutoSize = true; lblStudentId.Font = new Font("Segoe UI", 9F); lblStudentId.Location = new Point(15, 60); lblStudentId.Text = "Student:";
            cboStudent.DropDownStyle = ComboBoxStyle.DropDownList; cboStudent.Font = new Font("Segoe UI", 10F); cboStudent.Location = new Point(120, 56); cboStudent.Size = new Size(255, 25);

            lblCopyId.AutoSize = true; lblCopyId.Font = new Font("Segoe UI", 9F); lblCopyId.Location = new Point(15, 90); lblCopyId.Text = "Book Copy:";
            cboCopy.DropDownStyle = ComboBoxStyle.DropDownList; cboCopy.Font = new Font("Segoe UI", 10F); cboCopy.Location = new Point(120, 86); cboCopy.Size = new Size(255, 25);

            lblIssueDate.AutoSize = true; lblIssueDate.Font = new Font("Segoe UI", 9F); lblIssueDate.Location = new Point(15, 120); lblIssueDate.Text = "Issue Date:";
            dtpIssueDate.Font = new Font("Segoe UI", 10F); dtpIssueDate.Location = new Point(120, 116); dtpIssueDate.Size = new Size(255, 25);

            lblDueDate.AutoSize = true; lblDueDate.Font = new Font("Segoe UI", 9F); lblDueDate.Location = new Point(15, 150); lblDueDate.Text = "Due Date:";
            dtpDueDate.Font = new Font("Segoe UI", 10F); dtpDueDate.Location = new Point(120, 146); dtpDueDate.Size = new Size(255, 25);

            lblStatus.AutoSize = true; lblStatus.Font = new Font("Segoe UI", 9F); lblStatus.Location = new Point(15, 180); lblStatus.Text = "Status:";
            cboStatus.Font = new Font("Segoe UI", 10F); cboStatus.Location = new Point(120, 176); cboStatus.Size = new Size(255, 25);

            lblRemarks.AutoSize = true; lblRemarks.Font = new Font("Segoe UI", 9F); lblRemarks.Location = new Point(15, 210); lblRemarks.Text = "Remarks:";
            txtRemarks.Font = new Font("Segoe UI", 10F); txtRemarks.Location = new Point(120, 206); txtRemarks.Size = new Size(255, 25);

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
            Controls.Add(dgvIssues);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "IssueTransactionsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Issue Transactions";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIssues).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
