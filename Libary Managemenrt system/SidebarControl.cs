using System;
using System.Drawing;
using System.Windows.Forms;

namespace Libary_Managemenrt_system
{
    internal class SidebarControl : UserControl
    {
        internal const int WIDTH = 220;
        internal static event Action<Type?>? NavigationRequested;

        private FlowLayoutPanel flpNav;

        public SidebarControl()
        {
            BackColor = Color.White;
            Dock = DockStyle.Left;
            MinimumSize = new Size(WIDTH, 0);
            Width = WIDTH;

            flpNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 10, 0, 10)
            };

            flpNav.Controls.Add(new Label
            {
                Text = " ",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = false,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Margin = new Padding(0)
            });

            flpNav.Controls.Add(Separator());

            AddNavButton("Dashboard", (_, _) => NavigationRequested?.Invoke(null));

            flpNav.Controls.Add(Separator());

            AddNavButton("Faculties", (_, _) => NavigationRequested?.Invoke(typeof(FacultiesForm)));
            AddNavButton("Batches", (_, _) => NavigationRequested?.Invoke(typeof(BatchesForm)));
            AddNavButton("Students", (_, _) => NavigationRequested?.Invoke(typeof(StudentsForm)));
            AddNavButton("Categories", (_, _) => NavigationRequested?.Invoke(typeof(CategoriesForm)));
            AddNavButton("Authors", (_, _) => NavigationRequested?.Invoke(typeof(AuthorsForm)));
            AddNavButton("Publishers", (_, _) => NavigationRequested?.Invoke(typeof(PublishersForm)));

            flpNav.Controls.Add(Separator());

            AddNavButton("Books", (_, _) => NavigationRequested?.Invoke(typeof(BooksForm)));
            AddNavButton("Book Copies", (_, _) => NavigationRequested?.Invoke(typeof(BookCopiesForm)));

            flpNav.Controls.Add(Separator());

            AddNavButton("Issue Book", (_, _) => NavigationRequested?.Invoke(typeof(IssueTransactionsForm)));
            AddNavButton("Return Book", (_, _) => NavigationRequested?.Invoke(typeof(ReturnTransactionsForm)));
            AddNavButton("Reservations", (_, _) => NavigationRequested?.Invoke(typeof(ReservationsForm)));

            AddNavButton("Users", (_, _) => NavigationRequested?.Invoke(typeof(UsersForm)));

            flpNav.Controls.Add(Separator());

            var btnLogout = CreateNavButton("Exit");
            btnLogout.BackColor = Color.FromArgb(220, 220, 220);
            btnLogout.ForeColor = Color.FromArgb(180, 40, 40);
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.MouseEnter += (_, _) => btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            btnLogout.MouseLeave += (_, _) => btnLogout.BackColor = Color.FromArgb(220, 220, 220);
            btnLogout.Click += (_, _) =>
            {
                if (MessageBox.Show("Are you sure you want to exit?", "Exit",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Application.Exit();
                }
            };
            flpNav.Controls.Add(btnLogout);

            Controls.Add(flpNav);
        }

        private static Panel Separator()
        {
            return new Panel
            {
                Height = 1,
                BackColor = Color.FromArgb(220, 220, 220),
                Margin = new Padding(10, 5, 10, 5),
                Size = new Size(200, 1)
            };
        }

        private void AddNavButton(string text, EventHandler handler)
        {
            var btn = CreateNavButton(text);
            btn.Click += handler;
            flpNav.Controls.Add(btn);
        }

        private static Button CreateNavButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Height = 35,
                Margin = new Padding(10, 1, 10, 1),
                Size = new Size(200, 35),
                UseVisualStyleBackColor = false
            };
            btn.MouseEnter += (_, _) => btn.BackColor = Color.FromArgb(240, 240, 240);
            btn.MouseLeave += (_, _) => btn.BackColor = Color.White;
            return btn;
        }
    }
}
