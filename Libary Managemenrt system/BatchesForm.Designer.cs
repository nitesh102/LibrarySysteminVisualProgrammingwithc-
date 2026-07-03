namespace Libary_Managemenrt_system
{
    partial class BatchesForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvBatches;
        private DataGridViewTextBoxColumn colBatchId;
        private DataGridViewTextBoxColumn colBatchCode;
        private DataGridViewTextBoxColumn colBatchName;
        private DataGridViewTextBoxColumn colFacultyName;
        private DataGridViewTextBoxColumn colStartYear;
        private DataGridViewTextBoxColumn colEndYear;

        private GroupBox gbDetails;
        private Label lblBatchCode;
        private TextBox txtBatchCode;
        private Label lblBatchName;
        private TextBox txtBatchName;
        private Label lblFacultyId;
        private ComboBox cboFaculty;
        private Label lblStartYear;
        private TextBox txtStartYear;
        private Label lblEndYear;
        private TextBox txtEndYear;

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
            dgvBatches = new DataGridView();
            colBatchId = new DataGridViewTextBoxColumn();
            colBatchCode = new DataGridViewTextBoxColumn();
            colBatchName = new DataGridViewTextBoxColumn();
            colFacultyName = new DataGridViewTextBoxColumn();
            colStartYear = new DataGridViewTextBoxColumn();
            colEndYear = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblBatchCode = new Label();
            txtBatchCode = new TextBox();
            lblBatchName = new Label();
            txtBatchName = new TextBox();
            lblFacultyId = new Label();
            cboFaculty = new ComboBox();
            lblStartYear = new Label();
            txtStartYear = new TextBox();
            lblEndYear = new Label();
            txtEndYear = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBatches).BeginInit();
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
            lblTitle.Text = "Batches Management";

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

            dgvBatches.AllowUserToAddRows = false;
            dgvBatches.AllowUserToDeleteRows = false;
            dgvBatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBatches.EnableHeadersVisualStyles = false;
            dgvBatches.Columns.AddRange(new DataGridViewColumn[] { colBatchId, colBatchCode, colBatchName, colFacultyName, colStartYear, colEndYear });
            dgvBatches.Location = new Point(27, 75);
            dgvBatches.MultiSelect = false;
            dgvBatches.ReadOnly = true;
            dgvBatches.RowHeadersVisible = false;
            dgvBatches.RowTemplate.Height = 30;
            dgvBatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBatches.Size = new Size(672, 480);

            colBatchId.HeaderText = "ID"; colBatchId.Width = 50;
            colBatchCode.HeaderText = "Code"; colBatchCode.Width = 80;
            colBatchName.HeaderText = "Batch Name"; colBatchName.Width = 150;
            colFacultyName.HeaderText = "Faculty"; colFacultyName.Width = 150;
            colStartYear.HeaderText = "Start Year"; colStartYear.Width = 80;
            colEndYear.HeaderText = "End Year"; colEndYear.Width = 80;

            gbDetails.Controls.Add(lblBatchCode);
            gbDetails.Controls.Add(txtBatchCode);
            gbDetails.Controls.Add(lblBatchName);
            gbDetails.Controls.Add(txtBatchName);
            gbDetails.Controls.Add(lblFacultyId);
            gbDetails.Controls.Add(cboFaculty);
            gbDetails.Controls.Add(lblStartYear);
            gbDetails.Controls.Add(txtStartYear);
            gbDetails.Controls.Add(lblEndYear);
            gbDetails.Controls.Add(txtEndYear);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 205);
            gbDetails.TabStop = false;
            gbDetails.Text = "Batch Details";

            lblBatchCode.AutoSize = true; lblBatchCode.Font = new Font("Segoe UI", 9F); lblBatchCode.Location = new Point(15, 30); lblBatchCode.Text = "Batch Code:";
            txtBatchCode.Font = new Font("Segoe UI", 10F); txtBatchCode.Location = new Point(120, 26); txtBatchCode.Size = new Size(255, 25);

            lblBatchName.AutoSize = true; lblBatchName.Font = new Font("Segoe UI", 9F); lblBatchName.Location = new Point(15, 60); lblBatchName.Text = "Batch Name:";
            txtBatchName.Font = new Font("Segoe UI", 10F); txtBatchName.Location = new Point(120, 56); txtBatchName.Size = new Size(255, 25);

            lblFacultyId.AutoSize = true; lblFacultyId.Font = new Font("Segoe UI", 9F); lblFacultyId.Location = new Point(15, 90); lblFacultyId.Text = "Faculty:";
            cboFaculty.DropDownStyle = ComboBoxStyle.DropDownList; cboFaculty.Font = new Font("Segoe UI", 10F); cboFaculty.Location = new Point(120, 86); cboFaculty.Size = new Size(255, 25);

            lblStartYear.AutoSize = true; lblStartYear.Font = new Font("Segoe UI", 9F); lblStartYear.Location = new Point(15, 120); lblStartYear.Text = "Start Year:";
            txtStartYear.Font = new Font("Segoe UI", 10F); txtStartYear.Location = new Point(120, 116); txtStartYear.Size = new Size(255, 25);

            lblEndYear.AutoSize = true; lblEndYear.Font = new Font("Segoe UI", 9F); lblEndYear.Location = new Point(15, 150); lblEndYear.Text = "End Year:";
            txtEndYear.Font = new Font("Segoe UI", 10F); txtEndYear.Location = new Point(120, 146); txtEndYear.Size = new Size(255, 25);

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
            Controls.Add(dgvBatches);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BatchesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Batches";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBatches).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
