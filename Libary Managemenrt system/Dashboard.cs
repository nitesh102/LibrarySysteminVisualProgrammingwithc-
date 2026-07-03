using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Libary_Managemenrt_system
{
    public partial class Dashboard : Form
    {
        private bool _isFormOpen;

        public Dashboard()
        {
            InitializeComponent();

            Theme.InjectSidebar(this);

            pnlHeader.BackColor = Color.FromArgb(236, 240, 241);
            pnlStats.BackColor = Color.White;
            foreach (Control card in pnlStats.Controls)
            {
                foreach (Control lbl in card.Controls)
                {
                    if (lbl is Label label && label.Font.Bold)
                        label.ForeColor = Color.White;
                }
            }

            Resize += (_, _) => RepositionControls();
            RepositionControls();

            SidebarControl.NavigationRequested += OnSidebarNavigation;

            Theme.StyleDGV(dgvRecentActivity);
            dgvRecentActivity.RowHeadersVisible = false;


        }

        private void RepositionControls()
        {
            gbRecentActivity.Location = new Point(SidebarControl.WIDTH + 15, pnlStats.Bottom + 60);
            gbRecentActivity.Width = Math.Max(200, ClientSize.Width - SidebarControl.WIDTH - 30);
            gbRecentActivity.Height = Math.Max(100, ClientSize.Height - gbRecentActivity.Location.Y - 50);
        }

        private void OnSidebarNavigation(Type? type)
        {
            if (type == null)
            {
                ShowDashboardView();
                return;
            }
            if (_isFormOpen) return;
            _isFormOpen = true;
            Theme.SuppressSidebar = true;
            var frm = (Form)Activator.CreateInstance(type)!;
            Theme.SuppressSidebar = false;
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            _isFormOpen = false;
            ShowDashboardView();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Books", conn))
                    lblTotalBooks.Text = cmd.ExecuteScalar().ToString();

                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Students", conn))
                    lblTotalMembers.Text = cmd.ExecuteScalar().ToString();

                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM IssueTransactions WHERE Status IN ('Issued','Overdue')", conn))
                    lblBooksIssued.Text = cmd.ExecuteScalar().ToString();

                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(*) FROM IssueTransactions 
                    WHERE Status IN ('Issued','Overdue') AND DueDate < GETDATE()", conn))
                    lblPendingReturns.Text = cmd.ExecuteScalar().ToString();

                using (var cmd = new SqlCommand(@"
                    SELECT TOP 10 b.Title, s.FirstName + ' ' + s.LastName AS Student, 
                           CONVERT(NVARCHAR(10), it.IssueDate, 103) AS IssueDate, it.Status
                    FROM IssueTransactions it
                    JOIN BookCopies bc ON it.CopyId = bc.CopyId
                    JOIN Books b ON bc.BookId = b.BookId
                    JOIN Students s ON it.StudentId = s.StudentId
                    ORDER BY it.IssueDate DESC", conn))
                {
                    using var reader = cmd.ExecuteReader();
                    dgvRecentActivity.Rows.Clear();
                    while (reader.Read())
                        dgvRecentActivity.Rows.Add(reader["Title"], reader["Student"], reader["IssueDate"], reader["Status"]);
                }

                tsslStatus.Text = "Connected to LibaryDB";
            }
            catch (Exception ex)
            {
                tsslStatus.Text = "DB Connection Error";
                MessageBox.Show("Failed to load dashboard data: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowDashboardView()
        {
            if (pnlContent.Visible == false) return;

            pnlContent.Controls.Clear();
            pnlContent.Visible = false;
            pnlStats.Visible = true;
            gbRecentActivity.Visible = true;
            RepositionControls();
            LoadDashboardData();
            lblHeaderTitle.Text = "Library Management Dashboard";
        }

        private void ShowFormInPanel(Type type)
        {
            pnlStats.Visible = false;
            gbRecentActivity.Visible = false;
            pnlContent.Controls.Clear();

            Theme.SuppressSidebar = true;
            var frm = (Form)Activator.CreateInstance(type)!;
            Theme.SuppressSidebar = false;

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.ShowInTaskbar = false;
            frm.AutoScroll = false;

            pnlContent.Controls.Add(frm);
            pnlContent.Visible = true;
            frm.Show();
            lblHeaderTitle.Text = frm.Text;
        }

    }
}
