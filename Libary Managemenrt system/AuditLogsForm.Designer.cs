namespace Libary_Managemenrt_system
{
    partial class AuditLogsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;

        private DataGridView dgvLogs;
        private DataGridViewTextBoxColumn colLogId;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colEntityType;
        private DataGridViewTextBoxColumn colEntityId;
        private DataGridViewTextBoxColumn colTimestamp;

        private GroupBox gbDetails;
        private Label lblLogId;
        private TextBox txtLogId;
        private Label lblUser;
        private TextBox txtUser;
        private Label lblAction;
        private TextBox txtAction;
        private Label lblEntityType;
        private TextBox txtEntityType;
        private Label lblEntityId;
        private TextBox txtEntityId;
        private Label lblTimestamp;
        private TextBox txtTimestamp;

        private Button btnRefresh;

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
            dgvLogs = new DataGridView();
            colLogId = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colEntityType = new DataGridViewTextBoxColumn();
            colEntityId = new DataGridViewTextBoxColumn();
            colTimestamp = new DataGridViewTextBoxColumn();
            gbDetails = new GroupBox();
            lblLogId = new Label();
            txtLogId = new TextBox();
            lblUser = new Label();
            txtUser = new TextBox();
            lblAction = new Label();
            txtAction = new TextBox();
            lblEntityType = new Label();
            txtEntityType = new TextBox();
            lblEntityId = new Label();
            txtEntityId = new TextBox();
            lblTimestamp = new Label();
            txtTimestamp = new TextBox();
            btnRefresh = new Button();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
            gbDetails.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(52, 73, 94);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(4, 5, 4, 5);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1571, 100);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(21, 23);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(182, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Audit Logs";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(1071, 30);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(313, 34);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(22, 160, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1400, 27);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(143, 47);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvLogs
            // 
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.AllowUserToDeleteRows = false;
            dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLogs.ColumnHeadersHeight = 34;
            dgvLogs.Columns.AddRange(new DataGridViewColumn[] { colLogId, colUser, colAction, colEntityType, colEntityId, colTimestamp });
            dgvLogs.EnableHeadersVisualStyles = false;
            dgvLogs.Location = new Point(39, 125);
            dgvLogs.Margin = new Padding(4, 5, 4, 5);
            dgvLogs.MultiSelect = false;
            dgvLogs.Name = "dgvLogs";
            dgvLogs.ReadOnly = true;
            dgvLogs.RowHeadersVisible = false;
            dgvLogs.RowHeadersWidth = 62;
            dgvLogs.RowTemplate.Height = 30;
            dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLogs.Size = new Size(960, 800);
            dgvLogs.TabIndex = 1;
            // 
            // colLogId
            // 
            colLogId.HeaderText = "ID";
            colLogId.MinimumWidth = 8;
            colLogId.Name = "colLogId";
            colLogId.ReadOnly = true;
            // 
            // colUser
            // 
            colUser.HeaderText = "User";
            colUser.MinimumWidth = 8;
            colUser.Name = "colUser";
            colUser.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "Action";
            colAction.MinimumWidth = 8;
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // colEntityType
            // 
            colEntityType.HeaderText = "Entity Type";
            colEntityType.MinimumWidth = 8;
            colEntityType.Name = "colEntityType";
            colEntityType.ReadOnly = true;
            // 
            // colEntityId
            // 
            colEntityId.HeaderText = "Entity ID";
            colEntityId.MinimumWidth = 8;
            colEntityId.Name = "colEntityId";
            colEntityId.ReadOnly = true;
            // 
            // colTimestamp
            // 
            colTimestamp.HeaderText = "Timestamp";
            colTimestamp.MinimumWidth = 8;
            colTimestamp.Name = "colTimestamp";
            colTimestamp.ReadOnly = true;
            // 
            // gbDetails
            // 
            gbDetails.Controls.Add(lblLogId);
            gbDetails.Controls.Add(txtLogId);
            gbDetails.Controls.Add(lblUser);
            gbDetails.Controls.Add(txtUser);
            gbDetails.Controls.Add(lblAction);
            gbDetails.Controls.Add(txtAction);
            gbDetails.Controls.Add(lblEntityType);
            gbDetails.Controls.Add(txtEntityType);
            gbDetails.Controls.Add(lblEntityId);
            gbDetails.Controls.Add(txtEntityId);
            gbDetails.Controls.Add(lblTimestamp);
            gbDetails.Controls.Add(txtTimestamp);
            gbDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbDetails.Location = new Point(1007, 125);
            gbDetails.Margin = new Padding(4, 5, 4, 5);
            gbDetails.Name = "gbDetails";
            gbDetails.Padding = new Padding(4, 5, 4, 5);
            gbDetails.Size = new Size(564, 392);
            gbDetails.TabIndex = 2;
            gbDetails.TabStop = false;
            gbDetails.Text = "Log Details";
            // 
            // lblLogId
            // 
            lblLogId.AutoSize = true;
            lblLogId.Font = new Font("Segoe UI", 9F);
            lblLogId.Location = new Point(21, 50);
            lblLogId.Margin = new Padding(4, 0, 4, 0);
            lblLogId.Name = "lblLogId";
            lblLogId.Size = new Size(69, 25);
            lblLogId.TabIndex = 0;
            lblLogId.Text = "Log ID:";
            // 
            // txtLogId
            // 
            txtLogId.Font = new Font("Segoe UI", 10F);
            txtLogId.Location = new Point(171, 43);
            txtLogId.Margin = new Padding(4, 5, 4, 5);
            txtLogId.Name = "txtLogId";
            txtLogId.ReadOnly = true;
            txtLogId.Size = new Size(363, 34);
            txtLogId.TabIndex = 1;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9F);
            lblUser.Location = new Point(21, 100);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(51, 25);
            lblUser.TabIndex = 2;
            lblUser.Text = "User:";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(171, 93);
            txtUser.Margin = new Padding(4, 5, 4, 5);
            txtUser.Name = "txtUser";
            txtUser.ReadOnly = true;
            txtUser.Size = new Size(363, 34);
            txtUser.TabIndex = 3;
            // 
            // lblAction
            // 
            lblAction.AutoSize = true;
            lblAction.Font = new Font("Segoe UI", 9F);
            lblAction.Location = new Point(21, 150);
            lblAction.Margin = new Padding(4, 0, 4, 0);
            lblAction.Name = "lblAction";
            lblAction.Size = new Size(67, 25);
            lblAction.TabIndex = 4;
            lblAction.Text = "Action:";
            // 
            // txtAction
            // 
            txtAction.Font = new Font("Segoe UI", 10F);
            txtAction.Location = new Point(171, 143);
            txtAction.Margin = new Padding(4, 5, 4, 5);
            txtAction.Name = "txtAction";
            txtAction.ReadOnly = true;
            txtAction.Size = new Size(363, 34);
            txtAction.TabIndex = 5;
            // 
            // lblEntityType
            // 
            lblEntityType.AutoSize = true;
            lblEntityType.Font = new Font("Segoe UI", 9F);
            lblEntityType.Location = new Point(21, 200);
            lblEntityType.Margin = new Padding(4, 0, 4, 0);
            lblEntityType.Name = "lblEntityType";
            lblEntityType.Size = new Size(102, 25);
            lblEntityType.TabIndex = 6;
            lblEntityType.Text = "Entity Type:";
            // 
            // txtEntityType
            // 
            txtEntityType.Font = new Font("Segoe UI", 10F);
            txtEntityType.Location = new Point(171, 193);
            txtEntityType.Margin = new Padding(4, 5, 4, 5);
            txtEntityType.Name = "txtEntityType";
            txtEntityType.ReadOnly = true;
            txtEntityType.Size = new Size(363, 34);
            txtEntityType.TabIndex = 7;
            // 
            // lblEntityId
            // 
            lblEntityId.AutoSize = true;
            lblEntityId.Font = new Font("Segoe UI", 9F);
            lblEntityId.Location = new Point(21, 250);
            lblEntityId.Margin = new Padding(4, 0, 4, 0);
            lblEntityId.Name = "lblEntityId";
            lblEntityId.Size = new Size(83, 25);
            lblEntityId.TabIndex = 8;
            lblEntityId.Text = "Entity ID:";
            // 
            // txtEntityId
            // 
            txtEntityId.Font = new Font("Segoe UI", 10F);
            txtEntityId.Location = new Point(171, 243);
            txtEntityId.Margin = new Padding(4, 5, 4, 5);
            txtEntityId.Name = "txtEntityId";
            txtEntityId.ReadOnly = true;
            txtEntityId.Size = new Size(363, 34);
            txtEntityId.TabIndex = 9;
            // 
            // lblTimestamp
            // 
            lblTimestamp.AutoSize = true;
            lblTimestamp.Font = new Font("Segoe UI", 9F);
            lblTimestamp.Location = new Point(21, 300);
            lblTimestamp.Margin = new Padding(4, 0, 4, 0);
            lblTimestamp.Name = "lblTimestamp";
            lblTimestamp.Size = new Size(104, 25);
            lblTimestamp.TabIndex = 10;
            lblTimestamp.Text = "Timestamp:";
            // 
            // txtTimestamp
            // 
            txtTimestamp.Font = new Font("Segoe UI", 10F);
            txtTimestamp.Location = new Point(171, 293);
            txtTimestamp.Margin = new Padding(4, 5, 4, 5);
            txtTimestamp.Name = "txtTimestamp";
            txtTimestamp.ReadOnly = true;
            txtTimestamp.Size = new Size(363, 34);
            txtTimestamp.TabIndex = 11;
            // 
            // btnRefresh
            // 
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.Location = new Point(1007, 533);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(136, 58);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(24, 24);
            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip.Location = new Point(0, 821);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 20, 0);
            statusStrip.Size = new Size(1571, 32);
            statusStrip.TabIndex = 4;
            // 
            // tsslStatus
            // 
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Size = new Size(60, 25);
            tsslStatus.Text = "Ready";
            // 
            // AuditLogsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1571, 853);
            Controls.Add(pnlTop);
            Controls.Add(dgvLogs);
            Controls.Add(gbDetails);
            Controls.Add(btnRefresh);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "AuditLogsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Audit Logs";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
            gbDetails.ResumeLayout(false);
            gbDetails.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
