namespace Libary_Managemenrt_system
{
    partial class ReturnTransactionsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvReturns;
        private DataGridViewTextBoxColumn colReturnId;
        private DataGridViewTextBoxColumn colIssueNumber;
        private DataGridViewTextBoxColumn colStudent;
        private DataGridViewTextBoxColumn colBook;
        private DataGridViewTextBoxColumn colReturnDate;
        private DataGridViewTextBoxColumn colFineAmount;
        private DataGridViewTextBoxColumn colFinePaid;

        private GroupBox gbDetails;
        private Label lblIssueId;
        private ComboBox cboIssue;
        private Label lblReturnDate;
        private DateTimePicker dtpReturnDate;
        private Label lblFineAmount;
        private TextBox txtFineAmount;
        private Label lblFinePaid;
        private CheckBox chkFinePaid;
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
            dgvReturns = new DataGridView();
            colReturnId = new DataGridViewTextBoxColumn();
            colIssueNumber = new DataGridViewTextBoxColumn();
            colStudent = new DataGridViewTextBoxColumn();
            colBook = new DataGridViewTextBoxColumn();
            colReturnDate = new DataGridViewTextBoxColumn();
            colFineAmount = new DataGridViewTextBoxColumn();
            colFinePaid = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblIssueId = new Label();
            cboIssue = new ComboBox();
            lblReturnDate = new Label();
            dtpReturnDate = new DateTimePicker();
            lblFineAmount = new Label();
            txtFineAmount = new TextBox();
            lblFinePaid = new Label();
            chkFinePaid = new CheckBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvReturns).BeginInit();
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
            lblTitle.Text = "Return Transactions Management";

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

            dgvReturns.AllowUserToAddRows = false;
            dgvReturns.AllowUserToDeleteRows = false;
            dgvReturns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturns.EnableHeadersVisualStyles = false;
            dgvReturns.Columns.AddRange(new DataGridViewColumn[] { colReturnId, colIssueNumber, colStudent, colBook, colReturnDate, colFineAmount, colFinePaid });
            dgvReturns.Location = new Point(27, 75);
            dgvReturns.MultiSelect = false;
            dgvReturns.ReadOnly = true;
            dgvReturns.RowHeadersVisible = false;
            dgvReturns.RowTemplate.Height = 30;
            dgvReturns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturns.Size = new Size(672, 480);

            colReturnId.HeaderText = "ID"; colReturnId.Width = 50;
            colIssueNumber.HeaderText = "Issue No"; colIssueNumber.Width = 100;
            colStudent.HeaderText = "Student"; colStudent.Width = 120;
            colBook.HeaderText = "Book"; colBook.Width = 150;
            colReturnDate.HeaderText = "Return Date"; colReturnDate.Width = 100;
            colFineAmount.HeaderText = "Fine Amount"; colFineAmount.Width = 100;
            colFinePaid.HeaderText = "Fine Paid"; colFinePaid.Width = 80;

            gbDetails.Controls.Add(lblIssueId);
            gbDetails.Controls.Add(cboIssue);
            gbDetails.Controls.Add(lblReturnDate);
            gbDetails.Controls.Add(dtpReturnDate);
            gbDetails.Controls.Add(lblFineAmount);
            gbDetails.Controls.Add(txtFineAmount);
            gbDetails.Controls.Add(lblFinePaid);
            gbDetails.Controls.Add(chkFinePaid);
            gbDetails.Controls.Add(lblRemarks);
            gbDetails.Controls.Add(txtRemarks);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 205);
            gbDetails.TabStop = false;
            gbDetails.Text = "Return Details";

            lblIssueId.AutoSize = true; lblIssueId.Font = new Font("Segoe UI", 9F); lblIssueId.Location = new Point(15, 30); lblIssueId.Text = "Issue:";
            cboIssue.DropDownStyle = ComboBoxStyle.DropDownList; cboIssue.Font = new Font("Segoe UI", 10F); cboIssue.Location = new Point(120, 26); cboIssue.Size = new Size(255, 25);

            lblReturnDate.AutoSize = true; lblReturnDate.Font = new Font("Segoe UI", 9F); lblReturnDate.Location = new Point(15, 60); lblReturnDate.Text = "Return Date:";
            dtpReturnDate.Font = new Font("Segoe UI", 10F); dtpReturnDate.Location = new Point(120, 56); dtpReturnDate.Size = new Size(255, 25);

            lblFineAmount.AutoSize = true; lblFineAmount.Font = new Font("Segoe UI", 9F); lblFineAmount.Location = new Point(15, 90); lblFineAmount.Text = "Fine Amount:";
            txtFineAmount.Font = new Font("Segoe UI", 10F); txtFineAmount.Location = new Point(120, 86); txtFineAmount.Size = new Size(255, 25);

            lblFinePaid.AutoSize = true; lblFinePaid.Font = new Font("Segoe UI", 9F); lblFinePaid.Location = new Point(15, 120); lblFinePaid.Text = "Fine Paid:";
            chkFinePaid.AutoSize = true; chkFinePaid.Font = new Font("Segoe UI", 10F); chkFinePaid.Location = new Point(120, 116); chkFinePaid.Size = new Size(22, 21);

            lblRemarks.AutoSize = true; lblRemarks.Font = new Font("Segoe UI", 9F); lblRemarks.Location = new Point(15, 150); lblRemarks.Text = "Remarks:";
            txtRemarks.Font = new Font("Segoe UI", 10F); txtRemarks.Location = new Point(120, 146); txtRemarks.Size = new Size(255, 25);

            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnAdd.Location = new Point(705, 290); btnAdd.Size = new Size(95, 35); btnAdd.Text = "Add New";
            btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnEdit.Location = new Point(808, 290); btnEdit.Size = new Size(95, 35); btnEdit.Text = "Edit";
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnSave.Location = new Point(705, 340); btnSave.Size = new Size(95, 35); btnSave.Text = "Save";
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnDelete.Location = new Point(808, 340); btnDelete.Size = new Size(95, 35); btnDelete.Text = "Delete";
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnCancel.Location = new Point(911, 340); btnCancel.Size = new Size(95, 35); btnCancel.Text = "Cancel";

            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 460);
            statusStrip.Size = new Size(1100, 22);
            tsslStatus.Text = "Ready";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1100, 482);
            Controls.Add(pnlTop);
            Controls.Add(dgvReturns);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReturnTransactionsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Return Transactions";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturns).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
