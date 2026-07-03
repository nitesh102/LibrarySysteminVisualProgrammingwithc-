namespace Libary_Managemenrt_system
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlContent;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Panel pnlStats;
        private Panel cardBooks;
        private Label lblBooksTitle;
        private Label lblTotalBooks;
        private Panel cardMembers;
        private Label lblMembersTitle;
        private Label lblTotalMembers;
        private Panel cardIssued;
        private Label lblIssuedTitle;
        private Label lblBooksIssued;
        private Panel cardPending;
        private Label lblPendingTitle;
        private Label lblPendingReturns;

        private GroupBox gbRecentActivity;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn colActBook;
        private DataGridViewTextBoxColumn colActStudent;
        private DataGridViewTextBoxColumn colActDate;
        private DataGridViewTextBoxColumn colActStatus;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel tsslStatus;
        private ToolStripStatusLabel tsslVersion;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                SidebarControl.NavigationRequested -= OnSidebarNavigation;
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlStats = new Panel();
            cardBooks = new Panel();
            lblBooksTitle = new Label();
            lblTotalBooks = new Label();
            cardMembers = new Panel();
            lblMembersTitle = new Label();
            lblTotalMembers = new Label();
            cardIssued = new Panel();
            lblIssuedTitle = new Label();
            lblBooksIssued = new Label();
            cardPending = new Panel();
            lblPendingTitle = new Label();
            lblPendingReturns = new Label();
            gbRecentActivity = new GroupBox();
            dgvRecentActivity = new DataGridView();
            colActBook = new DataGridViewTextBoxColumn();
            colActStudent = new DataGridViewTextBoxColumn();
            colActDate = new DataGridViewTextBoxColumn();
            colActStatus = new DataGridViewTextBoxColumn();
            statusStrip = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();
            tsslVersion = new ToolStripStatusLabel();
            pnlHeader.SuspendLayout();
            pnlStats.SuspendLayout();
            cardBooks.SuspendLayout();
            cardMembers.SuspendLayout();
            cardIssued.SuspendLayout();
            cardPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(236, 240, 241);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Size = new Size(1100, 60);
            pnlHeader.TabIndex = 0;

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblHeaderTitle.Location = new Point(20, 14);
            lblHeaderTitle.Text = "Library Management Dashboard";

            // pnlStats
            pnlStats.BackColor = Color.White;
            pnlStats.Controls.Add(cardBooks);
            pnlStats.Controls.Add(cardMembers);
            pnlStats.Controls.Add(cardIssued);
            pnlStats.Controls.Add(cardPending);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 60);
            pnlStats.Size = new Size(1100, 110);
            pnlStats.TabIndex = 1;

            // cardBooks
            cardBooks.BackColor = Color.FromArgb(52, 152, 219);
            cardBooks.Controls.Add(lblBooksTitle);
            cardBooks.Controls.Add(lblTotalBooks);
            cardBooks.Location = new Point(20, 15);
            cardBooks.Size = new Size(240, 80);
            cardBooks.TabIndex = 0;

            lblBooksTitle.AutoSize = true;
            lblBooksTitle.Font = new Font("Segoe UI", 10F);
            lblBooksTitle.ForeColor = Color.White;
            lblBooksTitle.Location = new Point(15, 12);
            lblBooksTitle.Text = "Total Books";

            lblTotalBooks.AutoSize = true;
            lblTotalBooks.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalBooks.ForeColor = Color.White;
            lblTotalBooks.Location = new Point(15, 31);
            lblTotalBooks.Text = "0";

            // cardMembers
            cardMembers.BackColor = Color.FromArgb(46, 204, 113);
            cardMembers.Controls.Add(lblMembersTitle);
            cardMembers.Controls.Add(lblTotalMembers);
            cardMembers.Location = new Point(280, 15);
            cardMembers.Size = new Size(240, 80);
            cardMembers.TabIndex = 1;

            lblMembersTitle.AutoSize = true;
            lblMembersTitle.Font = new Font("Segoe UI", 10F);
            lblMembersTitle.ForeColor = Color.White;
            lblMembersTitle.Location = new Point(15, 12);
            lblMembersTitle.Text = "Total Students";

            lblTotalMembers.AutoSize = true;
            lblTotalMembers.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalMembers.ForeColor = Color.White;
            lblTotalMembers.Location = new Point(15, 31);
            lblTotalMembers.Text = "0";

            // cardIssued
            cardIssued.BackColor = Color.FromArgb(155, 89, 182);
            cardIssued.Controls.Add(lblIssuedTitle);
            cardIssued.Controls.Add(lblBooksIssued);
            cardIssued.Location = new Point(540, 15);
            cardIssued.Size = new Size(240, 80);
            cardIssued.TabIndex = 2;

            lblIssuedTitle.AutoSize = true;
            lblIssuedTitle.Font = new Font("Segoe UI", 10F);
            lblIssuedTitle.ForeColor = Color.White;
            lblIssuedTitle.Location = new Point(15, 12);
            lblIssuedTitle.Text = "Books Issued";

            lblBooksIssued.AutoSize = true;
            lblBooksIssued.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblBooksIssued.ForeColor = Color.White;
            lblBooksIssued.Location = new Point(15, 31);
            lblBooksIssued.Text = "0";

            // cardPending
            cardPending.BackColor = Color.FromArgb(231, 76, 60);
            cardPending.Controls.Add(lblPendingTitle);
            cardPending.Controls.Add(lblPendingReturns);
            cardPending.Location = new Point(800, 15);
            cardPending.Size = new Size(240, 80);
            cardPending.TabIndex = 3;

            lblPendingTitle.AutoSize = true;
            lblPendingTitle.Font = new Font("Segoe UI", 10F);
            lblPendingTitle.ForeColor = Color.White;
            lblPendingTitle.Location = new Point(15, 12);
            lblPendingTitle.Text = "Pending Returns";

            lblPendingReturns.AutoSize = true;
            lblPendingReturns.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblPendingReturns.ForeColor = Color.White;
            lblPendingReturns.Location = new Point(15, 31);
            lblPendingReturns.Text = "0";

            // gbRecentActivity
            gbRecentActivity.Controls.Add(dgvRecentActivity);
            gbRecentActivity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbRecentActivity.Location = new Point(295, 180);
            gbRecentActivity.Size = new Size(790, 420);
            gbRecentActivity.TabIndex = 3;
            gbRecentActivity.TabStop = false;
            gbRecentActivity.Text = "Recent Activity";

            // dgvRecentActivity
            dgvRecentActivity.AllowUserToAddRows = false;
            dgvRecentActivity.AllowUserToDeleteRows = false;
            dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentActivity.EnableHeadersVisualStyles = false;
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colActBook, colActStudent, colActDate, colActStatus });
            dgvRecentActivity.Dock = DockStyle.Fill;
            dgvRecentActivity.Location = new Point(3, 22);
            dgvRecentActivity.MultiSelect = false;
            dgvRecentActivity.ReadOnly = true;
            dgvRecentActivity.RowHeadersVisible = false;
            dgvRecentActivity.RowTemplate.Height = 30;
            dgvRecentActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentActivity.Size = new Size(784, 395);
            dgvRecentActivity.TabIndex = 0;

            colActBook.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colActBook.HeaderText = "Book";
            colActBook.ReadOnly = true;

            colActStudent.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colActStudent.HeaderText = "Student";
            colActStudent.ReadOnly = true;

            colActDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colActDate.HeaderText = "Date";
            colActDate.ReadOnly = true;

            colActStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colActStatus.HeaderText = "Status";
            colActStatus.ReadOnly = true;

            // pnlContent
            pnlContent = new Panel();
            pnlContent.BackColor = Color.FromArgb(236, 240, 241);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Visible = false;
            //
            // statusStrip
            statusStrip.Items.AddRange(new ToolStripItem[] { tsslStatus, tsslVersion });
            statusStrip.Location = new Point(0, 638);
            statusStrip.Size = new Size(1100, 22);
            statusStrip.TabIndex = 4;

            tsslStatus.Name = "tsslStatus";
            tsslStatus.Text = "Connected to LibaryDB";

            tsslVersion.Name = "tsslVersion";
            tsslVersion.Spring = true;
            tsslVersion.Text = "Library Management System v1.0";
            tsslVersion.TextAlign = ContentAlignment.MiddleRight;

            // Dashboard
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1320, 660);
            Controls.Add(gbRecentActivity);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);
            Controls.Add(pnlContent);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(SidebarControl.WIDTH + 600, 500);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management - Dashboard";
            Load += Dashboard_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStats.ResumeLayout(false);
            cardBooks.ResumeLayout(false);
            cardBooks.PerformLayout();
            cardMembers.ResumeLayout(false);
            cardMembers.PerformLayout();
            cardIssued.ResumeLayout(false);
            cardIssued.PerformLayout();
            cardPending.ResumeLayout(false);
            cardPending.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
