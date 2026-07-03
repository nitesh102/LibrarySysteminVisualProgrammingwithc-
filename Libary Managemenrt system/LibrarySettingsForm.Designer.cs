namespace Libary_Managemenrt_system
{
    partial class LibrarySettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvSettings;
        private DataGridViewTextBoxColumn colSettingId;
        private DataGridViewTextBoxColumn colSettingKey;
        private DataGridViewTextBoxColumn colSettingValue;
        private DataGridViewTextBoxColumn colDescription;

        private GroupBox gbDetails;
        private Label lblSettingKey;
        private TextBox txtSettingKey;
        private Label lblSettingValue;
        private TextBox txtSettingValue;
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
            dgvSettings = new DataGridView();
            colSettingId = new DataGridViewTextBoxColumn();
            colSettingKey = new DataGridViewTextBoxColumn();
            colSettingValue = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblSettingKey = new Label();
            txtSettingKey = new TextBox();
            lblSettingValue = new Label();
            txtSettingValue = new TextBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvSettings).BeginInit();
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
            lblTitle.Text = "Library Settings";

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

            dgvSettings.AllowUserToAddRows = false;
            dgvSettings.AllowUserToDeleteRows = false;
            dgvSettings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSettings.EnableHeadersVisualStyles = false;
            dgvSettings.Columns.AddRange(new DataGridViewColumn[] { colSettingId, colSettingKey, colSettingValue, colDescription });
            dgvSettings.Location = new Point(27, 75);
            dgvSettings.MultiSelect = false;
            dgvSettings.ReadOnly = true;
            dgvSettings.RowHeadersVisible = false;
            dgvSettings.RowTemplate.Height = 30;
            dgvSettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSettings.Size = new Size(672, 480);

            colSettingId.HeaderText = "ID"; colSettingId.Width = 50;
            colSettingKey.HeaderText = "Setting Key"; colSettingKey.Width = 200;
            colSettingValue.HeaderText = "Setting Value"; colSettingValue.Width = 200;
            colDescription.HeaderText = "Description"; colDescription.Width = 200;

            gbDetails.Controls.Add(lblSettingKey);
            gbDetails.Controls.Add(txtSettingKey);
            gbDetails.Controls.Add(lblSettingValue);
            gbDetails.Controls.Add(txtSettingValue);
            gbDetails.Controls.Add(lblDescription);
            gbDetails.Controls.Add(txtDescription);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 145);
            gbDetails.TabStop = false;
            gbDetails.Text = "Setting Details";

            lblSettingKey.AutoSize = true; lblSettingKey.Font = new Font("Segoe UI", 9F); lblSettingKey.Location = new Point(15, 30); lblSettingKey.Text = "Setting Key:";
            txtSettingKey.Font = new Font("Segoe UI", 10F); txtSettingKey.Location = new Point(120, 26); txtSettingKey.Size = new Size(255, 25);

            lblSettingValue.AutoSize = true; lblSettingValue.Font = new Font("Segoe UI", 9F); lblSettingValue.Location = new Point(15, 60); lblSettingValue.Text = "Setting Value:";
            txtSettingValue.Font = new Font("Segoe UI", 10F); txtSettingValue.Location = new Point(120, 56); txtSettingValue.Size = new Size(255, 25);

            lblDescription.AutoSize = true; lblDescription.Font = new Font("Segoe UI", 9F); lblDescription.Location = new Point(15, 90); lblDescription.Text = "Description:";
            txtDescription.Font = new Font("Segoe UI", 10F); txtDescription.Location = new Point(120, 86); txtDescription.Size = new Size(255, 25);

            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnAdd.Location = new Point(705, 230); btnAdd.Size = new Size(95, 35); btnAdd.Text = "Add New";
            btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnEdit.Location = new Point(808, 230); btnEdit.Size = new Size(95, 35); btnEdit.Text = "Edit";
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnSave.Location = new Point(705, 280); btnSave.Size = new Size(95, 35); btnSave.Text = "Save";
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnDelete.Location = new Point(808, 280); btnDelete.Size = new Size(95, 35); btnDelete.Text = "Delete";
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold); btnCancel.Location = new Point(911, 280); btnCancel.Size = new Size(95, 35); btnCancel.Text = "Cancel";

            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 400);
            statusStrip.Size = new Size(1100, 22);
            tsslStatus.Text = "Ready";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1100, 422);
            Controls.Add(pnlTop);
            Controls.Add(dgvSettings);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LibrarySettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Library Settings";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSettings).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
