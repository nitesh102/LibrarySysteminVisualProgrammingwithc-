namespace Libary_Managemenrt_system
{
    partial class FinePaymentsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvFines;
        private DataGridViewTextBoxColumn colFineId;
        private DataGridViewTextBoxColumn colReturnId;
        private DataGridViewTextBoxColumn colStudent;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colPaymentDate;
        private DataGridViewTextBoxColumn colPaymentMode;

        private GroupBox gbDetails;
        private Label lblReturnId;
        private ComboBox cboReturn;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblPaymentDate;
        private DateTimePicker dtpPaymentDate;
        private Label lblPaymentMode;
        private ComboBox cboPaymentMode;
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
            dgvFines = new DataGridView();
            colFineId = new DataGridViewTextBoxColumn();
            colReturnId = new DataGridViewTextBoxColumn();
            colStudent = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colPaymentDate = new DataGridViewTextBoxColumn();
            colPaymentMode = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblReturnId = new Label();
            cboReturn = new ComboBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblPaymentDate = new Label();
            dtpPaymentDate = new DateTimePicker();
            lblPaymentMode = new Label();
            cboPaymentMode = new ComboBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvFines).BeginInit();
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
            lblTitle.Text = "Fine Payments Management";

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

            dgvFines.AllowUserToAddRows = false;
            dgvFines.AllowUserToDeleteRows = false;
            dgvFines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFines.EnableHeadersVisualStyles = false;
            dgvFines.Columns.AddRange(new DataGridViewColumn[] { colFineId, colReturnId, colStudent, colAmount, colPaymentDate, colPaymentMode });
            dgvFines.Location = new Point(27, 75);
            dgvFines.MultiSelect = false;
            dgvFines.ReadOnly = true;
            dgvFines.RowHeadersVisible = false;
            dgvFines.RowTemplate.Height = 30;
            dgvFines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFines.Size = new Size(672, 480);

            colFineId.HeaderText = "ID"; colFineId.Width = 50;
            colReturnId.HeaderText = "Return ID"; colReturnId.Width = 80;
            colStudent.HeaderText = "Student"; colStudent.Width = 150;
            colAmount.HeaderText = "Amount"; colAmount.Width = 100;
            colPaymentDate.HeaderText = "Payment Date"; colPaymentDate.Width = 120;
            colPaymentMode.HeaderText = "Payment Mode"; colPaymentMode.Width = 100;

            gbDetails.Controls.Add(lblReturnId);
            gbDetails.Controls.Add(cboReturn);
            gbDetails.Controls.Add(lblAmount);
            gbDetails.Controls.Add(txtAmount);
            gbDetails.Controls.Add(lblPaymentDate);
            gbDetails.Controls.Add(dtpPaymentDate);
            gbDetails.Controls.Add(lblPaymentMode);
            gbDetails.Controls.Add(cboPaymentMode);
            gbDetails.Controls.Add(lblRemarks);
            gbDetails.Controls.Add(txtRemarks);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 205);
            gbDetails.TabStop = false;
            gbDetails.Text = "Payment Details";

            lblReturnId.AutoSize = true; lblReturnId.Font = new Font("Segoe UI", 9F); lblReturnId.Location = new Point(15, 30); lblReturnId.Text = "Return:";
            cboReturn.DropDownStyle = ComboBoxStyle.DropDownList; cboReturn.Font = new Font("Segoe UI", 10F); cboReturn.Location = new Point(120, 26); cboReturn.Size = new Size(255, 25);

            lblAmount.AutoSize = true; lblAmount.Font = new Font("Segoe UI", 9F); lblAmount.Location = new Point(15, 60); lblAmount.Text = "Amount:";
            txtAmount.Font = new Font("Segoe UI", 10F); txtAmount.Location = new Point(120, 56); txtAmount.Size = new Size(255, 25);

            lblPaymentDate.AutoSize = true; lblPaymentDate.Font = new Font("Segoe UI", 9F); lblPaymentDate.Location = new Point(15, 90); lblPaymentDate.Text = "Payment Date:";
            dtpPaymentDate.Font = new Font("Segoe UI", 10F); dtpPaymentDate.Location = new Point(120, 86); dtpPaymentDate.Size = new Size(255, 25);

            lblPaymentMode.AutoSize = true; lblPaymentMode.Font = new Font("Segoe UI", 9F); lblPaymentMode.Location = new Point(15, 120); lblPaymentMode.Text = "Payment Mode:";
            cboPaymentMode.Font = new Font("Segoe UI", 10F); cboPaymentMode.Location = new Point(120, 116); cboPaymentMode.Size = new Size(255, 25);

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
            Controls.Add(dgvFines);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FinePaymentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Fine Payments";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFines).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
