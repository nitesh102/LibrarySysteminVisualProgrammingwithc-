namespace Libary_Managemenrt_system
{
    partial class PublishersForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvPublishers;
        private DataGridViewTextBoxColumn colPublisherId;
        private DataGridViewTextBoxColumn colPublisherCode;
        private DataGridViewTextBoxColumn colPublisherName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;

        private GroupBox gbDetails;
        private Label lblPublisherCode;
        private TextBox txtPublisherCode;
        private Label lblPublisherName;
        private TextBox txtPublisherName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;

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
            dgvPublishers = new DataGridView();
            colPublisherId = new DataGridViewTextBoxColumn();
            colPublisherCode = new DataGridViewTextBoxColumn();
            colPublisherName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblPublisherCode = new Label();
            txtPublisherCode = new TextBox();
            lblPublisherName = new Label();
            txtPublisherName = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPublishers).BeginInit();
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
            lblTitle.Text = "Publishers Management";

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

            dgvPublishers.AllowUserToAddRows = false;
            dgvPublishers.AllowUserToDeleteRows = false;
            dgvPublishers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPublishers.EnableHeadersVisualStyles = false;
            dgvPublishers.Columns.AddRange(new DataGridViewColumn[] { colPublisherId, colPublisherCode, colPublisherName, colPhone, colEmail });
            dgvPublishers.Location = new Point(27, 75);
            dgvPublishers.MultiSelect = false;
            dgvPublishers.ReadOnly = true;
            dgvPublishers.RowHeadersVisible = false;
            dgvPublishers.RowTemplate.Height = 30;
            dgvPublishers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPublishers.Size = new Size(672, 480);

            colPublisherId.HeaderText = "ID"; colPublisherId.Width = 50;
            colPublisherCode.HeaderText = "Code"; colPublisherCode.Width = 80;
            colPublisherName.HeaderText = "Publisher Name"; colPublisherName.Width = 200;
            colPhone.HeaderText = "Phone"; colPhone.Width = 100;
            colEmail.HeaderText = "Email"; colEmail.Width = 150;

            gbDetails.Controls.Add(lblPublisherCode);
            gbDetails.Controls.Add(txtPublisherCode);
            gbDetails.Controls.Add(lblPublisherName);
            gbDetails.Controls.Add(txtPublisherName);
            gbDetails.Controls.Add(lblAddress);
            gbDetails.Controls.Add(txtAddress);
            gbDetails.Controls.Add(lblPhone);
            gbDetails.Controls.Add(txtPhone);
            gbDetails.Controls.Add(lblEmail);
            gbDetails.Controls.Add(txtEmail);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(705, 75);
            gbDetails.Size = new Size(395, 205);
            gbDetails.TabStop = false;
            gbDetails.Text = "Publisher Details";

            lblPublisherCode.AutoSize = true; lblPublisherCode.Font = new Font("Segoe UI", 9F); lblPublisherCode.Location = new Point(15, 30); lblPublisherCode.Text = "Publisher Code:";
            txtPublisherCode.Font = new Font("Segoe UI", 10F); txtPublisherCode.Location = new Point(120, 26); txtPublisherCode.Size = new Size(255, 25);

            lblPublisherName.AutoSize = true; lblPublisherName.Font = new Font("Segoe UI", 9F); lblPublisherName.Location = new Point(15, 60); lblPublisherName.Text = "Publisher Name:";
            txtPublisherName.Font = new Font("Segoe UI", 10F); txtPublisherName.Location = new Point(120, 56); txtPublisherName.Size = new Size(255, 25);

            lblAddress.AutoSize = true; lblAddress.Font = new Font("Segoe UI", 9F); lblAddress.Location = new Point(15, 90); lblAddress.Text = "Address:";
            txtAddress.Font = new Font("Segoe UI", 10F); txtAddress.Location = new Point(120, 86); txtAddress.Size = new Size(255, 25);

            lblPhone.AutoSize = true; lblPhone.Font = new Font("Segoe UI", 9F); lblPhone.Location = new Point(15, 120); lblPhone.Text = "Phone:";
            txtPhone.Font = new Font("Segoe UI", 10F); txtPhone.Location = new Point(120, 116); txtPhone.Size = new Size(255, 25);

            lblEmail.AutoSize = true; lblEmail.Font = new Font("Segoe UI", 9F); lblEmail.Location = new Point(15, 150); lblEmail.Text = "Email:";
            txtEmail.Font = new Font("Segoe UI", 10F); txtEmail.Location = new Point(120, 146); txtEmail.Size = new Size(255, 25);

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
            Controls.Add(dgvPublishers);
            Controls.Add(gbDetails);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "PublishersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Publishers";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPublishers).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
