namespace Libary_Managemenrt_system
{
    partial class ReservationsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvReservations;
        private DataGridViewTextBoxColumn colReservationId;
        private DataGridViewTextBoxColumn colStudent;
        private DataGridViewTextBoxColumn colBook;
        private DataGridViewTextBoxColumn colReservationDate;
        private DataGridViewTextBoxColumn colExpiryDate;
        private DataGridViewTextBoxColumn colStatus;

        private GroupBox gbDetails;
        private Label lblStudentId;
        private ComboBox cboStudent;
        private Label lblBookId;
        private ComboBox cboBook;
        private Label lblReservationDate;
        private DateTimePicker dtpReservationDate;
        private Label lblExpiryDate;
        private DateTimePicker dtpExpiryDate;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblNotes;
        private TextBox txtNotes;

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
            dgvReservations = new DataGridView();
            colReservationId = new DataGridViewTextBoxColumn();
            colStudent = new DataGridViewTextBoxColumn();
            colBook = new DataGridViewTextBoxColumn();
            colReservationDate = new DataGridViewTextBoxColumn();
            colExpiryDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblStudentId = new Label();
            cboStudent = new ComboBox();
            lblBookId = new Label();
            cboBook = new ComboBox();
            lblReservationDate = new Label();
            dtpReservationDate = new DateTimePicker();
            lblExpiryDate = new Label();
            dtpExpiryDate = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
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
            lblTitle.Text = "Reservations Management";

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

            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.Columns.AddRange(new DataGridViewColumn[] { colReservationId, colStudent, colBook, colReservationDate, colExpiryDate, colStatus });
            dgvReservations.Location = new Point(27, 75);
            dgvReservations.MultiSelect = false;
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowTemplate.Height = 30;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(672, 480);

            colReservationId.HeaderText = "ID"; colReservationId.Width = 50;
            colStudent.HeaderText = "Student"; colStudent.Width = 150;
            colBook.HeaderText = "Book"; colBook.Width = 150;
            colReservationDate.HeaderText = "Reservation Date"; colReservationDate.Width = 120;
            colExpiryDate.HeaderText = "Expiry Date"; colExpiryDate.Width = 120;
            colStatus.HeaderText = "Status"; colStatus.Width = 80;

            gbDetails.Controls.Add(lblStudentId);
            gbDetails.Controls.Add(cboStudent);
            gbDetails.Controls.Add(lblBookId);
            gbDetails.Controls.Add(cboBook);
            gbDetails.Controls.Add(lblReservationDate);
            gbDetails.Controls.Add(dtpReservationDate);
            gbDetails.Controls.Add(lblExpiryDate);
            gbDetails.Controls.Add(dtpExpiryDate);
            gbDetails.Controls.Add(lblStatus);
            gbDetails.Controls.Add(cboStatus);
            gbDetails.Controls.Add(lblNotes);
            gbDetails.Controls.Add(txtNotes);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 235);
            gbDetails.TabStop = false;
            gbDetails.Text = "Reservation Details";

            lblStudentId.AutoSize = true; lblStudentId.Font = new Font("Segoe UI", 9F); lblStudentId.Location = new Point(15, 30); lblStudentId.Text = "Student:";
            cboStudent.DropDownStyle = ComboBoxStyle.DropDownList; cboStudent.Font = new Font("Segoe UI", 10F); cboStudent.Location = new Point(120, 26); cboStudent.Size = new Size(255, 25);

            lblBookId.AutoSize = true; lblBookId.Font = new Font("Segoe UI", 9F); lblBookId.Location = new Point(15, 60); lblBookId.Text = "Book:";
            cboBook.DropDownStyle = ComboBoxStyle.DropDownList; cboBook.Font = new Font("Segoe UI", 10F); cboBook.Location = new Point(120, 56); cboBook.Size = new Size(255, 25);

            lblReservationDate.AutoSize = true; lblReservationDate.Font = new Font("Segoe UI", 9F); lblReservationDate.Location = new Point(15, 90); lblReservationDate.Text = "Reservation Date:";
            dtpReservationDate.Font = new Font("Segoe UI", 10F); dtpReservationDate.Location = new Point(120, 86); dtpReservationDate.Size = new Size(255, 25);

            lblExpiryDate.AutoSize = true; lblExpiryDate.Font = new Font("Segoe UI", 9F); lblExpiryDate.Location = new Point(15, 120); lblExpiryDate.Text = "Expiry Date:";
            dtpExpiryDate.Font = new Font("Segoe UI", 10F); dtpExpiryDate.Location = new Point(120, 116); dtpExpiryDate.Size = new Size(255, 25);

            lblStatus.AutoSize = true; lblStatus.Font = new Font("Segoe UI", 9F); lblStatus.Location = new Point(15, 150); lblStatus.Text = "Status:";
            cboStatus.Font = new Font("Segoe UI", 10F); cboStatus.Location = new Point(120, 146); cboStatus.Size = new Size(255, 25);

            lblNotes.AutoSize = true; lblNotes.Font = new Font("Segoe UI", 9F); lblNotes.Location = new Point(15, 180); lblNotes.Text = "Notes:";
            txtNotes.Font = new Font("Segoe UI", 10F); txtNotes.Location = new Point(120, 176); txtNotes.Size = new Size(255, 25);

            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnAdd.Location = new Point(705, 320); btnAdd.Size = new Size(95, 35); btnAdd.Text = "Add New";
            btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnEdit.Location = new Point(808, 320); btnEdit.Size = new Size(95, 35); btnEdit.Text = "Edit";
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnSave.Location = new Point(705, 370); btnSave.Size = new Size(95, 35); btnSave.Text = "Save";
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnDelete.Location = new Point(808, 370); btnDelete.Size = new Size(95, 35); btnDelete.Text = "Delete";
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnCancel.Location = new Point(911, 370); btnCancel.Size = new Size(95, 35); btnCancel.Text = "Cancel";

            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 490);
            statusStrip.Size = new Size(1100, 22);
            tsslStatus.Text = "Ready";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1100, 512);
            Controls.Add(pnlTop);
            Controls.Add(dgvReservations);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReservationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Reservations";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
