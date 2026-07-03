namespace Libary_Managemenrt_system
{
    partial class StudentsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn colStudentId;
        private DataGridViewTextBoxColumn colStudentCode;
        private DataGridViewTextBoxColumn colRollNumber;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colFacultyName;
        private DataGridViewTextBoxColumn colBatchName;
        private DataGridViewTextBoxColumn colIsActive;

        private GroupBox gbDetails;
        private Label lblStudentCode;
        private TextBox txtStudentCode;
        private Label lblRollNumber;
        private TextBox txtRollNumber;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblFacultyId;
        private ComboBox cboFaculty;
        private Label lblBatchId;
        private ComboBox cboBatch;
        private Label lblIsActive;
        private CheckBox chkIsActive;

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
            dgvStudents = new DataGridView();
            colStudentId = new DataGridViewTextBoxColumn();
            colStudentCode = new DataGridViewTextBoxColumn();
            colRollNumber = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            colFacultyName = new DataGridViewTextBoxColumn();
            colBatchName = new DataGridViewTextBoxColumn();
            colIsActive = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblStudentCode = new Label();
            txtStudentCode = new TextBox();
            lblRollNumber = new Label();
            txtRollNumber = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblFacultyId = new Label();
            cboFaculty = new ComboBox();
            lblBatchId = new Label();
            cboBatch = new ComboBox();
            lblIsActive = new Label();
            chkIsActive = new CheckBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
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
            lblTitle.Text = "Students Management";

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

            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colStudentId, colStudentCode, colRollNumber, colFirstName, colLastName, colFacultyName, colBatchName, colIsActive });
            dgvStudents.Location = new Point(27, 75);
            dgvStudents.MultiSelect = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowTemplate.Height = 30;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(672, 480);

            colStudentId.HeaderText = "ID"; colStudentId.Width = 50;
            colStudentCode.HeaderText = "Code"; colStudentCode.Width = 70;
            colRollNumber.HeaderText = "Roll No"; colRollNumber.Width = 80;
            colFirstName.HeaderText = "First Name"; colFirstName.Width = 120;
            colLastName.HeaderText = "Last Name"; colLastName.Width = 120;
            colFacultyName.HeaderText = "Faculty"; colFacultyName.Width = 100;
            colBatchName.HeaderText = "Batch"; colBatchName.Width = 80;
            colIsActive.HeaderText = "Active"; colIsActive.Width = 50;

            gbDetails.Controls.Add(lblStudentCode);
            gbDetails.Controls.Add(txtStudentCode);
            gbDetails.Controls.Add(lblRollNumber);
            gbDetails.Controls.Add(txtRollNumber);
            gbDetails.Controls.Add(lblFirstName);
            gbDetails.Controls.Add(txtFirstName);
            gbDetails.Controls.Add(lblLastName);
            gbDetails.Controls.Add(txtLastName);
            gbDetails.Controls.Add(lblEmail);
            gbDetails.Controls.Add(txtEmail);
            gbDetails.Controls.Add(lblPhone);
            gbDetails.Controls.Add(txtPhone);
            gbDetails.Controls.Add(lblFacultyId);
            gbDetails.Controls.Add(cboFaculty);
            gbDetails.Controls.Add(lblBatchId);
            gbDetails.Controls.Add(cboBatch);
            gbDetails.Controls.Add(lblIsActive);
            gbDetails.Controls.Add(chkIsActive);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 325);
            gbDetails.TabStop = false;
            gbDetails.Text = "Student Details";

            lblStudentCode.AutoSize = true; lblStudentCode.Font = new Font("Segoe UI", 9F); lblStudentCode.Location = new Point(15, 30); lblStudentCode.Text = "Student Code:";
            txtStudentCode.Font = new Font("Segoe UI", 10F); txtStudentCode.Location = new Point(120, 26); txtStudentCode.Size = new Size(255, 25);

            lblRollNumber.AutoSize = true; lblRollNumber.Font = new Font("Segoe UI", 9F); lblRollNumber.Location = new Point(15, 60); lblRollNumber.Text = "Roll Number:";
            txtRollNumber.Font = new Font("Segoe UI", 10F); txtRollNumber.Location = new Point(120, 56); txtRollNumber.Size = new Size(255, 25);

            lblFirstName.AutoSize = true; lblFirstName.Font = new Font("Segoe UI", 9F); lblFirstName.Location = new Point(15, 90); lblFirstName.Text = "First Name:";
            txtFirstName.Font = new Font("Segoe UI", 10F); txtFirstName.Location = new Point(120, 86); txtFirstName.Size = new Size(255, 25);

            lblLastName.AutoSize = true; lblLastName.Font = new Font("Segoe UI", 9F); lblLastName.Location = new Point(15, 120); lblLastName.Text = "Last Name:";
            txtLastName.Font = new Font("Segoe UI", 10F); txtLastName.Location = new Point(120, 116); txtLastName.Size = new Size(255, 25);

            lblEmail.AutoSize = true; lblEmail.Font = new Font("Segoe UI", 9F); lblEmail.Location = new Point(15, 150); lblEmail.Text = "Email:";
            txtEmail.Font = new Font("Segoe UI", 10F); txtEmail.Location = new Point(120, 146); txtEmail.Size = new Size(255, 25);

            lblPhone.AutoSize = true; lblPhone.Font = new Font("Segoe UI", 9F); lblPhone.Location = new Point(15, 180); lblPhone.Text = "Phone:";
            txtPhone.Font = new Font("Segoe UI", 10F); txtPhone.Location = new Point(120, 176); txtPhone.Size = new Size(255, 25);

            lblFacultyId.AutoSize = true; lblFacultyId.Font = new Font("Segoe UI", 9F); lblFacultyId.Location = new Point(15, 210); lblFacultyId.Text = "Faculty:";
            cboFaculty.DropDownStyle = ComboBoxStyle.DropDownList; cboFaculty.Font = new Font("Segoe UI", 10F); cboFaculty.Location = new Point(120, 206); cboFaculty.Size = new Size(255, 25);

            lblBatchId.AutoSize = true; lblBatchId.Font = new Font("Segoe UI", 9F); lblBatchId.Location = new Point(15, 240); lblBatchId.Text = "Batch:";
            cboBatch.DropDownStyle = ComboBoxStyle.DropDownList; cboBatch.Font = new Font("Segoe UI", 10F); cboBatch.Location = new Point(120, 236); cboBatch.Size = new Size(255, 25);

            lblIsActive.AutoSize = true; lblIsActive.Font = new Font("Segoe UI", 9F); lblIsActive.Location = new Point(15, 270); lblIsActive.Text = "Is Active:";
            chkIsActive.AutoSize = true; chkIsActive.Checked = true; chkIsActive.CheckState = CheckState.Checked; chkIsActive.Font = new Font("Segoe UI", 10F); chkIsActive.Location = new Point(120, 266); chkIsActive.Size = new Size(22, 21);

            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnAdd.Location = new Point(705, 410); btnAdd.Size = new Size(95, 35); btnAdd.Text = "Add New";
            btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnEdit.Location = new Point(808, 410); btnEdit.Size = new Size(95, 35); btnEdit.Text = "Edit";
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnSave.Location = new Point(705, 460); btnSave.Size = new Size(95, 35); btnSave.Text = "Save";
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnDelete.Location = new Point(808, 460); btnDelete.Size = new Size(95, 35); btnDelete.Text = "Delete";
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnCancel.Location = new Point(911, 460); btnCancel.Size = new Size(95, 35); btnCancel.Text = "Cancel";

            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 580);
            statusStrip.Size = new Size(1100, 22);
            tsslStatus.Text = "Ready";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1100, 602);
            Controls.Add(pnlTop);
            Controls.Add(dgvStudents);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StudentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Students";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
